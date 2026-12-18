using System.ComponentModel;
using System.IO;
using System.Text.Json.Serialization;
using System.Windows;
using IViewStrain.Repository.Managers;
using Ncto.Luk.Drawing;
using Ncto.Luk.iViewData.DataProviders;
using Ncto.Luk.iViewDB;
using Ncto.Luk.iViewDBIDs;
using Ncto.Luk.PigData.Generic;
using Ncto.Luk.PigData.Imu.Idat;
using Ncto.Luk.PigData.Imu.Ndat;
using Ncto.Luk.PigData.Imu.Ndat.Fields;
using Ncto.Luk.Tools.IO;

namespace IViewStrain.Models.Parameters
{
    public abstract class RunParameters : INotifyPropertyChanged, IRunParameters, ICloneable
    {
        // Пути
        private string _projectFile;
        private string _dbName;
        private string _tableName;
        private string _inspectionCaption;
        private string _imuDataPath;
        private string _profileDataPath;
        private string _ivdProjecFile;
        // Idat
        private double _imuToSensorsOffsetIdat;
        private double _imuToAntennaOffsetIdat;
        private double _nominalPipelineDiameterIdat;
        private ImuDirection _imuDirectionIdat;
        private OdometerType _odometerTypeIdat;
        private DateTime _startTimeIdat;
        private double _minDistanceIdat;
        private double _maxDistanceIdat;
        private double _lengthIdat;
        // ndat
        private double _imuToSensorsOffsetNdat;
        private double _imuToAntennaOffsetNdat;
        private double _nominalPipelineDiameterNdat;
        private ImuDirection _imuDirectionNdat;
        private OdometerType _odometerTypeNdat;
        private DateTime _startTimeNdat;
        private double _minDistanceNdat;
        private double _maxDistanceNdat;
        private double _lengthNdat;
        // Параметры прогона
        private double _pipeOD;
        private double _pipeWT = 10;
        private DateTime _startTime;
        private double _distanceOffset;
        private double _clockOffset;
        // Параметры снаряда
        private InspectionTypeId _inspectionTypeId;
        private double _markerOffset;
        private int _t1CountPerBlock;
        private int _t2CountPerBlock;
        private double _distanceBetweenSensorsInBlock;
        private double _distanceFromSensorToWall;
        private double _wtCalcParam1;
        private double _wtCalcParam2;
        private double _speedInSteelCD;
        private double _speedInSteelWM;
        private double _speedInOil;
        private int _echoCountCD;
        private int _echoCountWM;
        private double _cdSensorSO;
        private double _cdSensorInclinationAngle;
        private double _cdSensorDiameter;
        private double _minAmplitude;
        private double _maxAmplitude;
        private double _blankingTimeCD;
        private double _blankingTimeWM;
        private double _delayResolutionCD;
        private double _delayResolutionWM;
        // Отображение
        private ViewUserInfo _tableColumnView;
        private SpanRange _distanceRange;
        private bool _isSectionVisible;
        private bool isFeatureVisible;
        // Измерения
        private bool _bendByBoard;
        private bool _hasNdatChannels;
        private bool _hasIdatChannels;

        // Пути
        /// <summary>
        /// Имя файла проекта
        /// </summary>
        [JsonIgnore]
        public string ProjectFile
        {
            get => _projectFile;
            set
            {
                _projectFile = value;
                OnPropertyChanged(nameof(ProjectFile));
            }
        }
        /// <summary>
        /// Полное имя БД
        /// </summary>
        public string DBName
        {
            get => _dbName;
            set
            {
                _dbName = value;
                OnPropertyChanged(nameof(DBName));
            }
        }
        /// <summary>
        /// Имя таблицы
        /// </summary>
        public string TableName
        {
            get => _tableName;
            set
            {
                _tableName = value;
                OnPropertyChanged(nameof(TableName));
            }
        }
        /// <summary>
        /// Имя инспекции
        /// </summary>
        public string InspectionCaption
        {
            get => _inspectionCaption;
            set
            {
                _inspectionCaption = value;
                OnPropertyChanged(nameof(InspectionCaption));
            }
        }
        /// <summary>
        /// Файл IMU
        /// </summary>
        public string ImuDataPath
        {
            get => _imuDataPath;
            set
            {
                _imuDataPath = value;
                OnPropertyChanged(nameof(ImuDataPath));
            }
        }
        /// <summary>
        /// Файл Profile
        /// </summary>
        public string ProfileDataPath
        {
            get => _profileDataPath;
            set
            {
                _profileDataPath = value;
                OnPropertyChanged(nameof(ProfileDataPath));
            }
        }
        /// <summary>
        /// Файл проект IViewData
        /// </summary>
        public string IvdProjecFile
        {
            get => _ivdProjecFile;
            set
            {
                _ivdProjecFile = value;
                OnPropertyChanged(nameof(IvdProjecFile));
            }
        }
        
