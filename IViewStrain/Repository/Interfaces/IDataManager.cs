using Ncto.Luk.iViewData.DataProviders;
using Ncto.Luk.iViewDB;
using Ncto.Luk.iViewDB.Controls;

namespace IViewStrain.Repository.Interfaces
{
    public interface IDataManager : IDisposable
    {
        /// <summary>
        /// База данных
        /// </summary>
        public ViewSQLiteDataBase DataBase { get; }
        /// <summary>
        /// Таблица
        /// </summary>
        public ViewSQLiteTable Table { get; }
        /// <summary>
        /// Контрол отображения таблицы
        /// </summary>
        public ViewDBTableControl TableControl { get; }
        /// <summary>
        /// Провайдер работы с таблицей
        /// </summary>
        public ITableProvider TableProvider { get; }
        /// <summary>
        /// Загружена база данных
        /// </summary>
        public bool HasDataBase { get; }
        /// <summary>
        /// Центр работы с данными
        /// </summary>
        public DataCenter DataCenter { get; set; }
    }
}
