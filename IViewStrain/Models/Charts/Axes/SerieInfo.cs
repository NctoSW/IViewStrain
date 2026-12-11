using Ncto.Luk.Charts.WPF;

namespace IViewStrain.Models.Charts.Axes
{
    public class SerieInfo
    {
        public readonly SerieId Id;
        public readonly string Title;
        public readonly ChartSerieBaseWPF Serie;
        public bool IsVisibile => Serie.Visible;

        public SerieInfo(SerieId id, string title, ChartSerieBaseWPF serie)
        {
            Id = id;
            Title = title;
            Serie = serie;
        }
    }
}
