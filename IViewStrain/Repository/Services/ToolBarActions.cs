using IViewStrain.Models.InfoDisplay;
using IViewStrain.Repository.Interfaces;

namespace IViewStrain.Repository.Services
{
    public class ToolBarActions : IToolBarActions
    {
        private readonly ToolBarInfo _toolBarInfo;

        public ToolBarInfo ToolBarInfo => _toolBarInfo;
    }
}
