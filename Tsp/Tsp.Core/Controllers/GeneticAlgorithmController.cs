using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using Tsp.Comparers;
using Tsp.Helpers;
using Tsp.Models;
using Tsp.ViewModels;

namespace Tsp.Controllers
{
	public class GeneticAlgorithmController
	{
		public GeneticAlgorithmController(OptionsViewModel optionsViewModel)
		{
			_optionsViewModel = optionsViewModel;
			_pastPopulations = new Population[_optionsViewModel.MaxGenerationCount];
			_randomGenerator = new Random();
		}

		public GeneticAlgorithmController(List<CityModel> cityModels, OptionsViewModel optionsViewModel)
			: this(optionsViewModel)
		{
			_cityModels = cityModels;
		}
		private OptionsViewModel _optionsViewModel;
		private Random _randomGenerator;

		private List<CityModel> _cityModels;

		public List<CityModel> CityModels
		{
			get { return _cityModels; }
			set
			{
				_cityModels = value;
			}
		}

		private Population[] _pastPopulations;
		private int _currentGenerationNum = 0;

		public Population[] PastPopulations
		{
			get { return _pastPopulations; }
			set { _pastPopulations = value; }
		}

		private Individual _bestIndividual;

		private int _bestGenerationNumber;

		public int BestGenerationNumber
		{
			get { return _bestGenerationNumber; }
			private set { _bestGenerationNumber = value; }
		}

		private Individual GenerateIndividualWithRandomNearestNeighbour()
		{
			int numberOfCities = _cityModels.Count();
			Random random = new Random();

			var startCity = _cityModels[random.Next(numberOfCities)];

			List<CityModel> tour = new List<CityModel>(numberOfCities)
			{
				startCity
			};

			HashSet<CityModel> unvisited = [.. _cityModels];
			unvisited.Remove(startCity);

			while (unvisited.Count() > 0)
			{
				CityModel currentCity = tour.Last();
				CityModel firstUnvisited = unvisited.First();

				double shortestRoute = DistanceStaticMemoryCache.GetCachedValueOrCalculate(firstUnvisited, currentCity);
				CityModel nearestNeighbour = unvisited.First();

				foreach (CityModel city in unvisited)
				{
					var routeLength = DistanceStaticMemoryCache.GetCachedValueOrCalculate(city, currentCity);
					if (shortestRoute < 0 || routeLength < shortestRoute)
					{
						shortestRoute = routeLength;
						nearestNeighbour = city;
					}
				}

				tour.Add(nearestNeighbour);
				unvisited.Remove(nearestNeighbour);
			}

			return new Individual() { CityModels = tour.ToArray() };
		}

		private void PrintAndStoreEvaluateInfo(Tuple<ulong, Individual, double, ulong> info)
		{
			// Console.WriteLine("Generation #{0}, current best fitness: {1}, average: {2}, worst: {3}", _currentGenerationNum, info.Item1, info.Item3, info.Item4);
			if (OnLogChangedEvent != null)
				OnLogChangedEvent(new Tuple<int, ulong, double, ulong>(_currentGenerationNum, info.Item1, info.Item3, info.Item4));
		}

		private Population InitPopulation()
		{
			var workerList = new ConcurrentBag<Individual>();

			Parallel.For(0, _optionsViewModel.PopulationSize, i =>
			{
				workerList.Add(GenerateIndividualWithRandomNearestNeighbour());
			});

			return new Population(workerList.ToList());
		}

		private Tuple<ulong, Individual, double, ulong> EvaluatePopAndSetBest(Population pop)
		{
			var best = pop.GetBestFitness();

			if (_bestIndividual != null && best.Item2.Fitness < _bestIndividual.Fitness)
			{
				_bestGenerationNumber = _currentGenerationNum;
				_bestIndividual = best.Item2;
			}
			else if (_bestIndividual == null)
			{
				_bestGenerationNumber = _currentGenerationNum;
				_bestIndividual = best.Item2;
			}

			return best;
		}

		private Individual[] Select(Individual[] individuals)
		{
			var workerList = new List<Individual>();

			// pick random individuals
			foreach (Individual individual in individuals)
			{
				if (_randomGenerator.Next(100) < _optionsViewModel.SelectionProbablityOfTournamentParticipation * 100d)
				{
					workerList.Add(individual);
				}
			}

			return workerList.ToArray();
		}