        // IMU
        /// <summary>
        /// Смещение IMU относительно датчиков
        /// </summary>
        [JsonIgnore]
        public double ImuToSensorsOffsetIdat
        {
            get => _imuToSensorsOffsetIdat;
            set
            {
                _imuToSensorsOffsetIdat = value;
                OnPropertyChanged(nameof(ImuToSensorsOffsetIdat));
            }
        }
        /// <summary>
        /// Смещение IMU к антенне
        /// </summary>
        [JsonIgnore]
        public double ImuToAntennaOffsetIdat
        {
            get => _imuToAntennaOffsetIdat;
            set
            {
                _imuToAntennaOffsetIdat = value;
                OnPropertyChanged(nameof(ImuToAntennaOffsetIdat));
            }
        }
        /// <summary>
        /// Номинальный диаметр трубопровода
        /// </summary>
        [JsonIgnore]
        public double NominalPipelineDiameterIdat
        {
            get => _nominalPipelineDiameterIdat;
            set
            {
                _nominalPipelineDiameterIdat = value;
                OnPropertyChanged(nameof(NominalPipelineDiameterIdat));
            }
        }
        /// <summary>
        /// Направление IMU
        /// </summary>
        [JsonIgnore]
        public ImuDirection ImuDirectionIdat
        {
            get => _imuDirectionIdat;
            set
            {
                _imuDirectionIdat = value;
                OnPropertyChanged(nameof(ImuDirectionIdat));
            }
        }
        /// <summary>
        /// Тип одометра IMU
        /// </summary>
        [JsonIgnore]
        public OdometerType OdometerTypeIdat
        {
            get => _odometerTypeIdat;
            set
            {
                _odometerTypeIdat = value;
                OnPropertyChanged(nameof(OdometerTypeIdat));
            }
        }
        /// <summary>
        /// Дата и время начала регистрации
        /// </summary>
        [JsonIgnore]
        public DateTime StartTimeIdat
        {
            get => _startTimeIdat;
            set
            {
                _startTimeIdat = value;
                OnPropertyChanged(nameof(StartTimeIdat));
            }
        }
        /// <summary>
        /// Дистанция начала прогона IMU, м
        /// </summary>
        [JsonIgnore]
        public double MinDistanceIdat
        {
            get => _minDistanceIdat;
            set
            {
                _minDistanceIdat = value;
                OnPropertyChanged(nameof(MinDistanceIdat));
            }
        }
        /// <summary>
        /// Дистанция конца прогона IMU, м
        /// </summary>
        [JsonIgnore]
        public double MaxDistanceIdat
        {
            get => _maxDistanceIdat;
            set
            {
                _maxDistanceIdat = value;
                OnPropertyChanged(nameof(MaxDistanceIdat));
            }
        }
        /// <summary>
        /// Длина прогона IMU, м
        /// </summary>
        [JsonIgnore]
        public double LengthIdat
        {
            get => _lengthIdat;
            set
            {
                _lengthIdat = value;
                OnPropertyChanged(nameof(LengthIdat));
            }
        }

