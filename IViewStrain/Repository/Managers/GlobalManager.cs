using System.IO;
using System.Reflection;
using System.Windows;
using IViewStrain.Models.Parameters;
using IViewStrain.Models.Settings;
using IViewStrain.View;
using Ncto.Luk.Controls.WPF;
using Ncto.Luk.iViewDB;
using Ncto.Luk.iViewDB.Controls;
using Ncto.Luk.iViewDBIDs;
using Ncto.Luk.Tools.IO;
using static Ncto.Luk.Controls.WPF.Luk_MessageBox;

namespace IViewStrain.Repository.Managers
{
    public class GlobalManager
    {
        public const string APPLICATIONNAME = "IViewStrain";
        public const string PROJECTEXTENSION = ".ivsproj";
        private static readonly string _globalSettingPath = $"Software\\NCTO\\{APPLICATIONNAME}";

        private readonly MainWindow _mainWindow;
        private readonly string _title;
        private ChartMediator _chartMediator;

        public readonly iViewDBEnvironment IViewDBEnvironment;
        public readonly IViewStrainEnvironment IViewStrainEnvironment;

        public GlobalManager(MainWindow mainWindow)
        {
            _mainWindow = mainWindow;

            // Init global setting
            IViewDBEnvironment = new(APPLICATIONNAME, _globalSettingPath);
            IViewStrainEnvironment = new(APPLICATIONNAME, _globalSettingPath, IViewDBEnvironment);
            InitCulture();

            // Title
            _title = CreateTitle();
            SetApplicationTitle();

            OpenLoadingControl();
            _mainWindow.Closing += MainWindow_Closing;
        }

        private static string CreateTitle()
        {
            string version = Assembly.GetExecutingAssembly().GetName().Version.ToString();
            string appName = Path.Combine(AppContext.BaseDirectory, System.Diagnostics.Process.GetCurrentProcess().ProcessName + ".exe");
            string time = File.GetLastWriteTime(appName).ToString();

            return $"{APPLICATIONNAME} ({version}, {time})";
        }
        private static string GetImageResource(InspectionTypeId inspectionType)
        {
            return inspectionType switch
            {
                InspectionTypeId.MCC => "Insp_GT_16x16",
                InspectionTypeId.SCC => "Insp_SCC_16x16",
                InspectionTypeId.MFL => "Insp_MFL_16x16",
                InspectionTypeId.TFI => "Insp_TFI_16x16",
                InspectionTypeId.UTM => "Insp_UTM_16x16",
                InspectionTypeId.UTWM => "Insp_UTWM_16x16",
                InspectionTypeId.UTCDL => "Insp_UTCDL_16x16",
                InspectionTypeId.UTCDT => "Insp_UTCDT_16x16",
                InspectionTypeId.UTCDLWM => "Insp_UTCDL_16x16",
                InspectionTypeId.UTCDTWM => "Insp_UTCDT_16x16",
                InspectionTypeId.IMU => "Insp_IMU_16x16",
                _ => null,
            };
        }
        private void OpenLoadingControl()
        {
            LoadingControl loadingControl = new(this);
            loadingControl.InitializationCompleted += LoadingControl_InitializationCompleted;
            _mainWindow.Content_UserControl.Content = loadingControl;
        }