		private Individual[] Crossover(Individual[] parents)
		{
			var random = new Random();
			var parentsStack = new Stack<Individual>(parents);
			var numberOfCities = _cityModels.Count();
			var offsprings = new List<Individual>();
			var numberOfCitiesToCopy = numberOfCities * 0.3;

			// if no more 2 parents left - end
			while (parentsStack.Count >= 2)
			{
				var workerList = new List<CityModel>();
				var parentOne = parentsStack.Pop();
				var parentTwo = parentsStack.Pop();

				// choose random starting city ID (number)
				var startCity = _cityModels[(int)random.NextInt64(numberOfCities - 1)];

				static bool CityEquality(CityModel a, CityModel b) => a.CityNumber == b.CityNumber;

				// locate starting city in parent 1 (array index)
				var startIdOne = Array.FindIndex(parentOne.CityModels, x => CityEquality(x, startCity));
				var parentOneAligned = parentOne.CityModels.Take(startIdOne..numberOfCities).Concat(parentOne.CityModels.Take(0..startIdOne)).ToArray();

				// locate starting city in parent 2 (array index)
				var startIdTwo = Array.FindIndex(parentTwo.CityModels, x => CityEquality(x, startCity));
				var parentTwoAligned = parentTwo.CityModels.Take(startIdTwo..numberOfCities).Concat(parentTwo.CityModels.Take(0..startIdTwo)).ToArray();

				var citiesVisitedIds = new HashSet<int>(numberOfCities);

				foreach (CityModel cityTwo in parentTwoAligned.ToArray())
				{
					// if all copied just break
					if (numberOfCitiesToCopy <= 0)
					{
						break;
					}

					numberOfCitiesToCopy--;

					workerList.Add(cityTwo);
					citiesVisitedIds.Add(cityTwo.CityNumber);
				}

				foreach (CityModel cityOne in parentOneAligned)
				{
					// if we used all cities, we are done
					if (citiesVisitedIds.Count() == numberOfCities)
					{
						break;
					}

					// if not added yet, take from parent one
					if (!citiesVisitedIds.Contains(cityOne.CityNumber))
					{
						workerList.Add(cityOne);
						citiesVisitedIds.Add(cityOne.CityNumber);
					}

				}

				if (workerList.Count() != numberOfCities)
				{
					throw new Exception($"New individual has wrong number of cities expected: {numberOfCities}, actual: {workerList.Count()}");
				}
				else
				{
					offsprings.Add(new Individual() { CityModels = workerList.ToArray() });
				}
			}

			return offsprings.ToArray();
		}

		private Individual[] CrossoverAsync(Individual[] individuals)
		{
			var workerList = new ConcurrentBag<Individual[]>();
			var chunkSize = individuals.Count() / Environment.ProcessorCount;
			Parallel.ForEach(Partitioner.Create(0, individuals.Length, chunkSize),
			chunk =>
			{
				workerList.Add(Crossover(individuals.Take(chunk.Item1..chunk.Item2).ToArray()));
			});

			return workerList.Aggregate(new Individual[0], (acc, item) => acc.Concat(item).ToArray());
		}

		private Individual[] Mutate(Individual[] individuals, double currentMutationPropability)
		{
			int segmentSize = _optionsViewModel.ShuffleChunkSize;
			int numberOfCities = _cityModels.Count();
			var random = new Random();
			var workerList = new List<Individual>();

			if (numberOfCities < segmentSize)
			{
				throw new Exception($"Not enough cities for mutation, at least {segmentSize} required");
			}

			foreach (Individual individual in individuals)
			{
				if (_randomGenerator.NextInt64(100) < currentMutationPropability * 100d)
				{
					var mutationVariant = random.Next(2);

					var startingPoint = random.Next(numberOfCities - segmentSize);
					var mutant = new Individual() { CityModels = individual.CityModels.ToArray() };

					switch (mutationVariant)
					{
						case 0:
							// shuffle segment of N cities
							for (int i = 0; i < segmentSize; i++)
							{
								var sourcePos = startingPoint + i;
								var targetPos = startingPoint + random.NextInt64(segmentSize);

								var sourceCity = mutant.CityModels[sourcePos];
								var targetCity = mutant.CityModels[targetPos];

								mutant.CityModels[targetPos] = sourceCity;
								mutant.CityModels[sourcePos] = targetCity;

							}
							break;
						default:
							// reverse a segment
							Array.Reverse(mutant.CityModels, startingPoint, segmentSize);
							break;
					}
					Array.Reverse(mutant.CityModels, startingPoint, segmentSize);


					workerList.Add(mutant);
				}
			}

			return workerList.ToArray();
		}

