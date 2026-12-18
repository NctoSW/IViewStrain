using Ncto.Luk.Charts.WPF;

namespace IViewStrain.Models.Charts.Axes
{
    public class AxisInfo
    {
        public readonly AxisType AxisType;
        public readonly ChartWPF Chart;
        public ChartAxis Axis;
        public bool IsSeries => SeriesInfo.Count > 0;
        public List<ChartLayer> Layer { get; private set; }
        public List<SerieInfo> SeriesInfo { get; private set; }
        public bool IsVisible => Axis.IsVisible;

        public AxisInfo(ChartWPF chart, AxisType axisType, ChartAxis axis)
        {
            Chart = chart;
            AxisType = axisType;
            Axis = axis;

            SeriesInfo = new();
            Layer = new();
        }

        /// <summary>
        /// Добавить серию
        /// </summary>
        /// <param name="serieInfo"></param>
        public void AddSerie(SerieInfo serieInfo)
        {
            SeriesInfo.Add(serieInfo);
        }
        /// <summary>
        /// Удалить серию
        /// </summary>
        /// <param name="serieInfo"></param>
        public void RemoveSerie(SerieInfo serieInfo)
        {
            Chart.RemoveSerie(serieInfo.Serie);
            SeriesInfo.Remove(serieInfo);
        }
        /// <summary>
        /// Очистить серии
        /// </summary>
        public void ClearAllSeries()
        {
            foreach (var si in SeriesInfo)
            {
                Chart.RemoveSerie(si.Serie);
            }
            SeriesInfo.Clear();
        }
        /// <summary>
        /// Добавить слой
        /// </summary>
        /// <param name="layer"></param>
        public void AddLayer(ChartLayer layer)
        {
            Layer.Add(layer);
        }
    }
}
