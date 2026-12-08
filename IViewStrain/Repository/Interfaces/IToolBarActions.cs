using IViewStrain.Models.InfoDisplay;

namespace IViewStrain.Repository.Interfaces
{
    public interface IToolBarActions
    {
        /// <summary>
        /// Информация о панели инструментов
        /// </summary>
        public ToolBarInfo ToolBarInfo { get; }
    }
}
