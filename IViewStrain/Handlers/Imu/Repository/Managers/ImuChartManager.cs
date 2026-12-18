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

        public ImuChartManager(ChartMediator chartMediator, InspectionInfo inspectionInfo, string projectFile)
        {
            // DataManager
            _dataManager = new DataManager(this, inspectionInfo);
            ImuDataCenter dataCenter = _dataManager.DataCenter as ImuDataCenter;
            // RunParameters
            _imuRunParameters = new(dataCenter, inspectionInfo, projectFile)
            {
                InspectionTypeId = Ncto.Luk.iViewDBIDs.InspectionTypeId.IMU
            };
            _runParameters = _imuRunParameters;
            // Channels
            if (_imuRunParameters.HasIdatChannels) _channelsIdat = dataCenter.CreateIdatChannels();
            if (_imuRunParameters.HasNdatChannels) _channelsNdat = dataCenter.CreateNdatChannels();
            // Series
            _seriesFactory = new ImuSeriesFactory();
            // Measurer
            _measurer = new ImuMeasurer(dataCenter, _runParameters);
        }
    }
}
