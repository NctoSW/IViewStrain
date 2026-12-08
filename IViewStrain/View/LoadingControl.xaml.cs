using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using IViewStrain.Models.Parameters;
using IViewStrain.Repository.Managers;
using Ncto.Luk.Controls.WPF;
using Ncto.Luk.iViewDB;
using Ncto.Luk.iViewDBIDs;
using Ncto.Luk.PigData.Imu.Idat;
using Ncto.Luk.PigData.Imu.Ndat;
using Ncto.Luk.Tools.IO;
using Ncto.Luk.UI.WPF;
using static Ncto.Luk.Controls.WPF.Luk_MessageBox;

namespace IViewStrain.View
{
    /// <summary>
    /// Логика взаимодействия для LoadingControl.xaml
    /// </summary>
    public partial class LoadingControl : UserControl
    {
        public event Action<LoadingControl> InitializationCompleted;

        private const string IVDPROJECTEXTENSION = ".ivdproj";
        private readonly GlobalManager _globalManager;
        private InitParameters _initParameters;
        private InspectionsContext _inspectionsContext;
        private bool SetEnabledBtn
        {
            set
            {
                UploadDF_Button.IsEnabled = value;
                UploadDB_Button.IsEnabled = value;
                UploadPF_Button.IsEnabled = value;
            }
        }

        public LoadingControl(GlobalManager globalManager)
        {
            InitializeComponent();

            _globalManager = globalManager;
            UpdateCulture();

            RecentFiles.Init(globalManager.IViewDBEnvironment.RecentFiles);
        }

        private static string GetFullPathAndFileExists(string relativePath, string basePath)
        {
            if (string.IsNullOrEmpty(relativePath) || string.IsNullOrEmpty(basePath)) return string.Empty;

            string fullPath = PathTools.GetFullPath(relativePath, basePath);
            return PathTools.FileExist(fullPath) ? fullPath : string.Empty;
        }
        private void LoadInitParameters(string pathProjectFile)
        {
            if (!PathTools.FileExist(pathProjectFile)) return;

            try
            {
                using StreamReader reader = new(pathProjectFile);
                var data = reader.ReadToEnd();
                _initParameters = JsonSerializer.Deserialize<InitParameters>(data);
            }
            catch (Exception ex)
            {
                Luk_MessageBox.Show(App.Current.MainWindow,
                                    App.Current.TryFindResource("VSstr_ErrorLoadingProjectFile") as string,
                                    ex.Message,
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error,
                                    _globalManager.IViewDBEnvironment.LangID);
            }
        }
        private HashSet<string> GetSelectedInspections(string dbName, string caption)
        {
            if (_initParameters is null) return new HashSet<string>();
            HashSet<string> selectedInspections = _initParameters.PreviousRuns.Where(w => string.Equals(w.DbName, dbName) && !string.Equals(w.InspectionCaption, caption))
                                                                              .Select(s => s.InspectionCaption)
                                                                              .ToHashSet();
            if (string.Equals(_initParameters.DbName, dbName) && !string.Equals(_initParameters.InspectionCaption, caption))
            {
                selectedInspections.Add(_initParameters.InspectionCaption);
            }

            return selectedInspections;
        }
        private void UpdateCulture()
        {
            switch (_globalManager.IViewDBEnvironment.LangID)
            {
                case LangId.LANG_Ru:
                    Language_Image.SetResourceReference(Image.SourceProperty, "Flag_Ru_16x16");
                    break;
                case LangId.LANG_En:
                    Language_Image.SetResourceReference(Image.SourceProperty, "Flag_Uk_16x16");
                    break;
            }
        }
        private void Reset()
        {
            _initParameters = null;
            SetEnabledBtn = true;

            RecentFiles.Visibility = Visibility.Visible;
            UploadDF_StackPanel.Visibility = Visibility.Collapsed;
            UploadDB_StackPanel.Visibility = Visibility.Collapsed;
        }
        public void Close()
        {
            _initParameters = null;
            _inspectionsContext = null;
        }