        // Profile
        /// <summary>
        /// Смещение IMU относительно датчиков
        /// </summary>
        [JsonIgnore]
        public double ImuToSensorsOffsetNdat
        {
            get => _imuToSensorsOffsetNdat;
            set
            {
                _imuToSensorsOffsetNdat = value;
                OnPropertyChanged(nameof(ImuToSensorsOffsetNdat));
            }
        }
        /// <summary>
        /// Смещение IMU к антенне
        /// </summary>
        [JsonIgnore]
        public double ImuToAntennaOffsetNdat
        {
            get => _imuToAntennaOffsetNdat;
            set
            {
                _imuToAntennaOffsetNdat = value;
                OnPropertyChanged(nameof(ImuToAntennaOffsetNdat));
            }
        }
        /// <summary>
        /// Номинальный диаметр трубопровода
        /// </summary>
        [JsonIgnore]
        public double NominalPipelineDiameterNdat
        {
            get => _nominalPipelineDiameterNdat;
            set
            {
                _nominalPipelineDiameterNdat = value;
                OnPropertyChanged(nameof(NominalPipelineDiameterNdat));
            }
        }
        /// <summary>
        /// Направление IMU
        /// </summary>
        [JsonIgnore]
        public ImuDirection ImuDirectionNdat
        {
            get => _imuDirectionNdat;
            set
            {
                _imuDirectionNdat = value;
                OnPropertyChanged(nameof(ImuDirectionNdat));
            }
        }
        /// <summary>
        /// Тип одометра IMU
        /// </summary>
        [JsonIgnore]
        public OdometerType OdometerTypeNdat
        {
            get => _odometerTypeNdat;
            set
            {
                _odometerTypeNdat = value;
                OnPropertyChanged(nameof(OdometerTypeNdat));
            }
        }
        /// <summary>
        /// Дата и время начала регистрации
        /// </summary>
        [JsonIgnore]
        public DateTime StartTimeNdat
        {
            get => _startTimeNdat;
            set
            {
                _startTimeNdat = value;
                OnPropertyChanged(nameof(StartTimeNdat));
            }
        }
        /// <summary>
        /// Дистанция начала прогона IMU, м
        /// </summary>
        [JsonIgnore]
        public double MinDistanceNdat
        {
            get => _minDistanceNdat;
            set
            {
                _minDistanceNdat = value;
                OnPropertyChanged(nameof(MinDistanceNdat));
            }
        }
        /// <summary>
        /// Дистанция конца прогона IMU, м
        /// </summary>
        [JsonIgnore]
        public double MaxDistanceNdat
        {
            get => _maxDistanceNdat;
            set
            {
                _maxDistanceNdat = value;
                OnPropertyChanged(nameof(MaxDistanceNdat));
            }
        }
        /// <summary>
        /// Длина прогона IMU, м
        /// </summary>
        [JsonIgnore]
        public double LengthNdat
        {
            get => _lengthNdat;
            set
            {
                _lengthNdat = value;
                OnPropertyChanged(nameof(LengthNdat));
            }
        }

        // Параметры прогона
        [JsonIgnore]
        public DateTime StartTime => _startTime;
        [JsonIgnore]
        public double PipeOD => _pipeOD;
        [JsonIgnore]
        public double PipeWT => _pipeWT;
        /// <summary>
        /// Смещение по дистанции, м
        /// </summary>
        [JsonIgnore]
        public double DistanceOffset
        {
            get => _distanceOffset;
            set
            {
                _distanceOffset = value;
                OnPropertyChanged(nameof(DistanceOffset));
            }
        }
        /// <summary>
        /// Смещение по углу, °
        /// </summary>
        [JsonIgnore]
        public double ClockOffset
        {
            get => _clockOffset;
            set
            {
                _clockOffset = value;
                OnPropertyChanged(nameof(ClockOffset));
            }
        }

        // Параметры снаряда
        [JsonIgnore]
        public InspectionTypeId InspectionTypeId
        {
            get => _inspectionTypeId;
            set
            {
                _inspectionTypeId = value;
                OnPropertyChanged(nameof(InspectionTypeId));
            }
        }
        [JsonIgnore]
        public double MarkerOffset => _markerOffset;
        [JsonIgnore]
        public int T1CountPerBlock => _t1CountPerBlock;
        [JsonIgnore]
        public int T2CountPerBlock => _t2CountPerBlock;
        [JsonIgnore]
        public double DistanceBetweenSensorsInBlock => _distanceBetweenSensorsInBlock;
        [JsonIgnore]
        public double DistanceFromSensorToWall => _distanceFromSensorToWall;
        [JsonIgnore]
        public double WTCalcParam1 => _wtCalcParam1;
        [JsonIgnore]
        public double WTCalcParam2 => _wtCalcParam2;
        [JsonIgnore]
        public double SpeedInSteelCD => _speedInSteelCD;
        [JsonIgnore]
        public double SpeedInSteelWM => _speedInSteelWM;
        [JsonIgnore]
        public double SpeedInOil => _speedInOil;
        [JsonIgnore]
        public int EchoCountCD => _echoCountCD;
        [JsonIgnore]
        public int EchoCountWM => _echoCountWM;
        [JsonIgnore]
        public double CDSensorSO => _cdSensorSO;
        [JsonIgnore]
        public double CDSensorInclinationAngle => _cdSensorInclinationAngle;
        [JsonIgnore]
        public double CDSensorDiameter => _cdSensorDiameter;
        [JsonIgnore]
        public double MinAmplitude => _minAmplitude;
        [JsonIgnore]
        public double MaxAmplitude => _maxAmplitude;
        [JsonIgnore]
        public double BlankingTimeCD => _blankingTimeCD;
        [JsonIgnore]
        public double BlankingTimeWM => _blankingTimeWM;
        [JsonIgnore]
        public double DelayResolutionCD => _delayResolutionCD;
        [JsonIgnore]
        public double DelayResolutionWM => _delayResolutionWM;

