using System.Windows.Controls;
using ScopeMonitorTool.ViewModel;

namespace ScopeMonitorTool.View
{
    public partial class ScopeMonitorControl : UserControl
    {
        public ScopeMonitorControl()
        {
            InitializeComponent();
            IsVisibleChanged += (_, _) => UpdateVisibility();
            DataContextChanged += (_, e) =>
            {
                if (e.OldValue is ScopeMonitorViewModel old)
                    old.IsVisible = false;
                UpdateVisibility();
            };
        }

        private void UpdateVisibility()
        {
            if (DataContext is ScopeMonitorViewModel viewModel)
                viewModel.IsVisible = IsVisible;
        }
    }
}
