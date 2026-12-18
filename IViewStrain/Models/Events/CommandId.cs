namespace IViewStrain.Models.Events
{
    public enum CommandId
    {
        Unknown = 0,

        // Общие
        Open,
        Close,
        Update,
        Visibility,
        Save,
        Additionally,
        Reload,

        // Позиционирование
        Distance,
        RelativeDistance,
        Time,
        BackFeature,
        NextFeature
    }
}
