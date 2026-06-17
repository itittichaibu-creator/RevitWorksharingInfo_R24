using System;
using System.Windows;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitWorksharingInfo_R24.UI
{
    public partial class WorksharingWindow : Window
    {
        private Document _doc;
        private ExternalEvent _exEvent;
        private WorksharingEventHandler _handler;
        private DispatcherTimer _timer;

        public WorksharingWindow(Document doc, ExternalEvent exEvent, WorksharingEventHandler handler)
        {
            InitializeComponent();
            _doc = doc;
            _exEvent = exEvent;
            _handler = handler;

            // Setup callback
            _handler.OnResultReady = OnResultReady;

            // Setup polling timer (checks every 500ms)
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(500);
            _timer.Tick += Timer_Tick;
            _timer.Start();

            // Trigger immediately to show initial selection
            _exEvent.Raise();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // The handler will check internally if selection has actually changed
            // before doing the heavy lifting to avoid performance issues
            _exEvent.Raise();
        }

        private void OnResultReady(WorksharingResultData data)
        {
            Dispatcher.Invoke(() =>
            {
                if (data.HasValidSelection)
                {
                    StatusTextBlock.Visibility = System.Windows.Visibility.Collapsed;
                    DataPanel.Visibility = System.Windows.Visibility.Visible;

                    TxtElementId.Text = data.ElementId;
                    TxtElementName.Text = data.ElementName;
                    TxtCreator.Text = string.IsNullOrEmpty(data.Creator) ? "N/A" : data.Creator;
                    TxtLastModifier.Text = string.IsNullOrEmpty(data.LastChangedBy) ? "N/A" : data.LastChangedBy;
                    TxtOwner.Text = string.IsNullOrEmpty(data.CurrentOwner) ? "None" : data.CurrentOwner;
                }
                else
                {
                    StatusTextBlock.Visibility = System.Windows.Visibility.Visible;
                    DataPanel.Visibility = System.Windows.Visibility.Collapsed;
                    StatusTextBlock.Text = data.HeaderMessage;
                }
            });
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            if (_timer != null)
            {
                _timer.Stop();
            }
        }
    }
}
