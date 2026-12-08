using IViewStrain.Models.InfoDisplay;

namespace IViewStrain.Repository.Interfaces
{
    public interface IInfoProvider
    {
        /// <summary>
        /// Информация в информационной панели
        /// </summary>
        public PanelInfo PanelInfo { get; }
        /// <summary>
        /// Информация в статусной строке
        /// </summary>
        public StatusLineInfo StatusLineInfo { get; }
    }
}
