namespace IViewStrain.Models.Charts.Measurers
{
    public enum MeasurerType
    {
        Unknown = 0,
        Feature,
        Cursor,
    }

    public static class MeasurerTypeExt
    {
        public static string GetString(this MeasurerType measurerType)
        {
            return measurerType switch
            {
                MeasurerType.Unknown => nameof(MeasurerType.Unknown),
                MeasurerType.Feature => nameof(MeasurerType.Feature),
                MeasurerType.Cursor => nameof(MeasurerType.Cursor),
                _ => throw new NotImplementedException(measurerType.ToString())
            };
        }
    }
}
