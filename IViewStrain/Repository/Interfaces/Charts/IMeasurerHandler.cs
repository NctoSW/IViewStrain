using System.Windows.Media;
using IViewStrain.Models.Charts.Measurers;
using IViewStrain.Models.Events;
using Ncto.Luk.Charts.WPF;
using Ncto.Luk.Drawing;

namespace IViewStrain.Repository.Interfaces.Charts
{
    public interface IMeasurerHandler
    {
        /// <summary>
        /// Сабытие, при нажатие на график
        /// </summary>
        public event ClickAreaChartEventHandler ClickAreaChartEvent;
        /// <summary>
        /// Событие, сбрасывает все измерители
        /// </summary>
        public event ResetMeasurersEventHandler ResetMeasurersEvent;
        /// <summary>
        /// Событие, сбрасывает выбранный измеритель
        /// </summary>
        public event ResetMeasurerEventHandler ResetMeasurerEvent;
        /// <summary>
        /// Событие, при изменении измерителя
        /// </summary>
        public event ChangingMeasurerEventHandler ChangingMeasurerEvent;
        /// <summary>
        /// Событие, изменение типа измерителя
        /// </summary>
        public event MeasurerTypeEventHandler MeasurerTypeEvent;
        
        /// <summary>
        /// Задать тип измерителя
        /// </summary>
        /// <param name="measurerType"></param>
        public void SetMeasurerType(MeasurerType measurerType);
        /// <summary>
        /// Задать активный измеритель
        /// </summary>
        /// <param name="measurer"></param>
        public void SetActiveMeasurer(ChartMeasurer measurer);
        /// <summary>
        /// Задать положение измерителя
        /// </summary>
        /// <param name="rangeX"></param>
        /// <param name="rangeY"></param>
        /// <param name="measurer"></param>
        public void SetRangesMeasurer(SpanRange rangeX, SpanRange rangeY, MeasurerType measurerType, bool isSelected, object tag);
        /// <summary>
        /// Задать положение измерителя
        /// </summary>
        /// <param name="rangeX"></param>
        /// <param name="rangeY"></param>
        /// <param name="measurer"></param>
        /// <param name="isSelected"></param>
        public void SetRangesMeasurer(SpanRange rangeX, SpanRange rangeY, ChartMeasurer measurer, bool isSelected);
        /// <summary>
        /// Задать цвет измерителя
        /// </summary>
        /// <param name="measurerColor"></param>
        public void SetMeasurerColor(SolidColorBrush measurerColor);
        /// <summary>
        /// Задать цвет рамки особеннсоти
        /// </summary>
        /// <param name="frameColor"></param>
        public void SetMeasurerFrameColor(SolidColorBrush frameColor);
        /// <summary>
        /// Возвращает список измерителей
        /// </summary>
        /// <returns></returns>
        public List<ChartMeasurer> GetMeasurers();
    }
}
