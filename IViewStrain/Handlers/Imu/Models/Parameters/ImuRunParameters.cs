using System.IO;
using System.Text.Json;
using System.Windows;
using IViewStrain.Models.Parameters;
using Ncto.Luk.Drawing;
using Ncto.Luk.iViewData.DataProviders;
using Ncto.Luk.iViewDB;

namespace IViewStrain.Handlers.Imu.Models.Parameters
{
    internal class ImuRunParameters : RunParameters
    {
        public ImuRunParameters()
        {
            
        }
        public ImuRunParameters(DataCenter dataCenter, InspectionInfo inspectionInfo, string projectFile)
            : base(dataCenter, inspectionInfo)
        {
            if (!string.IsNullOrEmpty(projectFile))
            {
                ProjectFile = projectFile;
                ImuRunParameters proj = LoadParameters<ImuRunParameters>();

                if (proj is not null)
                {
                    //Настройки отображения
                    TableColumnView = proj.TableColumnView;

                    // Графики
                    IsSectionVisible = proj.IsSectionVisible;
                    IsFeatureVisible = proj.IsFeatureVisible;

                    // Distance
                    DistanceRange = proj.DistanceRange.IsEmpty || proj.DistanceRange.Span == 0 ? SpanRange.Empty : proj.DistanceRange;

                    // ViewTable

                    // ContextMenu
                }
            }
        }

        public override ImuRunParameters LoadParameters<ImuRunParameters>()
        {
            try
            {
                using StreamReader reader = new(ProjectFile);
                var dataJson = reader.ReadToEnd();
                return JsonSerializer.Deserialize<ImuRunParameters>(dataJson);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                App.Current.TryFindResource("VSstr_ErrorLoadingProjectFile") as string,
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
            return default;
        }
        public override string DataSerialize()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                return JsonSerializer.Serialize<ImuRunParameters>(this, options);
            }
            catch
            {
                return null;
            }
        }
        public override object Clone()
        {
            return MemberwiseClone();
        }
    }
}
