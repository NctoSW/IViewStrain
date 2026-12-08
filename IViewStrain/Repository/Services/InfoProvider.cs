using IViewStrain.Models.InfoDisplay;
using IViewStrain.Repository.Interfaces;

namespace IViewStrain.Repository.Services
{
    public class InfoProvider : IInfoProvider
    {
        private readonly PanelInfo _panelInfo;
        private readonly StatusLineInfo _statusLineInfo;

        public PanelInfo PanelInfo => _panelInfo;
        public StatusLineInfo StatusLineInfo => _statusLineInfo;
    }
}
