using System.Windows.Media;
using IViewStrain.Models.Charts.Axes;
using IViewStrain.Models.Events;
using Ncto.Luk.Charts.WPF;
using Ncto.Luk.Drawing;
using Ncto.Luk.PigData.Generic;

namespace IViewStrain.Repository.Interfaces.Charts
{
    public interface IChartHandler
    {
        /// <summary>
        /// Событие, обновление графика
        /// </summary>
        public event ChartsRefreshEventHandler ChartRefreshEvent;
        /// <summary>
        /// Событие, обновление оси
        /// </summary>
        public event AxisRefreshEventHandler AxisRefreshEvent;
        /// <summary>
        /// Событие, зумирование графика
        /// </summary>
        public event ZoomInChartEventHandler ZoomInChartEvent;
        /// <summary>
        /// Событие, зумирование графика
        /// </summary>
        public event ZoomOutChartEventHandler ZoomOutChartEvent;

        /// <summary>
        /// Цвет оси
        /// </summary>
        /// <param name="color"></param>
        public void SetColorAxis(Brush color);
        /// <summary>
        /// Цвет фона ChartWPF
        /// </summary>
        /// <param name="color"></param>
        public void SetColorBackground(Brush color);
        /// <summary>
        /// Диапазон дистанции прогона
        /// </summary>
        /// <param name="range"></param>
        public void SetRangeDistance(Range<double> range);
        /// <summary>
        /// Размер измерителя
        /// </summary>
        /// <param name="size"></param>
        public void SetSizeMeasurer(int size);
        /// <summary>
        /// Задать положение оси
        /// </summary>
        public void SetAxisRange(CommandId axisType, SpanRange range);
        /// <summary>
        /// Возвращает ChartWPF
        /// </summary>
        /// <returns></returns>
        public ChartWPF GetChartWPF();
        /// <summary>
        /// Возвращает список осей
        /// </summary>
        /// <returns></returns>
        public List<AxisInfo> GetAxisInfos();
        /// <summary>
        /// Возвращает список слоев
        /// </summary>
        /// <returns></returns>
        public List<ChartLayer> GetLayers();
        /// <summary>
        /// Обновиить график
        /// </summary>
        public void Refresh();
    }
}
