using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IViewStrain.Models.Parameters;
using IViewStrain.Repository.Interfaces;
using IViewStrain.Repository.VisualConfig;
using Ncto.Luk.iViewData.DataChannels;
using Ncto.Luk.iViewData.Measurers;

namespace IViewStrain.Repository.Managers
{
    public abstract class ChartManager
    {
        protected readonly Measurer _measurer;
        protected readonly RunParameters _runParameters;
        protected readonly IDataManager _dataManager;
        protected readonly Dictionary<ChannelId, DataChannel[]> _channelsIdat;
        protected readonly Dictionary<ChannelId, DataChannel[]> _channelsNdat;
        protected readonly SeriesFactory _seriesFactory;

        protected ChartManager()
        {
            
        }
    }
}
