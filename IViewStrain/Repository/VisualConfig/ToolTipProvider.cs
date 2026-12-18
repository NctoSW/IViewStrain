using System.Data;
using System.Text;
using IViewStrain.Models.Charts;
using IViewStrain.Repository.Interfaces;
using Ncto.Luk.Charts;

namespace IViewStrain.Repository.VisualConfig
{
    public static class ToolTipProvider
    {
        private static List<ChartConstructor> _chartCtors;
        private static ITableProvider _tableProvider;

        /// <summary>
        /// Отображать ToolTip на графике
        /// </summary>
        public static bool ShowToolTip { get; set; } = true;

        private static DataRow GetTableRowByRowId(object rowId)
        {
            long id = 0;
            bool res = rowId != null;
            if (rowId is string)
            {
                res = long.TryParse(rowId as string, out id);
            }
            else
            {
                id = Convert.ToInt64(rowId);
            }
            return res ? _tableProvider.Table.DataTable.AsEnumerable()
                                                       .FirstOrDefault(o => o.RowState is not (DataRowState.Detached or DataRowState.Deleted)
                                                                            && o["rowid"].Equals(id)) : null;
        }
        private static string TooltipStringGenerator(List<SerieHittestResult> serieObjects)
        {
            if (!ShowToolTip) return string.Empty;

            StringBuilder sb = new();

            foreach (SerieHittestResult obj in serieObjects)
            {
                if (obj.HasValidData)
                {
                    foreach (HittestSeriePointInfo pt in obj.Points)
                    {
                        if (pt.Figure is not null)
                        {
                            DataRow row = GetTableRowByRowId(pt.Figure.Uid);

                            if (row is not null)
                            {
                                if (sb.Length != 0)
                                {
                                    sb.AppendLine();
                                    sb.AppendLine();
                                }

                                if (!string.IsNullOrWhiteSpace(pt.Figure.Tooltip)) sb.Append(pt.Figure.Tooltip);
                                else sb.Append(GetTooltipForRow(row));
                            }
                        }
                    }
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// Сбросить подсказку
        /// </summary>
        public static void ResetToolTip()
        {
            if (_chartCtors is null) return;

            foreach (var chart in _chartCtors.Where(w => w.Chart is not null).Select(s => s.Chart))
            {
                chart.IsTooltipEnabled = false;
                chart.IsTooltipEnabled = true;
                chart.TooltipPresenter.TooltipStringProvider = TooltipStringGenerator;
            }
        }
        /// <summary>
        /// Получить подсказку для записи
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        public static string GetTooltipForRow(DataRow row)
        {
            return null;
        }
    }
}
