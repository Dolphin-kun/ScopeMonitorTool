using System.Windows.Controls;
using YukkuriMovieMaker.Plugin;

namespace ScopeMonitorTool.View
{
    public partial class ScopeMonitorControl : UserControl, ITimelineToolViewModel
    {
        public ScopeMonitorControl()
        {
            InitializeComponent();
        }

        public void SetTimelineToolInfo(TimelineToolInfo info)
        {
        }
    }
}