		private Individual[] MutateAsync(Individual[] individuals, double currentMutationPropability)
		{
			var workerList = new ConcurrentBag<Individual[]>();
			var chunkSize = individuals.Count() / Environment.ProcessorCount;
			Parallel.ForEach(Partitioner.Create(0, individuals.Length, chunkSize),
			chunk =>
			{
				workerList.Add(Mutate(individuals.Take(chunk.Item1..chunk.Item2).ToArray(), currentMutationPropability));
			});

			return workerList.Aggregate(new Individual[0], (acc, item) => acc.Concat(item).ToArray());
		}

		private Population Replace(Individual[] currentPopulation, Individual[] offsprings, Individual[] mutants)
		{
			Comparison<Individual> comparer = (ind1, ind2) => ind1.CalculateFitness().CompareTo(ind2.CalculateFitness());

			// evaluate and sort parents
			currentPopulation.Sort(comparer);

			// evaluate and sort offsprings
			offsprings.Sort(comparer);

			// evaluate and sort mutants
			mutants.Sort(comparer);

			// half for offsprings, quater for mutants, quater for best current
			var populationSize = _optionsViewModel.PopulationSize;
			var halfPoint = populationSize / 2;
			var quaterPoint = populationSize / 4;

			var finalPopulation = offsprings.Take(0..halfPoint)
			.Concat(mutants.Take(0..quaterPoint))
			.Concat(currentPopulation.Take(0..quaterPoint));

			// if because of rounding we are above or below, fill with parents/truncate
			var finalPopulationSize = finalPopulation.Count();
			if (finalPopulationSize > populationSize)
			{
				finalPopulation = finalPopulation.Take(0..(populationSize - 1));
			}
			else if (finalPopulationSize < populationSize)
			{
				var missingCount = populationSize - finalPopulationSize;
				finalPopulation = finalPopulation.Concat(currentPopulation.Take(quaterPoint..(quaterPoint + missingCount)));
			}

			return new Population(finalPopulation.ToList());
		}

		public void DoAlgorithm(CancellationToken token)
		{
			DistanceStaticMemoryCache.Init(_cityModels.Count());
			_bestIndividual = null;
			_bestGenerationNumber = 0;
			_optionsViewModel.BestInfo = null;

			var currentMutationPropability = _optionsViewModel.MutationProbability;
			var mutationDeclineStep = (currentMutationPropability - 0.01d) / _optionsViewModel.MaxGenerationCount;

			Population pop = InitPopulation();

			var evaluate = EvaluatePopAndSetBest(pop);
			PrintAndStoreEvaluateInfo(evaluate);

			_currentGenerationNum++;

			while (_optionsViewModel.MaxGenerationCount > _currentGenerationNum)
			{
				var currentPopulation = pop.GetIndividualsCopy();

				var parents = Select(currentPopulation);
				var offsprings = CrossoverAsync(parents);

				var mutants = MutateAsync(currentPopulation, currentMutationPropability);

				pop = Replace(currentPopulation, offsprings, mutants);

				evaluate = EvaluatePopAndSetBest(pop);
				PrintAndStoreEvaluateInfo(evaluate);

				_currentGenerationNum++;
				currentMutationPropability -= mutationDeclineStep;

				if (OnAlgorithmStateHasChangedEvent != null)
					OnAlgorithmStateHasChangedEvent(_currentGenerationNum, _bestIndividual, _bestGenerationNumber);

				if (token.IsCancellationRequested)
					break;
			}

			if (OnAlgorithmFinishedEvent != null)
				OnAlgorithmFinishedEvent();
		}

		/// <summary>
		/// Minimalizing coords (ex. from 5210.11 4850.44 to 1210.11 850.44 - changing relative "0,0" point)
		/// </summary>
		public void MinimalizeCoords()
		{
			double minX = _cityModels[0].CityX;
			double minY = _cityModels[0].CityY;

			foreach (var cityModel in _cityModels)
			{
				if (cityModel.CityX < minX)
					minX = cityModel.CityX;

				if (cityModel.CityY < minY)
					minY = cityModel.CityY;
			}

			foreach (var cityModel in _cityModels)
			{
				cityModel.CityX -= minX;
				cityModel.CityY -= minY;
			}
		}

		public delegate void OnLogChangedEventHandler(Tuple<int, ulong, double, ulong> info);

		public event OnLogChangedEventHandler OnLogChangedEvent;

		public delegate void OnAlgorithmFinishedEventHandler();

		public event OnAlgorithmFinishedEventHandler OnAlgorithmFinishedEvent;

		public delegate void OnAlgorithmStateHasChangedEventHandler(int progress, Individual best, int bestGenNum);

		public event OnAlgorithmStateHasChangedEventHandler OnAlgorithmStateHasChangedEvent;
	}
}
