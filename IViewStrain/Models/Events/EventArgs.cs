using System.Windows;
using System.Windows.Media;
using IViewStrain.Models.Charts.Measurers;
using Ncto.Luk.Drawing;

namespace IViewStrain.Models.Events
{
    //************* Charts *************

    //############# Событие об обновлении графиков
    public delegate void ChartsRefreshEventHandler(object senderControl, ChartsRefreshEventArgs e);
    public class ChartsRefreshEventArgs : EventArgs
    {
        public CommandId AxisType { get; }
        public bool IsUpdate { get; }
        public bool IsUpdateMeasurer { get; }

        public ChartsRefreshEventArgs(CommandId axisType, bool isUpdate, bool isUpdateMeasurer = true)
        {
            AxisType = axisType;
            IsUpdate = isUpdate;
            IsUpdateMeasurer = isUpdateMeasurer;
        }
    }

    //############# Изменение оси
    public delegate void AxisRefreshEventHandler(object senderControl, AxisRefreshEventArgs e);
    public class AxisRefreshEventArgs : EventArgs
    {
        public CommandId AxisType { get; }
        public SpanRange Range { get; }
        public bool IsUpdate { get; }

        public AxisRefreshEventArgs(CommandId axisType, SpanRange range, bool isUpdate)
        {
            AxisType = axisType;
            Range = range;
            IsUpdate = isUpdate;
        }
    }

    //############# Отдалить зум (К 0-му)
    public delegate void ZoomOutChartEventHandler(object senderControl, ZoomChartEventArgs e);

    //############# Прибавить зум
    public delegate void ZoomInChartEventHandler(object senderControl, ZoomChartEventArgs e);
    public class ZoomChartEventArgs : EventArgs
    {
        public SpanRange SpanAxisX { get; }
        public SpanRange SpanAxisY { get; }

        public ZoomChartEventArgs(SpanRange axisX, SpanRange axisY)
        {
            SpanAxisX = axisX;
            SpanAxisY = axisY;
        }
    }

    //############# Клик по графику
    public delegate void ClickAreaChartEventHandler(object senderControl, ClickAreaChartEventArgs e);
    public class ClickAreaChartEventArgs : EventArgs
    {
        public Point Point { get; }
        public string UId { get; }
        public ClickAreaChartEventArgs(Point point, string uid)
        {
            Point = point;
            UId = uid;
        }
    }


    //************* Measurers *************

    //############# Включение измерителей
    public delegate void MeasurerEventHandler(object senderControl, MeasurerEventArgs e);
    public class MeasurerEventArgs : EventArgs
    {
        public CommandId CommandId { get; }
        public CommandId MeasurerType { get; }

        public MeasurerEventArgs(CommandId commandId, CommandId measurerType)
        {
            CommandId = commandId;
            MeasurerType = measurerType;
        }
    }

    //############# Сбросить измерители
    public delegate void ResetMeasurersEventHandler(object senderControl, ResetMeasurersEventArgs e);
    public class ResetMeasurersEventArgs : EventArgs
    {
        public bool Collapsed { get; }

        public ResetMeasurersEventArgs(bool collapsed)
        {
            Collapsed = collapsed;
        }
    }

    //############# Сбросить выбранный измеритель
    public delegate void ResetMeasurerEventHandler(object senderControl, ResetMeasurerEventArgs e);
    public class ResetMeasurerEventArgs
    {
        public MeasurerType MeasurerType { get; }

        public ResetMeasurerEventArgs(MeasurerType measurerType)
        {
            MeasurerType = measurerType;
        }
    }

    //############# Изменение измерителя
    public delegate void ChangingMeasurerEventHandler(object senderControl, ChangingMeasurerEventArgs e);
    public class ChangingMeasurerEventArgs : EventArgs
    {
        public SpanRange RangeX { get; }
        public SpanRange RangeY { get; }
        public SpanRange RangeYDp { get; }
        public SpanRange RangeYStart { get; }
        public SpanRange RangeYEnd { get; }
        public MeasurerType MeasurerType { get; }
        public SolidColorBrush Color { get; }
        public object Tag { get; }

        public ChangingMeasurerEventArgs(SpanRange rangeX, SpanRange rangeY, MeasurerType measurerType, SolidColorBrush color, object tag = null)
        {
            RangeX = rangeX;
            RangeY = rangeY;
            MeasurerType = measurerType;
            Color = color;
            RangeYDp = SpanRange.Empty;
            RangeYStart = SpanRange.Empty;
            RangeYEnd = SpanRange.Empty;
            Tag = tag;
        }

        public ChangingMeasurerEventArgs(SpanRange rangeX, SpanRange rangeY, MeasurerType measurerType, SolidColorBrush color, SpanRange rangeYDp, SpanRange rangeYStart, SpanRange rangeYEnd)
        {
            RangeX = rangeX;
            RangeY = rangeY;
            MeasurerType = measurerType;
            Color = color;
            RangeYDp = rangeYDp;
            RangeYStart = rangeYStart;
            RangeYEnd = rangeYEnd;
        }
    }

    //############# Тип измерителя
    public delegate void MeasurerTypeEventHandler(object senderControl, MeasurerTypeEventArgs e);
    public class MeasurerTypeEventArgs : EventArgs
    {
        public MeasurerType MeasurerType { get; }
        public MeasurerTypeEventArgs(MeasurerType measurerType)
        {
            MeasurerType = measurerType;
        }
    }
}
