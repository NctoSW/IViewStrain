using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IViewStrain.Models.Charts;
using IViewStrain.Repository.Interfaces;
using IViewStrain.View;
using IViewStrain.View.ViewWindows;

namespace IViewStrain.Repository.Services
{
    public class SyncService : ISyncService
    {
        private readonly List<ChartViewWindow> _chartViewWindows;
        private readonly List<ChartViewControl> _chartViewControls;
        private readonly List<ChartConstructor> _chartConstructors;

        public IReadOnlyList<ChartViewWindow> ChartViewWindows => _chartViewWindows;
        public IReadOnlyList<ChartViewControl> ChartViewControls => _chartViewControls;
        public IReadOnlyList<ChartConstructor> ChartConstructors => _chartConstructors;
    }
}
