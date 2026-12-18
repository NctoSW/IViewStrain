using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using IViewStrain.Models.Charts.Axes;
using IViewStrain.Models.Charts.Measurers;
using IViewStrain.Models.Events;
using IViewStrain.Repository.Interfaces.Charts;
using IViewStrain.Repository.VisualConfig;
using Ncto.Luk.Charts;
using Ncto.Luk.Charts.WPF;
using Ncto.Luk.Controls;
using Ncto.Luk.Drawing;
using Ncto.Luk.PigData.Generic;

namespace IViewStrain.View.Charts
{
    /// <summary>
    /// Логика взаимодействия для ChartControl.xaml
    /// </summary>
    public partial class ChartControl : UserControl, IChartMetrics, IChartHandler, IMeasurerHandler
    {
        // Инф-ия активного измерителя
        private ChartMeasurer _activeMeasurer;
        private MeasurerType _activeMeasurerType;
        private double _measurerStartX;
        private Image _chartArea;
        private SolidColorBrush _feaFrameColor;
        private SolidColorBrush _measurerColor;
        private int _sizeFeaFrame;
        // Измерители на графике
        private ChartMeasurer _featureMeasurer;
        private ChartMeasurer _cursorMeasurer;
        // Инф-ия графика
        private readonly List<ChartMeasurer> _measurers = new();
        private readonly List<AxisInfo> _axisInfos = new();
        private readonly List<ChartLayer> _layers = new();
        private double _minDistance = 0;
        private double _maxDistance = 1;
        private bool _isZoomed;
        private bool _axisRightClicked;
        // Axes
        private AxisInfo _distanceAxis;         // Дистанция, м
        private AxisInfo _accelerometerAxis;    // Акселерометры
        private AxisInfo _angleAxis;            // Угловое положение, 360°
        private AxisInfo _curvatureAxis;        // Кривизна, 1/м
        private AxisInfo _gyroscopeAxis;        // Гироскопы
        private AxisInfo _heightAxis;           // Высота, м
        private AxisInfo _odopulseAxis;         // Одоимпульсы
        private AxisInfo _percentAxis;          // Процент, %
        private AxisInfo _radiusAxis;           // Радиус, D
        private AxisInfo _sideYAxis;            // Побочная ось Y, безразмерная
        private AxisInfo _speedAxis;            // Скорость, м/с
        private AxisInfo _temperatureAxis;      // Температура, °C

