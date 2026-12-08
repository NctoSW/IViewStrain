using Ncto.Luk.iViewDB;

namespace IViewStrain.Models.Parameters
{
    public class InspectionsContext
    {
        public InspectionInfo MasterInspectionInfo;
        public List<InspectionInfo> PreviousInspectionInfos = new();
    }
}
