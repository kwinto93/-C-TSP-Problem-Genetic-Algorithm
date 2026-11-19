using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Tsp.Controllers;
using Tsp.Models;
using Tsp.ViewModels;

namespace Tsp
{
    /// <summary>
    ///     Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly OptionsViewModel _viewModel;
        private CancellationTokenSource _algorithmCancellationToken;
        private GeneticAlgorithmController _geneticAlgorithmController;
        private List<Tuple<int, ulong, double, ulong>> _infoBacklog;
        private Individual _bestInd;
        private int _lastBest;
        private ProgressWindow _progressWindow;
        private const double MapPadding = 5d;
        private double _mapScale = 1d;
        private Tuple<int, Individual, int> _pendingState;

		private Stopwatch _stopwatch;

        public MainWindow()
        {
            InitializeComponent();

            _viewModel = new OptionsViewModel();
            DataContext = _viewModel;

            _geneticAlgorithmController = new GeneticAlgorithmController(_viewModel);
        }

        private void DisableAllControls()
        {
            var controlsBools = new bool[_viewModel.ControlsEnableBools.Length];
            for (var i = 0; i < _viewModel.ControlsEnableBools.Length; i++)
            {
                controlsBools[i] = false;
            }
            _viewModel.ControlsEnableBools = controlsBools;
        }

        private void EnableAllControls()
        {
            var controlsBools = new bool[_viewModel.ControlsEnableBools.Length];
            for (var i = 0; i < _viewModel.ControlsEnableBools.Length; i++)
            {
                controlsBools[i] = true;
            }
            _viewModel.ControlsEnableBools = controlsBools;
        }

        private void ClearAndSaveAll()
        {
			if (_stopwatch != null)
			{
				_stopwatch.Stop();
			}

            _geneticAlgorithmController = new GeneticAlgorithmController(_geneticAlgorithmController.CityModels,
                _viewModel);

            var logCsvFile = new LogCsvFileSavingController(_infoBacklog);
            logCsvFile.Save();

			var saveRunInfo = new SaveRunInfoController();
			saveRunInfo.Save(
				dataFileName: _viewModel.CurrentFileName,
				elapsedSeconds: (long) _stopwatch.Elapsed.TotalSeconds,
				iterationsCount: _viewModel.CurrentGeneration,
				mutationPropability: _viewModel.MutationProbability,
				crossingProbability: _viewModel.SelectionProbablityOfTournamentParticipation,
				populationSize: _viewModel.PopulationSize,
				maxGenerationsCount: _viewModel.MaxGenerationCount,
				shortestRoute: int.Parse(_viewModel.BestInfo[0]),
				shortestRouteGeneration: int.Parse(_viewModel.BestInfo[1])
			);
        }

        private async void ButtonLoadData_Click(object sender, RoutedEventArgs e)
        {
            var result = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions());

