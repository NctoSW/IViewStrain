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
        protected Measurer _measurer;
        protected RunParameters _runParameters;
        protected IDataManager _dataManager;
        protected Dictionary<ChannelId, DataChannel[]> _channelsIdat;
        protected Dictionary<ChannelId, DataChannel[]> _channelsNdat;
        protected SeriesFactory _seriesFactory;

        public ChartManager()
        {
            
        }
    }
}
