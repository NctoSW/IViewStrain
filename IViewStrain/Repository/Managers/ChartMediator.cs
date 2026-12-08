using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IViewStrain.Models.Parameters;
using IViewStrain.Repository.Interfaces;
using IViewStrain.View;

namespace IViewStrain.Repository.Managers
{
    public sealed class ChartMediator
    {
        private readonly GlobalManager _globalManager;   
        private readonly ChartManager _masterRun;
        private readonly List<ChartManager> _previousRuns;
        private readonly ISyncService _syncService;
        private readonly IInfoProvider _infoProvider;
        private readonly IToolBarActions _toolBarActions;

        public ChartViewControl ChartViewControl { get; private set; }

        public ChartMediator(GlobalManager globalManager, InspectionsContext inspectionsContext)
        {
            // Runs
            
            // Services
            ChartViewControl = new ChartViewControl();
        }
    }
}
