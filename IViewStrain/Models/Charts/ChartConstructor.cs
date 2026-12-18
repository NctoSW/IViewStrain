using System.Text;
using System.Windows.Controls;
using IViewStrain.Models.Charts.Axes;
using IViewStrain.Models.Charts.Measurers;
using IViewStrain.Repository.Interfaces.Charts;
using IViewStrain.View;
using Ncto.Luk.Charts.WPF;

namespace IViewStrain.Models.Charts
{
    public sealed class ChartConstructor
    {
        public IChartHandler ChartHandler { get; private set; }
        public IMeasurerHandler MeasurerHandler { get; private set; }
        /// <summary>
        /// Контрол с графиками <see cref="View.ChartViewControl"/>
        /// </summary>
        public ChartViewControl ChartViewControl { get; private set; }
        /// <summary>
        /// Контрол в разметке <see cref="View.ChartViewControl"/>
        /// </summary>
        public UserControl UserControl { get; private set; }
        /// <summary>
        /// Контрол с графиком <see cref="View.Charts.ChartControl"/>
        /// </summary>
        public UserControl ChartControl { get; private set; }
        public List<ChartMeasurer> Measurers { get; private set; }
        public List<AxisInfo> AxisInfos { get; private set; }
        public List<ChartLayer> ChartLayers { get; private set; }
        // Measurers
        public ChartMeasurer FeatureMeasurer { get; private set; }
        public ChartMeasurer CursorMeasurer { get; private set; }
        // Axes
        public AxisInfo DistanceAxis { get; private set; }
        public AxisInfo AccelerometerAxis { get; private set; }
        public AxisInfo AngleAxis { get; private set; }
        public AxisInfo CurvatureAxis { get; private set; }
        public AxisInfo GyroscopeAxis { get; private set; }
        public AxisInfo HeightAxis { get; private set; }
        public AxisInfo OdopulseAxis { get; private set; }
        public AxisInfo PercentAxis { get; private set; }
        public AxisInfo RadiusAxis { get; private set; }
        public AxisInfo SideAxis { get; private set; }
        public AxisInfo SpeedAxis { get; private set; }
        public AxisInfo TemperatureAxis { get; private set; }

        public ChartConstructor(ChartViewControl chartViewControl, UserControl userControl)
        {
            ChartViewControl = chartViewControl;
            UserControl = userControl;
        }

        private void InitializeChart()
        {
            if (ChartControl is null) return;

            if (ChartControl is IChartHandler ch) ChartHandler = ch;
            if (ChartControl is IMeasurerHandler mh) MeasurerHandler = mh;
            // Layers
            ChartLayers = ChartHandler?.GetLayers();
            // Axes
            AxisInfos = ChartHandler?.GetAxisInfos();
            GetAxes();
            SetToolTipAxis();
            Measurers = MeasurerHandler?.GetMeasurers();
            // Measurers
            GetMeasurers();
        }
        private void GetAxes()
        {
            if (AxisInfos is null) return;

            foreach (var axis in AxisInfos)
            {
                switch (axis.AxisType)
                {
                    case AxisType.Distance: DistanceAxis = axis; break;
                    case AxisType.Accelerometer: AccelerometerAxis = axis; break;
                    case AxisType.Angle: AngleAxis = axis; break;
                    case AxisType.Curvature: CurvatureAxis = axis; break;
                    case AxisType.Gyroscope: GyroscopeAxis = axis; break;
                    case AxisType.Height: HeightAxis = axis; break;
                    case AxisType.Odopulse: OdopulseAxis = axis; break;
                    case AxisType.Percent: PercentAxis = axis; break;
                    case AxisType.Radius: RadiusAxis = axis; break;
                    case AxisType.SideY: SideAxis = axis; break;
                    case AxisType.Speed: SpeedAxis = axis; break;
                    case AxisType.Temperature: TemperatureAxis = axis; break;
                    default: throw new NotImplementedException(axis.AxisType.GetString());
                }
            }
        }
        private void SetToolTipAxis()
        {
            var app = App.Current;

            if (AccelerometerAxis is not null) AccelerometerAxis.Axis.ToolTip = app.TryFindResource("VSstr_Accelerometer") as string;
            if (AngleAxis is not null) AngleAxis.Axis.ToolTip = app.TryFindResource("VSstr_AngularPosition") as string;
            if (CurvatureAxis is not null) CurvatureAxis.Axis.ToolTip = app.TryFindResource("VSstr_Curvature") as string;
            if (GyroscopeAxis is not null) GyroscopeAxis.Axis.ToolTip = app.TryFindResource("VSstr_Gyroscope") as string;
            if (HeightAxis is not null) HeightAxis.Axis.ToolTip = app.TryFindResource("VSstr_Height") as string;
            if (OdopulseAxis is not null) OdopulseAxis.Axis.ToolTip = app.TryFindResource("VSstr_Odoimpulses") as string;
            if (PercentAxis is not null) PercentAxis.Axis.ToolTip = app.TryFindResource("VSstr_Percent") as string;
            if (RadiusAxis is not null) RadiusAxis.Axis.ToolTip = app.TryFindResource("VSstr_Radius") as string;
            if (SpeedAxis is not null) SpeedAxis.Axis.ToolTip = app.TryFindResource("VSstr_Speed") as string;
            if (TemperatureAxis is not null) TemperatureAxis.Axis.ToolTip = app.TryFindResource("VSstr_Temperature") as string;
        }
        private void GetMeasurers()
        {
            if (Measurers is null) return;

            FeatureMeasurer = Measurers.FirstOrDefault(f => string.Equals(f.Uid, MeasurerType.Feature.GetString()));
            CursorMeasurer = Measurers.FirstOrDefault(f => string.Equals(f.Uid, MeasurerType.Cursor.GetString()));
        }

        /// <summary>
        /// Добавить контрол с графиком (<see cref="View.Charts.ChartControl"/>)
        /// </summary>
        /// <param name="chartControl"></param>
        public void AddChartControl(UserControl chartControl)
        {
            if (chartControl is null) return;
            if (chartControl is not IChartHandler) return;

            ChartControl = chartControl;
            InitializeChart();
        }
    }
}