        // Отображение
        /// <summary>
        /// Вид колонок таблицы
        /// </summary>
        public ViewUserInfo TableColumnView
        {
            get => _tableColumnView;
            set
            {
                _tableColumnView = value;
                OnPropertyChanged(nameof(TableColumnView));
            }
        }
        /// <summary>
        /// Ось дистанции
        /// </summary>
        public SpanRange DistanceRange
        {
            get => _distanceRange;
            set
            {
                _distanceRange = value;
                OnPropertyChanged(nameof(DistanceRange));
            }
        }
        /// <summary>
        /// Отображать рамки секций
        /// </summary>
        public bool IsSectionVisible
        {
            get => _isSectionVisible;
            set
            {
                _isSectionVisible = value;
                OnPropertyChanged(nameof(IsSectionVisible));
            }
        }
        /// <summary>
        /// Отображать рамки особенностей
        /// </summary>
        public bool IsFeatureVisible
        {
            get => isFeatureVisible;
            set
            {
                isFeatureVisible = value;
                OnPropertyChanged(nameof(IsFeatureVisible));
            }
        }

        // Измерения
        /// <summary>
        /// Рассчитать отводы по бортовым данным
        /// </summary>
        public bool BendByBoard
        {
            get => _bendByBoard;
            set
            {
                _bendByBoard = value;
                OnPropertyChanged(nameof(BendByBoard));
            }
        }
        /// <summary>
        /// Имеются каналы Idat
        /// </summary>
        [JsonIgnore]
        public bool HasIdatChannels
        {
            get => _hasIdatChannels;
            set
            {
                _hasIdatChannels = value;
                OnPropertyChanged(nameof(HasIdatChannels));
            }
        }
        /// <summary>
        /// Имеются каналы Ndat
        /// </summary>
        [JsonIgnore]
        public bool HasNdatChannels
        {
            get => _hasNdatChannels;
            set
            {
                _hasNdatChannels = value;
                OnPropertyChanged(nameof(HasNdatChannels));
            }
        }


        protected RunParameters() { }
        protected RunParameters(DataCenter dataCenter, InspectionInfo inspectionInfo)
        {
            // DataCenter
            if (dataCenter is not null)
            {
                // IMU
                if (dataCenter.IdatProvider is CustomIdatProvider idatPr)
                {
                    if (idatPr.IdatManager.DistanceRange is Range<double> range)
                    {
                        _minDistanceIdat = range.LowerBound;
                        _maxDistanceIdat = range.UpperBound;
                        _lengthIdat = _maxDistanceIdat - _minDistanceIdat;
                    }

                    if (idatPr.IdatManager.File.Header is IdatFileHeader header)
                    {
                        _imuToSensorsOffsetIdat = header.ImuToSensorsOffset;
                        _imuToAntennaOffsetIdat = header.ImuToAntennaOffset;
                        _nominalPipelineDiameterIdat = header.NominalPipelineDiameter;
                        _imuDirectionIdat = header.ImuDirection;
                        _odometerTypeIdat = header.OdometerType;
                        _startTimeIdat = header.StartTimeOA;
                    }
                }
                // Profile
                if (dataCenter.NdatProvider is CustomNdatProvider ndatPr)
                {
                    if (ndatPr.NdatManager.DistanceRange is Range<double> range)
                    {
                        _minDistanceNdat = range.LowerBound;
                        _maxDistanceNdat = range.UpperBound;
                        _lengthNdat = _maxDistanceNdat - _minDistanceNdat;
                    }

                    if (ndatPr.NdatManager.File.Header is NdatFileHeader header)
                    {
                        _imuToSensorsOffsetNdat = header.ImuToSensorsOffset;
                        _imuToAntennaOffsetNdat = header.ImuToAntennaOffset;
                        _nominalPipelineDiameterNdat = header.NominalPipelineDiameter;
                        _imuDirectionNdat = header.ImuDirection;
                        _odometerTypeNdat = header.OdometerType;
                        _startTimeNdat = header.StartTimeOA;
                    }
                }
            }
            // InspectionInfo
            if (inspectionInfo is not null)
            {
                if (inspectionInfo.ProjectInfo is not null)
                {
                    _dbName = inspectionInfo.FileName;
                    _tableName = inspectionInfo.TableName;
                    _inspectionCaption = inspectionInfo.Caption;
                }
                _imuDataPath = inspectionInfo.ImuDataFile;
                _profileDataPath = inspectionInfo.ProfileDataFile;
                _distanceOffset = inspectionInfo.DistOffsetMeters;
                _clockOffset = inspectionInfo.ClockOffsetDegree;
            }

            _hasIdatChannels = !string.IsNullOrEmpty(_imuDataPath) && PathTools.FileExist(_imuDataPath);
            _hasNdatChannels = !string.IsNullOrEmpty(_profileDataPath) && PathTools.FileExist(_profileDataPath);
        }