        // EVENTS
        private void AddItem_BtnClick(object sender, RoutedEventArgs e)
        {
            var fe = sender as FrameworkElement;

            if (fe.DataContext is InitParameters ip)
            {
                ip.PreviousRuns.Add(new InitParameters());
            }
        }
        private void DeleteItem_BtnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                if (_initParameters?.PreviousRuns is ObservableCollection<InitParameters> source)
                {
                    if (btn.DataContext is InitParameters parameters)
                    {
                        source.Remove(parameters);
                    }
                }
            }
        }
        private void BackUpload_BtnClick(object sender, RoutedEventArgs e)
        {
            Reset();
        }
        // Загрузить файлы данных
        private void UploadDF_BtnClick(object sender, RoutedEventArgs e)
        {
            _initParameters = new();
            SetEnabledBtn = false;
            UploadDF_StackPanel.Visibility = Visibility.Visible;
            UploadDF_StackPanel.DataContext = _initParameters;

            RecentFiles.Visibility = Visibility.Collapsed;
        }
        private void UploadFile_BtnClick(object sender, RoutedEventArgs e)
        {
            var fe = sender as FrameworkElement;
            if (string.IsNullOrEmpty(fe.Tag.ToString())) return;

            if (fe.DataContext is InitParameters ip)
            {
                bool isIMU = string.Equals(fe.Tag, IdatFile.DefaultExt);

                try
                {
                    if (isIMU)
                    {
                        string path = FileDialogs.OpenFileDialog(App.Current.MainWindow,
                                                                 App.Current.TryFindResource("VSstr_OpenFile") as string,
                                                                 new FileDialogs.Filter(App.Current.TryFindResource("VSstr_IMUFile") as string, IdatFile.FileExtension),
                                                                 IdatFile.DefaultExt);
                        if (!PathTools.FileExist(path)) return;

                        ip.ImuDataPath = path;
                    }
                    else
                    {
                        string path = FileDialogs.OpenFileDialog(App.Current.MainWindow,
                                                                 App.Current.TryFindResource("VSstr_OpenFile") as string,
                                                                 new FileDialogs.Filter(App.Current.TryFindResource("VSstr_ProfileFile") as string, NdatFile.FileExtension),
                                                                 NdatFile.DefaultExt);
                        if (!PathTools.FileExist(path)) return;

                        ip.ProfileDataPath = path;
                    }
                }
                catch (Exception ex)
                {
                    Luk_MessageBox.Show(App.Current.MainWindow,
                                        App.Current.TryFindResource("VSstr_Error") as string,
                                        ex.Message,
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Error,
                                        _globalManager.IViewDBEnvironment.LangID);
                }
            }
        }
        private void RemoveFile_BtnClick(object sender, RoutedEventArgs e)
        {
            var fe = sender as FrameworkElement;
            if (string.IsNullOrEmpty(fe.Tag.ToString())) return;

            if (fe.DataContext is InitParameters ip)
            {
                bool isIMU = string.Equals(fe.Tag, IdatFile.DefaultExt);

                if (isIMU) ip.ImuDataPath = null;
                else ip.ProfileDataPath = null;
            }
        }
        private void ContinueDF_BtnClick(object sender, RoutedEventArgs e)
        {
            static bool CanContinueWithParameters(InitParameters initParameters)
            {
                if (initParameters is null) return false;

                return !string.IsNullOrEmpty(initParameters.ImuDataPath) || !string.IsNullOrEmpty(initParameters.ProfileDataPath);
            }
            static InspectionInfo CreateInspectionInfo(InitParameters initParameters)
            {
                InspectionInfo inspectionInfo = new(null, null, null, TableId.Undef);

                if (!string.IsNullOrEmpty(initParameters.ImuDataPath)) inspectionInfo.ImuDataFile = initParameters.ImuDataPath;
                if (!string.IsNullOrEmpty(initParameters.ProfileDataPath)) inspectionInfo.ProfileDataFile = initParameters.ProfileDataPath;

                return inspectionInfo;
            }

            if (!CanContinueWithParameters(_initParameters)) return;

            try
            {
                _inspectionsContext = new InspectionsContext()
                {
                    // MasterRun
                    MasterInspectionInfo = CreateInspectionInfo(_initParameters)
                };
                // PreviousRuns
                foreach (var run in _initParameters.PreviousRuns)
                {
                    if (CanContinueWithParameters(run))
                    {
                        _inspectionsContext.PreviousInspectionInfos.Add(CreateInspectionInfo(run));
                    }
                }

                if (_globalManager.InitChartMediator(_inspectionsContext))
                {
                    InitializationCompleted?.Invoke(this);
                }
            }
            catch (Exception ex)
            {
                Luk_MessageBox.Show(App.Current.MainWindow,
                                    App.Current.TryFindResource("VSstr_Error") as string,
                                    ex.Message,
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error,
                                    _globalManager.IViewDBEnvironment.LangID);
            }
        }
        // Загрузить БД
        private void UploadDB_BtnClick(object sender, RoutedEventArgs e)
        {
            _initParameters = new();
            SetEnabledBtn = false;
            UploadDB_StackPanel.Visibility = Visibility.Visible;
            UploadDB_StackPanel.DataContext = _initParameters;

            RecentFiles.Visibility = Visibility.Collapsed;
        }
        private void LoadDB_BtnClick(object sender, RoutedEventArgs e)
        {
            var fe = sender as FrameworkElement;

            if (fe.DataContext is InitParameters ip)
            {
                try
                {
                    string path = FileDialogs.OpenFileDialog(App.Current.MainWindow,
                                                             App.Current.TryFindResource("VSstr_OpenFile") as string,
                                                             new FileDialogs.Filter(App.Current.TryFindResource("VSstr_Database") as string, ".db"),
                                                             ".db");
                    if (!PathTools.FileExist(path)) return;

                    ip.DbName = path;
                    ip.Inspections = null;
                    ip.InspectionCaption = null;
                    ip.IVDProjecFile = null;
                    ip.ImuDataPath = null;
                    ip.ProfileDataPath = null;
                }
                catch (Exception ex)
                {
                    Luk_MessageBox.Show(App.Current.MainWindow,
                                        App.Current.TryFindResource("VSstr_Error") as string,
                                        ex.Message,
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Error,
                                        _globalManager.IViewDBEnvironment.LangID);
                }
            }
        }
        private void DropDownOpened_CBDropOpened(object sender, EventArgs e)
        {
            var cb = sender as ComboBox;

            if (cb.DataContext is InitParameters ip)
            {
                if (ip.DbName is null) return;

                var selectedInspections = GetSelectedInspections(ip.DbName, ip.InspectionCaption);
                ProjectInfo projectInfo = new(ip.DbName, true);
                // Список с актуальными элементами
                var targetInspections = projectInfo.InspInfo.Where(w => w.TableId is TableId.Features
                                                                     && !selectedInspections.Contains(w.Caption))
                                                            .ToList();
                if (ip.Inspections is null)
                {
                    ip.Inspections = new(targetInspections);
                }
                else
                {
                    // Удаляем не актуальные элементы 
                    for (int i = ip.Inspections.Count - 1; i >= 0; i--)
                    {
                        var item = ip.Inspections[i];
                        if (!targetInspections.Any(t => string.Equals(t.Caption, item.Caption)))
                        {
                            ip.Inspections.RemoveAt(i);
                        }
                    }
                    // Добавляем актуальные элементы 
                    foreach (var item in targetInspections)
                    {
                        if (!ip.Inspections.Any(c => string.Equals(c.Caption, item.Caption)))
                        {
                            ip.Inspections.Add(item);
                        }
                    }
                }
            }
        }
        private void SelectionTable_CBSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var cb = sender as ComboBox;

            if (cb.SelectedValue is InspectionInfo insp && cb.DataContext is InitParameters ip)
            {
                ip.InspectionCaption = insp.Caption;
                ip.ImuDataPath = insp.ImuDataFile;
                ip.ProfileDataPath= insp.ProfileDataFile;
                ip.IVDProjecFile = null;
            }
        }
        private void LoadIvdPF_BtnClick(object sender, RoutedEventArgs e)
        {
            var fe = sender as FrameworkElement;

            if (fe.DataContext is InitParameters ip)
            {
                string path = FileDialogs.OpenFileDialog(App.Current.MainWindow,
                                                         App.Current.TryFindResource("VSstr_OpenFile") as string,
                                                         new FileDialogs.Filter(App.Current.TryFindResource("VSstr_IViewDataProjectFile") as string, IVDPROJECTEXTENSION),
                                                         IVDPROJECTEXTENSION);
                if (!PathTools.FileExist(path)) return;

                ip.IVDProjecFile = path;
            }
        }
        private void ContinueDB_BtnClick(object sender, RoutedEventArgs e)
        {
            static bool CanContinueWithParameters(InitParameters initParameters)
            {
                if (initParameters is null) return false;

                return !string.IsNullOrEmpty(initParameters.DbName)
                       && !string.IsNullOrEmpty(initParameters.InspectionCaption)
                       && initParameters.Inspections?.Count > 0;
            }
            static InspectionInfo CreateInspectionInfo(InitParameters initParameters, GlobalManager globalManager)
            {
                InspectionInfo inspectionInfo = null;
                var inspections = initParameters.Inspections.Where(i => string.Equals(i.Caption, initParameters.InspectionCaption, StringComparison.Ordinal))
                                                            .ToArray();
                if (inspections.Length > 0)
                {
                    if (inspections.Length > 1)
                    {
                        Luk_MessageBox.Show(App.Current.MainWindow,
                                            App.Current.TryFindResource("VSstr_Error") as string,
                                            $"{App.Current.TryFindResource("VSstr_ThereAreSeveralInspectionsWithNameInDatabase")} '{initParameters.InspectionCaption}'" +
                                            $"\t{App.Current.TryFindResource("VSstr_TheFirstInspectionWillBeLoaded")}",
                                            MessageBoxButton.OK,
                                            MessageBoxImage.Error,
                                            globalManager.IViewDBEnvironment.LangID);
                    }

                    inspectionInfo = inspections[0];
                }

                return inspectionInfo;
            }

            if (!CanContinueWithParameters(_initParameters)) return;

            try
            {
                // MasterRun
                _inspectionsContext = new InspectionsContext()
                {
                    MasterInspectionInfo = CreateInspectionInfo(_initParameters, _globalManager)
                };
                // PreviousRuns
                foreach (var run in _initParameters.PreviousRuns)
                {
                    if (CanContinueWithParameters(run))
                    {
                        var prevInspectionInfo = CreateInspectionInfo(run, _globalManager);
                        if (prevInspectionInfo is not null) _inspectionsContext.PreviousInspectionInfos.Add(prevInspectionInfo);
                    }
                }

                if (_globalManager.InitChartMediator(_inspectionsContext))
                {
                    InitializationCompleted?.Invoke(this);
                }
            }
            catch (Exception ex)
            {
                Luk_MessageBox.Show(App.Current.MainWindow,
                                    App.Current.TryFindResource("VSstr_Error") as string,
                                    ex.Message,
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error,
                                    _globalManager.IViewDBEnvironment.LangID);
            }
        }
        // Загрузить файл-проект
        private void UploadPF_BtnClick(object sender, RoutedEventArgs e)
        {
            static bool CanContinueWithParametersDB(InitParameters initParameters)
            {
                return initParameters is not null
                    && !string.IsNullOrEmpty(initParameters.DbName)
                    && !string.IsNullOrEmpty(initParameters.InspectionCaption);
            }
            static bool CanContinueWithParametersDF(InitParameters initParameters)
            {
                return initParameters is not null
                    && (!string.IsNullOrEmpty(initParameters.ImuDataPath)
                        || !string.IsNullOrEmpty(initParameters.ProfileDataPath));
            }
            static InspectionInfo CreateInspectionInfoDB(string pathDB, InitParameters initParameters, GlobalManager globalManager)
            {
                ProjectInfo projectInfo = new(pathDB, true);
                var inspections = projectInfo.InspInfo.Where(i => string.Equals(i.Caption, initParameters.InspectionCaption, StringComparison.Ordinal))
                                                      .ToArray();
                InspectionInfo inspectionInfo = null;

                if (inspections.Length > 0)
                {
                    if (inspections.Length > 1)
                    {
                        Luk_MessageBox.Show(App.Current.MainWindow,
                                            App.Current.TryFindResource("VSstr_Error") as string,
                                            $"{App.Current.TryFindResource("VSstr_ThereAreSeveralInspectionsWithNameInDatabase")} '{initParameters.InspectionCaption}'" +
                                            $"\t{App.Current.TryFindResource("VSstr_TheFirstInspectionWillBeLoaded")}",
                                            MessageBoxButton.OK,
                                            MessageBoxImage.Error,
                                            globalManager.IViewDBEnvironment.LangID);
                    }

                    inspectionInfo = inspections[0];
                }

                return inspectionInfo;
            }
            static InspectionInfo CreateInspectionInfoDF(string directoryPF, InitParameters initParameters)
            {
                InspectionInfo inspectionInfo = new(null, null, null, TableId.Undef);

                if (!string.IsNullOrEmpty(initParameters.ImuDataPath))
                {
                    string fullPathIMU = PathTools.GetFullPath(initParameters.ImuDataPath, directoryPF);
                    inspectionInfo.ImuDataFile = fullPathIMU;
                }
                if (!string.IsNullOrEmpty(initParameters.ProfileDataPath))
                {
                    string fullPathProfile = PathTools.GetFullPath(initParameters.ProfileDataPath, directoryPF);
                    inspectionInfo.ProfileDataFile = fullPathProfile;
                }

                return inspectionInfo;
            }

            try
            {
                // Загрузка файла-проекта
                string pathProjectFile = FileDialogs.OpenFileDialog(App.Current.MainWindow,
                                                         App.Current.TryFindResource("VSstr_OpenFile") as string,
                                                         new FileDialogs.Filter(App.Current.TryFindResource("VSstr_ProjectFile") as string, GlobalManager.PROJECTEXTENSION),
                                                         GlobalManager.PROJECTEXTENSION);
                LoadInitParameters(pathProjectFile);
                string directoryPF = PathTools.GetDirectory(pathProjectFile);

                if (_initParameters is null) return;

                _inspectionsContext = new InspectionsContext();
                // Инициализация через БД
                if (CanContinueWithParametersDB(_initParameters))
                {
                    // MasterRun
                    string fullPathDb = GetFullPathAndFileExists(_initParameters.DbName, directoryPF);
                    if (string.IsNullOrEmpty(fullPathDb)) return;

                    InspectionInfo inspectionInfo = CreateInspectionInfoDB(fullPathDb, _initParameters, _globalManager);
                    if (inspectionInfo is null)
                    {
                        string err = App.Current.TryFindResource("VSstr_ErrorLoadingInspectionMasterRun") as string;
                        string ins = $"\n{_initParameters.DbName}-{_initParameters.InspectionCaption}";
                        throw new Exception(err + ins);
                    }
                    _inspectionsContext.MasterInspectionInfo = inspectionInfo;

                    // PreviousRuns
                    foreach (var run in _initParameters.PreviousRuns)
                    {
                        if (CanContinueWithParametersDB(run))
                        {
                            string fullPathDbPrev = GetFullPathAndFileExists(run.DbName, directoryPF);
                            if (string.IsNullOrEmpty(fullPathDbPrev)) continue;

                            var prevInspectionInfo = CreateInspectionInfoDB(fullPathDbPrev, run, _globalManager);
                            if (prevInspectionInfo is not null) _inspectionsContext.PreviousInspectionInfos.Add(prevInspectionInfo);
                        }
                    }
                }
                // Инициализация через файл данных
                else if (CanContinueWithParametersDF(_initParameters))
                {
                    // MasterRun
                    _inspectionsContext.MasterInspectionInfo = CreateInspectionInfoDF(directoryPF, _initParameters);

                    // PreviousRuns
                    foreach (var run in _initParameters.PreviousRuns)
                    {
                        if (CanContinueWithParametersDF(run))
                        {
                            _inspectionsContext.PreviousInspectionInfos.Add(CreateInspectionInfoDF(directoryPF, run));
                        }
                    }
                }

                if (_inspectionsContext.MasterInspectionInfo is null) return;
                if (_globalManager.InitChartMediator(_inspectionsContext, pathProjectFile))
                {
                    InitializationCompleted?.Invoke(this);
                }
            }
            catch (Exception ex)
            {
                Luk_MessageBox.Show(App.Current.MainWindow,
                                    App.Current.TryFindResource("VSstr_Error") as string,
                                    ex.Message,
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error,
                                    _globalManager.IViewDBEnvironment.LangID);
            }
        }
        // Кнопки на главном экране
        private void SwitchCulture_BtnClick(object sender, RoutedEventArgs e)
        {
            _globalManager.SwitchCulture();
            UpdateCulture();
        }
        private void OpenDBSettingsWindow_BtnClick(object sender, RoutedEventArgs e)
        {
            _globalManager.OpenDBSettingsWindow();
            Close();
        }
        private void OpenUserSettingsWindow_BtnClick(object sender, RoutedEventArgs e)
        {

        }
        private void CloseProgram_BtnClick(object sender, RoutedEventArgs e)
        {
            _globalManager.CloseProgram();
        }
        private void RecentlyUsed_RFSelectionChanged(object sender, Ncto.Luk.Controls.Luk_ValueChangedEventArgs e)
        {

        }
    }
}
