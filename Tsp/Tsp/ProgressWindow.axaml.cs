using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using Tsp.Controllers;

namespace Tsp
{
    /// <summary>
    /// Interaction logic for ProgressWindow.xaml
    /// </summary>
    public partial class ProgressWindow : Window
    {
        public ProgressWindow()
        {
            InitializeComponent();
        }

        public void ListenChangesFrom(LoadTspFileController loadTspFile)
        {
            loadTspFile.OnLoadingProgressChangedEvent += loadTspFile_OnLoadingProgressChangedEvent;
            loadTspFile.OnLoadingStateChangedEvent += loadTspFile_OnLoadingStateChangedEvent;
        }


        void loadTspFile_OnLoadingStateChangedEvent(string change)
        {
            this.Dispatcher.Invoke(new Action(() => Status.Text = change), DispatcherPriority.Normal);
        }

        void loadTspFile_OnLoadingProgressChangedEvent(int progress)
        {
             this.Dispatcher.Invoke(new Action(() => LoadProgress.Value = progress), DispatcherPriority.Normal);
        }
    }
}