        private bool PrepareProjectFileNames()
        {
            // Через БД
            if (!string.IsNullOrEmpty(_dbName))
            {
                _dbName = PathTools.GetRelativePath(_dbName, PathTools.GetDirectory(_projectFile));
            }
            // Через Profile
            else if (!string.IsNullOrEmpty(_profileDataPath))
            {
                _profileDataPath = PathTools.GetRelativePath(_profileDataPath, PathTools.GetDirectory(_projectFile));
            }
            // Через Imu
            else if (!string.IsNullOrEmpty(_imuDataPath))
            {
                _imuDataPath = PathTools.GetRelativePath(_imuDataPath, PathTools.GetDirectory(_projectFile));
            }
            else return false;

            return true;
        }
        /// <summary>
        /// Загрузить параметры с файла-проекта
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public abstract T LoadParameters<T>();
        /// <summary>
        /// Сериализация данных в JSON
        /// </summary>
        /// <returns></returns>
        public abstract string DataSerialize();
        public abstract object Clone();
        /// <summary>
        /// Сохранить параметры в файл-проект
        /// </summary>
        public void SaveParameters()
        {
            try
            {
                _projectFile = GetFullNameProjectFile();
                if (!PrepareProjectFileNames()) return;

                string json = DataSerialize();
                if (!string.IsNullOrEmpty(json))
                {
                    File.Delete(_projectFile);
                    using StreamWriter writer = new(_projectFile, false);
                    writer.WriteLine(json);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                App.Current.TryFindResource("VSstr_ErrorSavingProjectFile") as string,
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// Возвращает полное имя файл-проекта
        /// </summary>
        /// <returns></returns>
        public string GetFullNameProjectFile()
        {
            if (!string.IsNullOrEmpty(_projectFile)) return _projectFile;

            string projectName = string.Empty;
            // Через БД
            if (!string.IsNullOrEmpty(_dbName))
            {
                string path = PathTools.ChangeExtension(_dbName, "");
                path = path[..^1];
                projectName = $"{path}-{_inspectionCaption}{GlobalManager.PROJECTEXTENSION}";
            }
            // Через Profile
            else if (!string.IsNullOrEmpty(_profileDataPath))
            {
                string dataName = PathTools.GetFileName(_profileDataPath);
                string path = PathTools.GetDirectory(_profileDataPath);
                projectName = Path.Combine(path, $"NoDB-{dataName}{GlobalManager.PROJECTEXTENSION}");
            }
            // Через Imu
            else if (!string.IsNullOrEmpty(_imuDataPath))
            {
                string dataName = PathTools.GetFileName(_imuDataPath);
                string path = PathTools.GetDirectory(_imuDataPath);
                projectName = Path.Combine(path, $"NoDB-{dataName}{GlobalManager.PROJECTEXTENSION}");
            }

            return projectName;
        }

        #region Реализация интерфейса INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string prop)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }

        #endregion
    }
}
