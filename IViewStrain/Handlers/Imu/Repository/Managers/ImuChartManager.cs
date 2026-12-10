using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IViewStrain.Handlers.Imu.Models.Parameters;
using IViewStrain.Repository.Managers;

namespace IViewStrain.Handlers.Imu.Repository.Managers
{
    public sealed class ImuChartManager : ChartManager
    {
        private readonly ImuRunParameters _imuRunParameters;

        public ImuChartManager()
        {
            
        }
    }
}
