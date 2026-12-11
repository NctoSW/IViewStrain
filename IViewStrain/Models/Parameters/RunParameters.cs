using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ncto.Luk.iViewData.DataProviders;

namespace IViewStrain.Models.Parameters
{
    public abstract class RunParameters : INotifyPropertyChanged, IRunParameters, ICloneable
    {
        public DateTime StartTime => throw new NotImplementedException();

        public double PipeOD => throw new NotImplementedException();

        public double PipeWT => throw new NotImplementedException();

        public double MarkerOffset => throw new NotImplementedException();

        public int T1CountPerBlock => throw new NotImplementedException();

        public int T2CountPerBlock => throw new NotImplementedException();

        public double DistanceBetweenSensorsInBlock => throw new NotImplementedException();

        public double DistanceFromSensorToWall => throw new NotImplementedException();

        public double WTCalcParam1 => throw new NotImplementedException();

        public double WTCalcParam2 => throw new NotImplementedException();

        public double SpeedInSteelCD => throw new NotImplementedException();

        public double SpeedInSteelWM => throw new NotImplementedException();

        public double SpeedInOil => throw new NotImplementedException();

        public int EchoCountCD => throw new NotImplementedException();

        public int EchoCountWM => throw new NotImplementedException();

        public double CDSensorSO => throw new NotImplementedException();

        public double CDSensorInclinationAngle => throw new NotImplementedException();

        public double CDSensorDiameter => throw new NotImplementedException();

        public double MinAmplitude => throw new NotImplementedException();

        public double MaxAmplitude => throw new NotImplementedException();

        public double BlankingTimeCD => throw new NotImplementedException();

        public double BlankingTimeWM => throw new NotImplementedException();

        public double DelayResolutionCD => throw new NotImplementedException();

        public double DelayResolutionWM => throw new NotImplementedException();

        public bool BendByBoard => throw new NotImplementedException();

        public bool HasIdatChannels => throw new NotImplementedException();
        public bool HasNdatChannels => throw new NotImplementedException();

        public abstract object Clone();

        #region Реализация интерфейса INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string prop)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }

        #endregion
    }
}