        /// <summary>
        /// Переключить культуру
        /// <para>Изменяет языковые ресурсы</para>
        /// </summary>
        public void SwitchCulture()
        {
            switch (IViewDBEnvironment.LangID)
            {
                case LangId.LANG_Ru:
                    IViewDBEnvironment.LangID = LangId.LANG_En;
                    break;
                case LangId.LANG_En:
                    IViewDBEnvironment.LangID = LangId.LANG_Ru;
                    break;
            }

            InitCulture();
        }
        /// <summary>
        /// Инициализации культуры
        /// </summary>
        public void InitCulture()
        {
            switch (IViewDBEnvironment.LangID)
            {
                case LangId.LANG_Ru:
                    App.SelectCulture("ru-RU");
                    break;
                case LangId.LANG_En:
                    App.SelectCulture("en-US");
                    break;
            }

            IViewDBEnvironment.InitDictionaries();
        }
        /// <summary>
        /// Задать заголовок окна (MainWindow)
        /// </summary>
        /// <param name="name"></param>
        public void SetApplicationTitle(string name = null)
        {
            string title = _title;
            if (!string.IsNullOrEmpty(name))
            {
                title += $" - {name}";
            }
            _mainWindow.Title = title;
        }
        /// <summary>
        /// Открыть окно настроек базы данных
        /// </summary>
        public void OpenDBSettingsWindow()
        {
            ProjectEditorControl projectEditorControl = new(IViewDBEnvironment);
            projectEditorControl.CloseControl += ProjectEditorControl_CloseControl;
            _mainWindow.Content_UserControl.Content = projectEditorControl;
        }
        /// <summary>
        /// Закрыть программу
        /// </summary>
        public void CloseProgram()
        {
            _mainWindow.Close();
        }
        /// <summary>
        /// Инициализация ChartMediator
        /// </summary>
        /// <param name="parameters"></param>
        /// <param name="fileProject"></param>
        /// <returns></returns>
        public bool InitChartMediator(InspectionsContext inspections, string projectFile = null)
        {
            System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;
            bool result = true;

            try
            {
                _chartMediator = new ChartMediator(this, inspections);

                AddToRecentFile(projectFile, inspections.MasterInspectionInfo.Caption);
            }
            catch (Exception ex)
            {
                result = false;
                MessageBox.Show(ex.Message);
            }
            finally
            {
                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
            }
            
            return result;
        }
        /// <summary>
        /// Сохранить последний открытый файл-проект
        /// </summary>
        /// <param name="fullFileName"></param>
        /// <param name="inspection"></param>
        public void AddToRecentFile(string fullFileName, string inspectionCaption = null)
        {
            if (string.IsNullOrEmpty(fullFileName)) return;
            inspectionCaption ??= string.Empty;
            string imageResource = GetImageResource(InspectionTypeId.IMU);

            // Сохр только файл-проект
            if (PathTools.GetExtension(fullFileName).ToLower() != PROJECTEXTENSION) return;

            if (IViewDBEnvironment.RecentFiles.Any(o => string.Compare(o.FileInfo.FullName, fullFileName, true) == 0 && string.Compare(o.Comment, inspectionCaption, false) == 0))
            {
                RecentFileInfo item = IViewDBEnvironment.RecentFiles.First(o => string.Compare(o.FileInfo.FullName, fullFileName, true) == 0
                                                                             && string.Compare(o.Comment, inspectionCaption, false) == 0);
                int idx = IViewDBEnvironment.RecentFiles.IndexOf(item);
                IViewDBEnvironment.RecentFiles.Move(idx, 0);
            }
            else
            {
                IViewDBEnvironment.RecentFiles.Insert(0, new(new(fullFileName), imageResource, inspectionCaption));
            }

            while (IViewDBEnvironment.RecentFiles.Count > 10)
            {
                IViewDBEnvironment.RecentFiles.RemoveAt(IViewDBEnvironment.RecentFiles.Count - 1);
            }
        }

        // EVENTS
        private void LoadingControl_InitializationCompleted(LoadingControl sender)
        {
            if (sender is LoadingControl lc)
            {
                // Закрытие LoadingControl
                lc.InitializationCompleted -= LoadingControl_InitializationCompleted;
                lc.Close();
                _mainWindow.Content_UserControl.Content = null;

                _mainWindow.Content_UserControl.Content = _chartMediator.ChartViewControl;
            }
        }
        private void ProjectEditorControl_CloseControl(System.Windows.Controls.UserControl sender)
        {
            if (sender is IClosableUserControl us)
            {
                us.CloseControl -= ProjectEditorControl_CloseControl;
            }
            OpenLoadingControl();
        }
        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            // Закрыть все второстепенные окна
            foreach (Window item in Application.Current.Windows)
            {
                if (item == _mainWindow) continue;
                item.Close();
            }

            // Сохранить файл- проект

            // Сохранить глобальные настройки
            IViewDBEnvironment.SaveToRegistry();
            IViewStrainEnvironment.SaveToRegistry();
        }
    }
}
