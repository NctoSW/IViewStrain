using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IViewStrain.Handlers.Imu.Models.Parameters;
using IViewStrain.Handlers.Imu.Repository.Series;
using IViewStrain.Repository.Managers;
using Ncto.Luk.iViewData.DataChannels;
using Ncto.Luk.iViewData.DataProviders.Imu;
using Ncto.Luk.iViewData.Measurers.Imu;
using Ncto.Luk.iViewDB;

namespace IViewStrain.Handlers.Imu.Repository.Managers
{
    public sealed class ImuChartManager : ChartManager
    {
        private readonly ImuRunParameters _imuRunParameters;

        public ImuChartManager(ChartMediator chartMediator, InspectionInfo inspectionInfo, string fileProject)
        {
            // DataManager
            _dataManager = new DataManager(this, inspectionInfo);
            // RunParameters
            _imuRunParameters = new();
            _runParameters = _imuRunParameters;
            // Channels
            if (_imuRunParameters.HasIdatChannels) _channelsIdat = _dataManager.DataCenter.CreateIdatChannels();
            if (_imuRunParameters.HasNdatChannels) _channelsNdat = _dataManager.DataCenter.CreateNdatChannels();
            // Series
            _seriesFactory = new ImuSeriesFactory();
            // Measurer
            _measurer = new ImuMeasurer(_dataManager.DataCenter as ImuDataCenter, _runParameters);
        }
    }
}