            if (result.Count > 0)
            {
				var file = result[0];
				_viewModel.CurrentFileName = file.Name;

				var filePath = file.TryGetLocalPath();
                var loadTspFile = new LoadTspFileController(filePath);
                loadTspFile.OnLoadingFinishedEvent += loadTspFile_OnLoadingFinishedEvent;

                _progressWindow = new ProgressWindow();
                _progressWindow.ListenChangesFrom(loadTspFile);
                _progressWindow.Show(this);

                Task.Run(() => loadTspFile.GetCities());
            }
        }

        private void loadTspFile_OnLoadingFinishedEvent(List<CityModel> cities)
        {
            _geneticAlgorithmController.CityModels = cities;
            _geneticAlgorithmController.MinimalizeCoords();

            _progressWindow.Dispatcher.Invoke(() =>
            {
                _progressWindow.Close();

                // fit the whole map into the visible area
                _mapScale = DrawingCitiesController.FitScale(_geneticAlgorithmController.CityModels,
                    MapScrollViewer.Viewport.Width - MapPadding, MapScrollViewer.Viewport.Height - MapPadding);

                var drawingCities = new DrawingCitiesController(_geneticAlgorithmController.CityModels.ToArray(), _mapScale);
                drawingCities.DrawPoints(MapGrid);
            });
        }

        private void ButtonStart_Click(object sender, RoutedEventArgs e)
        {
            DisableAllControls();
			if (_stopwatch == null)
			{
				_stopwatch = Stopwatch.StartNew();
			}
			else
			{
				_stopwatch.Restart();
			}

            _infoBacklog = new List<Tuple<int, ulong, double, ulong>>(_viewModel.MaxGenerationCount);

            _geneticAlgorithmController.OnAlgorithmStateHasChangedEvent += OnAlgorithmStateHasChangedEvent;
            _geneticAlgorithmController.OnAlgorithmFinishedEvent += OnAlgorithmFinishedEvent;
            _geneticAlgorithmController.OnLogChangedEvent += OnLogChangedEvent;

            _algorithmCancellationToken = new CancellationTokenSource();
            Task.Factory.StartNew(() => _geneticAlgorithmController.DoAlgorithm(_algorithmCancellationToken.Token),
                _algorithmCancellationToken.Token);
        }

        private void OnLogChangedEvent(Tuple<int, ulong, double, ulong> info)
        {
            _infoBacklog.Add(info);
        }

        private void OnAlgorithmFinishedEvent()
        {
            // runs on the worker thread - Avalonia requires UI updates on the UI thread
            Dispatcher.Invoke(EnableAllControls);
            ClearAndSaveAll();
        }

        private void OnAlgorithmStateHasChangedEvent(int progress, Individual bestInd, int bestGenNum)
        {
            // Called from the worker thread on every generation. A blocking Dispatcher.Invoke here flooded
            // the UI thread and froze the window, so only the latest state is kept and the UI picks it up
            // when idle (Background priority runs after input and rendering).
            var previous = Interlocked.Exchange(ref _pendingState,
                new Tuple<int, Individual, int>(progress, bestInd, bestGenNum));

            if (previous == null)
                Dispatcher.Post(ShowAlgorithmState, DispatcherPriority.Background);
        }

        private void ShowAlgorithmState()
        {
            var state = Interlocked.Exchange(ref _pendingState, null);
            if (state == null)
                return;

            var progress = state.Item1;
            var bestInd = state.Item2;
            var bestGenNum = state.Item3;

            var drawingRoutes = new DrawingCitiesController(bestInd.CityModels, _mapScale);

            if (!_algorithmCancellationToken.IsCancellationRequested)
                _viewModel.ProgressBarValue = progress;

            if (bestGenNum != _lastBest)
            {
                drawingRoutes.DrawRoutes(MapGrid);
                _viewModel.BestInfo = new[] {bestInd.OverallDistance.ToString(), bestGenNum.ToString()};
                _bestInd = bestInd;
            }

            _viewModel.CurrentGeneration = progress;
        }

        private void ButtonStop_Click(object sender, RoutedEventArgs e)
        {
            EnableAllControls();
            if (_algorithmCancellationToken != null)
                _algorithmCancellationToken.Cancel();
            _viewModel.ProgressBarValue = 0;

            ClearAndSaveAll();
        }

        private void ButtonHillStart_Click(object sender, RoutedEventArgs e)
        {
            DisableAllControls();

            _infoBacklog = new List<Tuple<int, ulong, double, ulong>>(_viewModel.MaxGenerationCount);

            var hill = new HillClimbing(_viewModel, _geneticAlgorithmController.CityModels);
            hill.OnAlgorithmStateHasChangedEvent += OnAlgorithmStateHasChangedEvent;
            hill.OnAlgorithmFinishedEvent += OnAlgorithmFinishedEvent;
            hill.OnLogChangedEvent += OnLogChangedEvent;

            _algorithmCancellationToken = new CancellationTokenSource();

            Task.Factory.StartNew(() => hill.DoAlgorithm(_algorithmCancellationToken.Token),
                _algorithmCancellationToken.Token);
        }

        private async void ButtonSaveBMP_Click(object sender, RoutedEventArgs e)
        {
            if (_bestInd != null)
            {
                var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions());

                if (file != null)
                {
                    DrawingCitiesController drawingCities =
                        new DrawingCitiesController(_bestInd.CityModels, _mapScale);

                    var bmp = drawingCities.GenerateBitmap((int)MapGrid.Bounds.Width, (int)MapGrid.Bounds.Height);

                    try
                    {
                        using (var stream = await file.OpenWriteAsync())
                            bmp.Save(stream, PngBitmapEncoderOptions.Default);
                    }
                    catch (Exception exception)
                    {
                        await MessageBox.Show(this, exception.Message);
                    }
                }
            }
        }
    }
}