        private bool _isCtrl => Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl);
        private bool _isShift => Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);

        public event ChartsRefreshEventHandler ChartRefreshEvent;
        public event AxisRefreshEventHandler AxisRefreshEvent;
        public event ZoomInChartEventHandler ZoomInChartEvent;
        public event ZoomOutChartEventHandler ZoomOutChartEvent;
        public event ClickAreaChartEventHandler ClickAreaChartEvent;
        public event ResetMeasurersEventHandler ResetMeasurersEvent;
        public event ResetMeasurerEventHandler ResetMeasurerEvent;
        public event ChangingMeasurerEventHandler ChangingMeasurerEvent;
        public event MeasurerTypeEventHandler MeasurerTypeEvent;

        public ChartControl()
        {
            InitializeComponent();

            InitAxes();
            InitLayers();
            InitMeasurers();
        }

        private static SpanRange CoerceRange(ChartAxis axis, double min, double span)
        {
            span = Math.Abs(span);

            double r = Math.Round(Math.Log10(axis.MajorStep), 0);
            double pow = Math.Round(Math.Pow(10, r), 0);

            span = Math.Round(span / pow, 1) * pow;
            min = Math.Round(min / pow, 1) * pow;

            if (axis.IsCyclic && span > axis.CyclicModulus) span = axis.CyclicModulus;
            
            if (span < axis.MajorStep) span = axis.MajorStep;

            return new SpanRange(min, span);
        }
        private static HittestSeriePointInfo FindSeriePointInfo(List<SerieHittestResult> args)
        {
            HittestSeriePointInfo ptTarget = args[0].Points[0];
            foreach (SerieHittestResult arg in args)
            {
                foreach (HittestSeriePointInfo pt in arg.Points)
                {
                    if (pt.BoundingRect.Left > ptTarget.BoundingRect.Left)
                    {
                        ptTarget = pt;
                    }
                    else
                    {
                        if (pt.BoundingRect.Left == ptTarget.BoundingRect.Left)
                        {
                            if (pt.BoundingRect.Top > ptTarget.BoundingRect.Top)
                            {
                                ptTarget = pt;
                            }
                            else
                            {
                                if (pt.BoundingRect.Top == ptTarget.BoundingRect.Top)
                                {
                                    if (pt.BoundingRect.Width < ptTarget.BoundingRect.Width ||
                                        pt.BoundingRect.Height < ptTarget.BoundingRect.Height)
                                    {
                                        ptTarget = pt;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return ptTarget;
        }
        private void InitAxes()
        {
            ////////////////////////
            // Ось X
            // Дистанция
            _distanceAxis = new(Chart, AxisType.Distance, Chart.XAxes[0]);
            _distanceAxis.Axis.AxisType = ChartAxisType.SecondaryX;
            _distanceAxis.Axis.MajorStep = 0.1;
            _distanceAxis.Axis.TicksCalcMethod = TickCalcMethod.Custom;
            _distanceAxis.Axis.Span = 1;

            // Ось Y
            int count = 0;
            // Aкселерометр
            _accelerometerAxis = new(Chart, AxisType.Accelerometer, Chart.YAxes[count++]);
            _accelerometerAxis.Axis.MajorStep = 0.001;
            _accelerometerAxis.Axis.TicksCalcMethod = TickCalcMethod.Custom;
            _accelerometerAxis.Axis.SetTicksProvider(new FixedStepTicksProvider(), null, null);
            // Угловое положение
            Chart.AddAxis(new ChartAxis(ChartAxisType.PrimaryY));
            _angleAxis = new(Chart, AxisType.Angle, Chart.YAxes[count++]);
            _angleAxis.Axis.Range = new SpanRange(0, 360);
            _angleAxis.Axis.CyclicModulus = 360;
            _angleAxis.Axis.LabelModulus = 360;
            _angleAxis.Axis.MajorStep = 30;
            _angleAxis.Axis.TicksCalcMethod = TickCalcMethod.Custom;
            _angleAxis.Axis.SetTicksProvider(new FixedStepTicksProvider(), null, null);
            // Кривизна
            Chart.AddAxis(new ChartAxis(ChartAxisType.PrimaryY));
            _curvatureAxis = new(Chart, AxisType.Curvature, Chart.YAxes[count++]);
            _curvatureAxis.Axis.MajorStep = 5;
            _curvatureAxis.Axis.TicksCalcMethod = TickCalcMethod.Custom;
            _curvatureAxis.Axis.SetTicksProvider(new FixedStepTicksProvider(), null, null);
            // Гироскоп
            Chart.AddAxis(new ChartAxis(ChartAxisType.PrimaryY));
            _gyroscopeAxis = new(Chart, AxisType.Gyroscope, Chart.YAxes[count++]);
            _gyroscopeAxis.Axis.MajorStep = 0.001;
            _gyroscopeAxis.Axis.TicksCalcMethod = TickCalcMethod.Custom;
            _gyroscopeAxis.Axis.SetTicksProvider(new FixedStepTicksProvider(), null, null);
            // Высота
            Chart.AddAxis(new ChartAxis(ChartAxisType.PrimaryY));
            _heightAxis = new(Chart, AxisType.Height, Chart.YAxes[count++]);
            _heightAxis.Axis.MajorStep = 10;
            _heightAxis.Axis.TicksCalcMethod = TickCalcMethod.Custom;
            _heightAxis.Axis.SetTicksProvider(new FixedStepTicksProvider(), null, null);
            // Одоимпульсы
            Chart.AddAxis(new ChartAxis(ChartAxisType.PrimaryY));
            _odopulseAxis = new(Chart, AxisType.Odopulse, Chart.YAxes[count++]);
            _odopulseAxis.Axis.MajorStep = 50;
            _odopulseAxis.Axis.TicksCalcMethod = TickCalcMethod.Custom;
            _odopulseAxis.Axis.SetTicksProvider(new FixedStepTicksProvider(), null, null);
            // Проценты
            Chart.AddAxis(new ChartAxis(ChartAxisType.PrimaryY));
            _percentAxis = new(Chart, AxisType.Percent, Chart.YAxes[count++]);
            _percentAxis.Axis.MajorStep = 5;
            _percentAxis.Axis.TicksCalcMethod = TickCalcMethod.Custom;
            _percentAxis.Axis.SetTicksProvider(new FixedStepTicksProvider(), null, null);
            // Радиус
            Chart.AddAxis(new ChartAxis(ChartAxisType.PrimaryY));
            _radiusAxis = new(Chart, AxisType.Radius, Chart.YAxes[count++]);
            _radiusAxis.Axis.MajorStep = 5;
            _radiusAxis.Axis.TicksCalcMethod = TickCalcMethod.Custom;
            _radiusAxis.Axis.SetTicksProvider(new FixedStepTicksProvider(), null, null);
            // Побочная ось
            Chart.AddAxis(new ChartAxis(ChartAxisType.PrimaryY));
            _sideYAxis = new(Chart, AxisType.SideY, Chart.YAxes[count++]);
            _sideYAxis.Axis.Range = new SpanRange(0, 1);
            _sideYAxis.Axis.TicksCalcMethod = TickCalcMethod.Custom;
            _sideYAxis.Axis.Visibility = Visibility.Collapsed;
            _sideYAxis.Axis.SetTicksProvider(new FixedStepTicksProvider(), null, null);
            _sideYAxis.Axis.IsReversed = true;
            // Скорость
            Chart.AddAxis(new ChartAxis(ChartAxisType.PrimaryY));
            _speedAxis = new(Chart, AxisType.Speed, Chart.YAxes[count]);
            _speedAxis.Axis.MajorStep = 0.5d;
            _speedAxis.Axis.TicksCalcMethod = TickCalcMethod.Custom;
            _speedAxis.Axis.SetTicksProvider(new FixedStepTicksProvider(), null, null);
            // Tемпература
            Chart.AddAxis(new ChartAxis(ChartAxisType.PrimaryY));
            _temperatureAxis = new(Chart, AxisType.Temperature, Chart.YAxes[6]);
            _temperatureAxis.Axis.MajorStep = 0.5;
            _temperatureAxis.Axis.TicksCalcMethod = TickCalcMethod.Custom;
            _temperatureAxis.Axis.SetTicksProvider(new FixedStepTicksProvider(), null, null);

            // Подписка на события осей
            // Ось X
            _distanceAxis.Axis.MouseDown += MouseAxis_MouseDown;
            _distanceAxis.Axis.MouseWheel += MouseAxis_MouseWheel;
            // Ось Y
            _accelerometerAxis.Axis.MouseDown += MouseAxis_MouseDown;
            _angleAxis.Axis.MouseDown += MouseAxis_MouseDown;
            _curvatureAxis.Axis.MouseDown += MouseAxis_MouseDown;
            _gyroscopeAxis.Axis.MouseDown += MouseAxis_MouseDown;
            _heightAxis.Axis.MouseDown += MouseAxis_MouseDown;
            _odopulseAxis.Axis.MouseDown += MouseAxis_MouseDown;
            _percentAxis.Axis.MouseDown += MouseAxis_MouseDown;
            _radiusAxis.Axis.MouseDown += MouseAxis_MouseDown;
            _speedAxis.Axis.MouseDown += MouseAxis_MouseDown;
            _temperatureAxis.Axis.MouseDown += MouseAxis_MouseDown;

            _accelerometerAxis.Axis.MouseWheel += MouseAxis_MouseWheel;
            _angleAxis.Axis.MouseWheel += MouseAxis_MouseWheel;
            _curvatureAxis.Axis.MouseWheel += MouseAxis_MouseWheel;
            _gyroscopeAxis.Axis.MouseWheel += MouseAxis_MouseWheel;
            _heightAxis.Axis.MouseWheel += MouseAxis_MouseWheel;
            _odopulseAxis.Axis.MouseWheel += MouseAxis_MouseWheel;
            _percentAxis.Axis.MouseWheel += MouseAxis_MouseWheel;
            _radiusAxis.Axis.MouseWheel += MouseAxis_MouseWheel;
            _speedAxis.Axis.MouseWheel += MouseAxis_MouseWheel;
            _temperatureAxis.Axis.MouseWheel += MouseAxis_MouseWheel;

            // Добавление в список
            _axisInfos.Add(_distanceAxis);
            _axisInfos.Add(_accelerometerAxis);
            _axisInfos.Add(_angleAxis);
            _axisInfos.Add(_curvatureAxis);
            _axisInfos.Add(_gyroscopeAxis);
            _axisInfos.Add(_heightAxis);
            _axisInfos.Add(_odopulseAxis);
            _axisInfos.Add(_percentAxis);
            _axisInfos.Add(_radiusAxis);
            _axisInfos.Add(_sideYAxis);
            _axisInfos.Add(_speedAxis);
            _axisInfos.Add(_temperatureAxis);

            // Метка по центру оси
            foreach (var axis in Chart.YAxes)
            {
                axis.IsCenterMarkVisible = true;
            }
            foreach (var axis in Chart.XAxes)
            {
                axis.IsCenterMarkVisible = true;
            }
        }
        private void InitLayers()
        {
            ChartLayer accelerometerLayer = new(Chart, _distanceAxis.Axis, _accelerometerAxis.Axis)
            {
                Uid = LayerId.AccelerometerLayer.GetString()
            };
            _distanceAxis.AddLayer(accelerometerLayer);
            _accelerometerAxis.AddLayer(accelerometerLayer);

            ChartLayer angleLayer = new(Chart, _distanceAxis.Axis, _angleAxis.Axis)
            {
                Uid = LayerId.AngleLayer.GetString()
            };
            _distanceAxis.AddLayer(angleLayer);
            _angleAxis.AddLayer(angleLayer);

            ChartLayer curvatureLayer = new(Chart, _distanceAxis.Axis, _curvatureAxis.Axis)
            {
                Uid = LayerId.CurvatureLayer.GetString()
            };
            _distanceAxis.AddLayer(curvatureLayer);
            _curvatureAxis.AddLayer(curvatureLayer);

            ChartLayer gyroscopeLayer = new(Chart, _distanceAxis.Axis, _gyroscopeAxis.Axis)
            {
                Uid = LayerId.GyroscopeLayer.GetString()
            };
            _distanceAxis.AddLayer(gyroscopeLayer);
            _gyroscopeAxis.AddLayer(gyroscopeLayer);

            ChartLayer heightLayer = new(Chart, _distanceAxis.Axis, _heightAxis.Axis)
            {
                Uid = LayerId.HeightLayer.GetString()
            };
            _distanceAxis.AddLayer(heightLayer);
            _heightAxis.AddLayer(heightLayer);

            ChartLayer odopulseLayer = new(Chart, _distanceAxis.Axis, _odopulseAxis.Axis)
            {
                Uid = LayerId.OdopulseLayer.GetString()
            };
            _distanceAxis.AddLayer(odopulseLayer);
            _odopulseAxis.AddLayer(odopulseLayer);

            ChartLayer percentLayer = new(Chart, _distanceAxis.Axis, _percentAxis.Axis)
            {
                Uid = LayerId.PercentLayer.GetString()
            };
            _distanceAxis.AddLayer(percentLayer);
            _percentAxis.AddLayer(percentLayer);

            ChartLayer radiusLayer = new(Chart, _distanceAxis.Axis, _radiusAxis.Axis)
            {
                Uid = LayerId.RadiusLayer.GetString()
            };
            _distanceAxis.AddLayer(radiusLayer);
            _radiusAxis.AddLayer(radiusLayer);

            ChartLayer sideYLayer = new(Chart, _distanceAxis.Axis, _sideYAxis.Axis)
            {
                Uid = LayerId.SideYLayer.GetString()
            };
            _distanceAxis.AddLayer(sideYLayer);
            _sideYAxis.AddLayer(sideYLayer);

            ChartLayer speedLayer = new(Chart, _distanceAxis.Axis, _speedAxis.Axis)
            {
                Uid = LayerId.SpeedLayer.GetString()
            };
            _distanceAxis.AddLayer(speedLayer);
            _speedAxis.AddLayer(speedLayer);

            ChartLayer temperatureLayer = new(Chart, _distanceAxis.Axis, _temperatureAxis.Axis)
            {
                Uid = LayerId.TemperatureLayer.GetString()
            };
            _distanceAxis.AddLayer(temperatureLayer);
            _temperatureAxis.AddLayer(temperatureLayer);

            // Добавление в список
            _layers.Add(accelerometerLayer);
            _layers.Add(angleLayer);
            _layers.Add(curvatureLayer);
            _layers.Add(gyroscopeLayer);
            _layers.Add(heightLayer);
            _layers.Add(odopulseLayer);
            _layers.Add(percentLayer);
            _layers.Add(radiusLayer);
            _layers.Add(sideYLayer);
            _layers.Add(speedLayer);
            _layers.Add(temperatureLayer);
        }
        private void InitMeasurers()
        {
            _featureMeasurer = Chart.AddMeasurer(_distanceAxis.Axis, _sideYAxis.Axis);
            _featureMeasurer.Uid = MeasurerType.Feature.GetString();
            _featureMeasurer.ActiveStroke = _measurerColor;
            _featureMeasurer.Visibility = Visibility.Collapsed;
            _featureMeasurer.IsVerticalMeasureEnabled = false;
            _featureMeasurer.ChangingEvent += Measurer_ChangingEvent;
            _featureMeasurer.MouseDown += Measurer_MouseDown;
            _featureMeasurer.IsActive = true;

            _cursorMeasurer = Chart.AddMeasurer(_distanceAxis.Axis, _sideYAxis.Axis);
            _cursorMeasurer.SetRanges(new SpanRange(0, 0), new SpanRange(0, 0));
            _cursorMeasurer.Uid = MeasurerType.Cursor.GetString();
            _cursorMeasurer.ActiveStroke = _measurerColor;
            _cursorMeasurer.IsVerticalMeasureEnabled = false;
            _cursorMeasurer.Visibility = Visibility.Collapsed;
            _cursorMeasurer.ChangingEvent += Measurer_ChangingEvent;
            _cursorMeasurer.NoChangeWidth = true;
            _cursorMeasurer.IsActive = true;

            _measurers.Add(_featureMeasurer);
            _measurers.Add(_cursorMeasurer);
        }
        private void ChangeAxisMetricsAndRefresh(ChartAxis axis, double startDelta, double span, bool hasCoerceRange, bool isRefresh, bool hasMinMax = true)
        {
            double axisStartNew = axis.Min;
            double axisSpanNew = span;
            axisStartNew += startDelta;

            // Входит в диапазон min max
            if (hasMinMax)
            {
                if (axisStartNew < _minDistance) axisStartNew = _minDistance;

                if (axisStartNew + axisSpanNew > _maxDistance)
                {
                    axisStartNew = _maxDistance - axisSpanNew;
                }
            }

            // Ось циклична
            if (axis.IsCyclic)
            {
                if (axisSpanNew > axis.CyclicModulus) axisSpanNew = axis.CyclicModulus;
            }

            SpanRange range = new(axisStartNew, axisSpanNew);
            // Минимальный диапазон оси
            if (hasCoerceRange)
            {
                if (axis.MajorStep >= 0.5)
                {
                    range = CoerceRange(axis, axisStartNew, axisSpanNew);
                }
            }
            if (hasMinMax)
            {
                if (range.Min + range.Span > _maxDistance) return;
            }
            axis.Range = range;

            // Обновить график
            if (isRefresh)
            {
                if (axis == _distanceAxis.Axis)
                {
                    ChartRefreshEvent?.Invoke(this, new ChartsRefreshEventArgs(CommandId.Distance, true));
                }
                else
                {
                    ChartRefreshEvent?.Invoke(this, new ChartsRefreshEventArgs(CommandId.Update, true));
                }
            }
        }
        private void OnZoomedEvent(ChartWPF chart, ZoomerEventArgs e)
        {
            bool refresh = false;
            SpanRange spanXNew = SpanRange.Empty;
            SpanRange spanXOld = SpanRange.Empty;
            SpanRange spanYNew = SpanRange.Empty;
            SpanRange spanYOld = SpanRange.Empty;

            foreach (ChartAxis axis in chart.XAxes)
            {
                if (axis == _distanceAxis.Axis)
                {
                    spanXOld = axis.Range;
                    spanXNew = e.ToAxisRange(axis, Chart.DrawAreaPixelSize);
                    axis.Range = spanXNew;
                    refresh = true;
                }
            }

            ZoomInChartEvent?.Invoke(this, new ZoomChartEventArgs(spanXOld, spanYOld));

            if (refresh) ChartRefreshEvent?.Invoke(this, new ChartsRefreshEventArgs(CommandId.Distance, true));
        }

        #region IChartMetrics

        /// <summary>
        /// Gets the height of top elements.
        /// </summary>
        double IChartMetrics.TopObjectsHeight => Chart.TopObjectsHeight;
        /// <summary>
        /// Gets the height of bottom elements.
        /// </summary>
        double IChartMetrics.BottomObjectsHeight => Chart.BottomObjectsHeight;
        /// <summary>
        /// Gets the width of left elements.
        /// </summary>
        double IChartMetrics.LeftObjectsWidth => Chart.LeftObjectsWidth;
        /// <summary>
        /// Gets the width of right elements.
        /// </summary>
        double IChartMetrics.RightObjectsWidth => Chart.RightObjectsWidth;
        /// <summary>
        /// Gets the width of chart.
        /// </summary>
        double IChartMetrics.ActualWidth => Chart.ActualWidth;
        /// <summary>
        /// Gets the height of chart.
        /// </summary>
        double IChartMetrics.ActualHeight => Chart.ActualWidth;

        #endregion

        #region IChartHandler

        public void SetColorAxis(Brush color)
        {
            _distanceAxis.Axis.Foreground = color;
            _accelerometerAxis.Axis.Foreground = color;
            _curvatureAxis.Axis.Foreground = color;
            _gyroscopeAxis.Axis.Foreground = color;
            _heightAxis.Axis.Foreground = color;
            _percentAxis.Axis.Foreground = color;
            _radiusAxis.Axis.Foreground = color;
            _sideYAxis.Axis.Foreground = color;
            _speedAxis.Axis.Foreground = color;
        }
        public void SetColorBackground(Brush color)
        {
            Chart.Background = color;
        }
        public void SetRangeDistance(Range<double> range)
        {
            bool hasRange = range is not null;
            _minDistance = hasRange ? range.LowerBound : 0;
            _maxDistance = hasRange ? range.UpperBound : 0;

            ChangeAxisMetricsAndRefresh(_distanceAxis.Axis, 0, 0, true, true);
        }
        public void SetSizeMeasurer(int size)
        {
            _featureMeasurer.StrokeThickness = size;
            _cursorMeasurer.StrokeThickness = size;
        }
        public void SetAxisRange(CommandId axisType, SpanRange range)
        {
            if (axisType is CommandId.Distance)
            {
                ChartRefreshEvent?.Invoke(this, new ChartsRefreshEventArgs(CommandId.Distance, true));
            }
        }
        public ChartWPF GetChartWPF() => Chart;
        public List<AxisInfo> GetAxisInfos() => _axisInfos;
        public List<ChartLayer> GetLayers() => _layers;
        public void Refresh()
        {
            Chart.Refresh();
        }

        #endregion

        #region IMeasurerHandler

        public void SetMeasurerType(MeasurerType measurerType)
        {
            _activeMeasurer = null;
            foreach (var measurer in Chart.Measurers)
            {
                measurer.Visibility = Visibility.Collapsed;
            }

            _activeMeasurerType = measurerType;
        }
        public void SetActiveMeasurer(ChartMeasurer measurer)
        {
            _activeMeasurer = measurer;
        }
        public void SetRangesMeasurer(SpanRange rangeX, SpanRange rangeY, MeasurerType measurerType, bool isSelected, object tag)
        {
            switch (measurerType)
            {
                case MeasurerType.Feature:
                    _featureMeasurer.SetRanges(rangeX, new SpanRange(0, 1));
                    break;
                case MeasurerType.Cursor:
                    _cursorMeasurer.SetRanges(rangeX, new SpanRange(0, 1));
                    break;
            }
        }
        public void SetRangesMeasurer(SpanRange rangeX, SpanRange rangeY, ChartMeasurer measurer, bool isSelected)
        {
            
        }
        public void SetMeasurerColor(SolidColorBrush measurerColor)
        {
            _measurerColor = measurerColor;
        }
        public void SetMeasurerFrameColor(SolidColorBrush frameColor)
        {
            _feaFrameColor = frameColor;
        }
        public List<ChartMeasurer> GetMeasurers() => _measurers;

        /// <summary>
        /// При создании измерителя
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Chart_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            ToolTipProvider.ResetToolTip();

            if (e.LeftButton is MouseButtonState.Pressed)
            {
                // Сбросить старые измерители
                ResetMeasurersEvent?.Invoke(this, new ResetMeasurersEventArgs(false));

                if (_activeMeasurer is null)
                {
                    switch (_activeMeasurerType)
                    {
                        case MeasurerType.Unknown:
                            _activeMeasurer = _featureMeasurer;
                            MeasurerTypeEvent?.Invoke(this, new MeasurerTypeEventArgs(MeasurerType.Feature));
                            break;
                        case MeasurerType.Feature:
                            _activeMeasurer = _featureMeasurer;
                            break;
                        case MeasurerType.Cursor:
                            _activeMeasurer = _cursorMeasurer;
                            break;
                    }

                    _activeMeasurer.Visibility = Visibility.Visible;
                }

                _activeMeasurer.ChangedEvent -= Measurer_ChangedEvent;
                _activeMeasurer.ChangedEvent += Measurer_ChangedEvent;

                // Получаем начало измерителя
                Point point = e.GetPosition(_chartArea);
                double distance = _distanceAxis.Axis.ScreenToValue(point.X, Chart.DrawAreaPixelSize);

                // Рассчитываем  диапазон измерителя по горизонтали
                SpanRange rX = _activeMeasurer == _cursorMeasurer ? new SpanRange(distance, 0)
                                                                  : new SpanRange(Math.Min(_measurerStartX, distance), Math.Abs(distance - _measurerStartX));
                SpanRange rY = new(0, 1);
                _activeMeasurer.ActiveStroke = _measurerColor;

                // Передаем события на изменения в ChartMediator
                if (_activeMeasurer == _featureMeasurer)
                {
                    _activeMeasurer.SetRanges(rX, rY);
                    ChangingMeasurerEvent?.Invoke(this, new ChangingMeasurerEventArgs(rX,
                                                                                      rY,
                                                                                      _activeMeasurerType,
                                                                                      _activeMeasurer.ActiveStroke));
                }
                else if (_activeMeasurer == _cursorMeasurer)
                {
                    _activeMeasurer.SetRanges(rX, rY);
                    ChangingMeasurerEvent?.Invoke(this, new ChangingMeasurerEventArgs(rX,
                                                                                      SpanRange.Empty,
                                                                                      _activeMeasurerType,
                                                                                      _activeMeasurer.ActiveStroke));
                }

                e.Handled = true;
            }
        }
        /// <summary>
        /// После отпускания мыши, при создании измерителя
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Chart_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            Chart.PreviewMouseMove -= Chart_PreviewMouseMove;
            Chart.PreviewMouseUp -= Chart_PreviewMouseUp;
        }
        /// <summary>
        /// При изменении измерителя
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Measurer_ChangingEvent(object sender, Ncto.Luk.Charts.MeasurerEventArgs e)
        {
            var measuser = sender as ChartMeasurer;
            ToolTipProvider.ResetToolTip();

            if (_activeMeasurer is not null)
            {
                _activeMeasurer.ChangedEvent -= Measurer_ChangedEvent;
                _activeMeasurer.ChangedEvent += Measurer_ChangedEvent;
            }

            ChangingMeasurerEvent?.Invoke(this, new ChangingMeasurerEventArgs(e.RangeX, e.RangeY, _activeMeasurerType, _activeMeasurer.ActiveStroke));
        }
        /// <summary>
        /// После изменения измерителя
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Measurer_ChangedEvent(object sender, Ncto.Luk.Charts.MeasurerEventArgs e)
        {
            if (_activeMeasurer is not null) _activeMeasurer.ChangedEvent -= Measurer_ChangedEvent;

            Chart.PreviewMouseMove -= Chart_PreviewMouseMove;
            ToolTipProvider.ShowToolTip = true;
        }
        /// <summary>
        /// При нажатии на измеритель
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Measurer_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton is MouseButtonState.Pressed)
            {
                // Сбросить измеритель
                if (e.ClickCount == 2)
                {
                    _activeMeasurer = null;
                    ResetMeasurersEvent?.Invoke(this, new ResetMeasurersEventArgs(true));
                }
            }
        }

        #endregion

        // EVENTS
        /// <summary>
        /// При нажатии на chart
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ChartObjectClicked_ClickedChartWPF(object sender, ChartObjectClickedEventArgs e)
        {
            if (e.ChartObjectType is ChartObjectType.ChartArea)
            {
                ChartWPF chart = sender as ChartWPF;

                // Выделяем особенность или сбрасываем измеритель
                if (e.LeftButton is MouseButtonState.Pressed && e.ClickCount == 2)
                {
                    if (_activeMeasurer is not null) _activeMeasurer.Visibility = Visibility.Collapsed;

                    Point point = e.CursorPosition;
                    HittestSeriePointInfo figure = HittestSeriePointInfo.Empty;
                    List<SerieHittestResult> series = chart.HitTest(point)?
                                                           .Where(o => o.ObjectType is HittestObjectType.Figure)
                                                           .ToList();

                    if (series is null || series.Count == 0)
                    {
                        // сбрасываем измеритель
                        _activeMeasurer = null;
                        ResetMeasurersEvent?.Invoke(this, new ResetMeasurersEventArgs(true));
                        return;
                    }

                    if (series.Count > 1)
                    {
                        foreach (SerieHittestResult serie in series)
                        {
                            if (serie.Serie.Uid == SerieId.Section.GetString())
                            {
                                figure = (HittestSeriePointInfo)(serie.Points?[^1]);
                                break;
                            }
                        }

                        if (figure.IsEmpty)
                        {
                            figure = FindSeriePointInfo(series);
                        }
                    }
                    else
                    {
                        figure = FindSeriePointInfo(series);
                    }

                    if (figure.IsEmpty)
                    {
                        // сбрасываем измеритель
                        _activeMeasurer = null;
                        ResetMeasurersEvent?.Invoke(this, new ResetMeasurersEventArgs(true));
                        return;
                    }

                    double distance = figure.XValue;
                    string uid = figure.Figure?.Uid?.ToString();
                    ClickAreaChartEvent?.Invoke(this, new ClickAreaChartEventArgs(new Point(distance, double.NaN), uid));

                    return;
                }

                // Начало создания измерителя
                if (e.LeftButton is MouseButtonState.Pressed)
                {
                    Point pressedPoint = e.CursorPosition;
                    _measurerStartX = _distanceAxis.Axis.ScreenToValue(pressedPoint.X, chart.DrawAreaPixelSize);
                    _chartArea = e.ChartObject as Image;
                    chart.PreviewMouseMove -= Chart_PreviewMouseMove;
                    chart.PreviewMouseUp -= Chart_PreviewMouseUp;
                    chart.PreviewMouseMove += Chart_PreviewMouseMove;
                    chart.PreviewMouseUp += Chart_PreviewMouseUp;

                    return;
                }
            }
        }
        private void ContextMenuChartWPF_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (_axisRightClicked) e.Handled = true;

            _axisRightClicked = false;
        }
        private void ZoomChartWPF_ZoomedEvent(object sender, ZoomerEventArgs e)
        {
            ChartWPF chart = sender as ChartWPF;
            bool rangeStart = Chart.IsVerticalZoomEnabled
                              ? e.SelectedStart.X > e.SelectedEnd.X && e.SelectedStart.Y > e.SelectedEnd.Y
                              : e.SelectedStart.X > e.SelectedEnd.X;

            if (rangeStart)
            {
                _isZoomed = false;
                ZoomOutChartEvent?.Invoke(this, new ZoomChartEventArgs(SpanRange.Empty, SpanRange.Empty));
            }
            else
            {
                _isZoomed = true;
                OnZoomedEvent(chart, e);
            }
        }
        private void MouseAxis_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton is MouseButton.Right) _axisRightClicked = true;

            if (e.ClickCount == 1)
            {
                ChartAxis axis = sender as ChartAxis;
                Point pos = e.GetPosition(axis);
                double axisValue = axis.ScreenToValue(axis.IsXAxis ? pos.X : pos.Y);
                double axisSpan = axis.Span;
                double axisStartDelta = 0.0;

                if (e.LeftButton is MouseButtonState.Pressed)
                {
                    foreach (var m in axis.Measurers)
                    {
                        if (m.HitTest(e))
                        {
                            e.Handled = true;
                            return;
                        }
                    }

                    if (_isCtrl && _isShift)
                    {
                        if (axis.AxisType is (ChartAxisType.PrimaryX or ChartAxisType.SecondaryX))
                        {
                            axisStartDelta = axisValue - axis.Min;
                        }
                        else axisStartDelta = -axis.Min;
                    }
                    else
                    {
                        if (_isCtrl) axisSpan *= 2;
                        else
                        {
                            if (_isShift) axisSpan *= 0.5;
                            else
                            {
                                if (axisValue < axis.Min + 0.5 * axisSpan)
                                {
                                    axisStartDelta = -0.9 * axisSpan;
                                }
                                else
                                {
                                    axisStartDelta = 0.9 * axisSpan;
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (e.RightButton is MouseButtonState.Pressed)
                    {
                        if (_isCtrl && _isShift)
                        {
                            if (axis.AxisType is (ChartAxisType.PrimaryX or ChartAxisType.SecondaryX))
                            {
                                axisStartDelta = axisValue - axis.Min;
                            }
                            else axisStartDelta = -axis.Min;
                        }
                        else
                        {
                            if (_isCtrl) axisSpan *= 2;
                            else
                            {
                                if (_isShift) axisSpan *= 0.5;
                            }
                            axisStartDelta = axisValue - (axis.Min + 0.5 * axisSpan);
                        }
                    }
                }

                if (axis == _distanceAxis.Axis)
                {
                    if (axisSpan > 0.1) ChangeAxisMetricsAndRefresh(axis, axisStartDelta, axisSpan, !_isZoomed, true);
                }
                else ChangeAxisMetricsAndRefresh(axis, axisStartDelta, axisSpan, true, true, false);
            }
            else
            {
                e.Handled = true;
            }
        }
        private void MouseAxis_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta == 0) return;

            ChartAxis axis = sender as ChartAxis;
            double axisSpan = axis.Span;
            double  axisStartDelta = e.Delta > 0 ? -axisSpan * 0.1 : axisSpan * 0.1;

            if (axis == _distanceAxis.Axis) ChangeAxisMetricsAndRefresh(axis, axisStartDelta, axisSpan, true, true);
            else ChangeAxisMetricsAndRefresh(axis, axisStartDelta, axisSpan, true, true, false);

            e.Handled = true;
        }
    }
}
