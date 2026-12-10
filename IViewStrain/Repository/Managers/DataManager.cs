using System.IO;
using System.Windows;
using IViewStrain.Repository.Interfaces;
using Ncto.Luk.iViewData.DataProviders;
using Ncto.Luk.iViewData.DataProviders.Imu;
using Ncto.Luk.iViewDB;
using Ncto.Luk.iViewDB.Controls;
using Ncto.Luk.PigData.Imu;

namespace IViewStrain.Repository.Managers
{
    public sealed class DataManager : IDataManager
    {
        private bool _disposed;
        private readonly ChartManager _chartManager;
        private readonly ViewSQLiteDataBase _dataBase;
        private readonly ViewSQLiteTable _table;
        private readonly ViewDBTableControl _tableControl;
        private readonly ITableProvider _tableProvider;
        private readonly bool _hasDataBase;
        private readonly IdatManager _idatManager;
        private readonly NdatManager _ndatManager;
        private readonly DataCenter _dataCenter;

        public ViewSQLiteDataBase DataBase => _dataBase;
        public ViewSQLiteTable Table => _table;
        public ViewDBTableControl TableControl => _tableControl;
        public ITableProvider TableProvider => _tableProvider;
        public bool HasDataBase => _hasDataBase;
        public DataCenter DataCenter => _dataCenter;
        
        public DataManager(ChartManager chartManager, InspectionInfo inspectionInfo)
        {
            _chartManager = chartManager;
            _idatManager = new();
            _ndatManager = new();

            //var globalManager =
            var currentApp = Application.Current;

            // файлы Imu
            if (inspectionInfo.ImuDataFile is not null)
            {
                try
                {
                    _idatManager.Open(inspectionInfo.ImuDataFile);
                }
                catch (FileNotFoundException ex)
                {
                    //Luk_MessageBox.Show(globalManager.CurrentWindow,
                    //                    currentApp.TryFindResource("VSstr_FileUploadError") as string,
                    //                    $"{currentApp.TryFindResource("VSstr_CouldNotFindFile")} {ex.FileName}",
                    //                    MessageBoxButton.OK,
                    //                    MessageBoxImage.Error,
                    //                    globalManager.IViewDBEnvironment.LangID);
                }
                catch (Exception ex)
                {
                    //Luk_MessageBox.Show(globalManager.CurrentWindow,
                    //                    currentApp.TryFindResource("VSstr_Error") as string,
                    //                    ex.Message,
                    //                    MessageBoxButton.OK,
                    //                    MessageBoxImage.Error,
                    //                    globalManager.IViewDBEnvironment.LangID));
                }
            }
            // файлы Profile
            if (inspectionInfo.ProfileDataFile is not null)
            {
                try
                {
                    _ndatManager.Open(inspectionInfo.ProfileDataFile);
                }
                catch (FileNotFoundException ex)
                {
                    //Luk_MessageBox.Show(globalManager.CurrentWindow,
                    //                    currentApp.TryFindResource("VSstr_FileUploadError") as string,
                    //                    $"{currentApp.TryFindResource("VSstr_CouldNotFindFile")} {ex.FileName}",
                    //                    MessageBoxButton.OK,
                    //                    MessageBoxImage.Error,
                    //                    globalManager.IViewDBEnvironment.LangID);
                }
                catch (Exception ex)
                {
                    //Luk_MessageBox.Show(globalManager.CurrentWindow,
                    //                    currentApp.TryFindResource("VSstr_Error") as string,
                    //                    ex.Message,
                    //                    MessageBoxButton.OK,
                    //                    MessageBoxImage.Error,
                    //                    globalManager.IViewDBEnvironment.LangID));
                }
            }
            // DataCenter
            _dataCenter = CreateDataCenter();
            // база данных
            if (inspectionInfo.ProjectInfo is not null)
            {
                try
                {
                    // Init DB
                    _dataBase = new(inspectionInfo.FileName);
                    _dataBase.InitAllViewTables(inspectionInfo.ProjectInfo, null);
                    _dataBase.FillViewTable(inspectionInfo.TableName, inspectionInfo.Table.Columns);
                    _dataBase.DatabaseChanged += DataBase_Changed;
                    _hasDataBase = true;

                    // Init Table
                    _table = _dataBase.Tables.SingleOrDefault(t => string.Equals(t.Name, inspectionInfo.TableName));
                    if (_table is not null)
                    {
                        //var dbEnv = chartManager.GlobalManager.IViewDBEnvironment;
                        //########### НЕ ТРОГАТЬ!
                        // Для корректного отображение в контроле
                        //_table.AdjustToEnvironment(dbEnv);
                        _table.DataTableChangeFinished += Table_ChangeFinished;

                        // Init TableControl
                        //_tableControl = new(dbEnv, _table)
                        //{
                        //    IgnoreOtherTables = true
                        //};

                        // Init ITableProvider
                        //_tableProvider = new TableProvider(dbEnv, _table);
                    }
                }
                catch (Exception ex)
                {
                    //Luk_MessageBox.Show(globalManager.CurrentWindow,
                    //                    currentApp.TryFindResource("VSstr_Error") as string,
                    //                    ex.Message,
                    //                    MessageBoxButton.OK,
                    //                    MessageBoxImage.Error,
                    //                    globalManager.IViewDBEnvironment.LangID));
                }
            }
        }

        private DataCenter CreateDataCenter()
        {
            // Если будем загружать FileManager, дописать фабричным методом
            return new ImuDataCenter(_ndatManager, _idatManager);
        }
        public void Dispose()
        {
            if (_disposed) return;

            _dataCenter.Clear();
            _idatManager.Close();
            _ndatManager.Close();

            if (_hasDataBase)
            {
                // Отписка от событий
                _dataBase.DatabaseChanged -= DataBase_Changed;
                if (_table is not null) _table.DataTableChangeFinished -= Table_ChangeFinished;
                // Есть несохраненные изменения в таблице
                if (_tableControl.HasUpdates())
                {
                    //var result = Luk_MessageBox.Show(_chartManager.GlobalManager.CurrentWindow,
                    //                                 App.Current.TryFindResource("VSstr_Information") as string,
                    //                                 $"{App.Current.TryFindResource("VSstr_TableUnsavedChanges")}" +
                    //                                 $"\n{App.Current.TryFindResource("VSstr_SaveChanges")}",
                    //                                 MessageBoxButton.YesNo,
                    //                                 MessageBoxImage.Information,
                    //                                 _chartManager.GlobalManager.IViewDBEnvironment.LangID);

                    //if (result == MessageBoxResult.Yes) _tableControl.Save(true);
                }

                _tableProvider.Dispose();
                _dataBase.Dispose();
            }

            _disposed = true;
        }

        // EVENTS
        private void Table_ChangeFinished(object sender, EventArgs e)
        {

        }
        private void DataBase_Changed(object sender, DbChangedEventArgs e)
        {

        }
    }
}
