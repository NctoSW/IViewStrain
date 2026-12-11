using Ncto.Luk.Charts.WPF;

namespace IViewStrain.Models.Charts.Axes
{
    public class AxisInfo
    {
        public readonly AxisType AxisType;
        public readonly ChartWPF Chart;
        public readonly string Title;
        public ChartAxis Axis;
        public List<ChartLayer> Layer { get; private set; }
        public List<SerieInfo> SeriesInfo { get; private set; }
        public bool IsVisible => Axis.IsVisible;

        public AxisInfo(ChartWPF chart, AxisType axisType, string title, ChartAxis axis)
        {
            Chart = chart;
            AxisType = axisType;
            Title = title;
            Axis = axis;

            SeriesInfo = new();
            Layer = new();
        }
    }
}
