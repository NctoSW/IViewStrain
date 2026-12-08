using IViewStrain.Models.Charts;
using IViewStrain.View;
using IViewStrain.View.ViewWindows;

namespace IViewStrain.Repository.Interfaces
{
    public interface ISyncService
    {
        /// <summary>
        /// Список дополнительных окон с графиками
        /// ( <see cref="ChartViewControls"/> )
        /// </summary>
        public IReadOnlyList<ChartViewWindow> ChartViewWindows { get; }
        /// <summary>
        /// Список контроллов отображения графиков
        /// </summary>
        public IReadOnlyList<ChartViewControl> ChartViewControls { get; }
        /// <summary>
        /// Список графиков
        /// </summary>
        public IReadOnlyList<ChartConstructor> ChartConstructors { get; }
    }
}
