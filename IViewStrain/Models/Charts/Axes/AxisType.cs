namespace IViewStrain.Models.Charts.Axes
{
    public enum AxisType
    {
        Distance = 1,
        Accelerometer,
        Angle,
        Curvature,
        Gyroscope,
        Height,
        Odopulse,
        Percent,
        Radius,
        SideY,
        Speed,
        Temperature
    }

    public static class AxisTypeExt
    {
        public static string GetString(this AxisType axisType) => axisType switch
        {
            AxisType.Distance => nameof(AxisType.Distance),
            AxisType.Accelerometer => nameof(AxisType.Accelerometer),
            AxisType.Angle => nameof(AxisType.Angle),
            AxisType.Curvature => nameof(AxisType.Curvature),
            AxisType.Gyroscope => nameof(AxisType.Gyroscope),
            AxisType.Height => nameof(AxisType.Height),
            AxisType.Odopulse => nameof(AxisType.Odopulse),
            AxisType.Percent => nameof(AxisType.Percent),
            AxisType.Radius => nameof(AxisType.Radius),
            AxisType.SideY => nameof(AxisType.SideY),
            AxisType.Speed => nameof(AxisType.Speed),
            AxisType.Temperature => nameof(AxisType.Temperature),
            _ => throw new NotImplementedException(axisType.ToString())
        };
    }
}
