using BusinessLogic;
using Model;
using Shared;

namespace Presenter
{
    /// <summary>
    /// Обрабатывает запросы представления и обновляет его после изменений.
    /// </summary>
    public class RecordPresenter : IDisposable
    {
        readonly IView view;
        readonly ILogic logic;

        /// <summary>
        /// Подписывается на запросы пользователя и изменения записей.
        /// </summary>
        /// <param name="view">Представление, от которого поступают запросы.</param>
        /// <param name="logic">Бизнес-логика для работы с записями.</param>
        public RecordPresenter(IView view, ILogic logic)
        {
            this.view = view;
            this.logic = logic;
            view.RecordsRequested += LoadRecords;
            view.DeleteRequested += Delete;
            view.SearchRequested += Search;
            view.CellsRequested += ShowCells;
            logic.RecordsChanged += RefreshRecords;
        }

        /// <summary>
        /// Отписывается от событий представления и бизнес-логики при закрытии приложения.
        /// </summary>
        public void Dispose()
        {
            view.RecordsRequested -= LoadRecords;
            view.DeleteRequested -= Delete;
            view.SearchRequested -= Search;
            view.CellsRequested -= ShowCells;
            logic.RecordsChanged -= RefreshRecords;
        }

        void RefreshRecords(RecordSnapshot snapshot)
        {
            view.ShowRecords(ToDtos(snapshot.Records));
            view.ShowCells(snapshot.Busy, snapshot.Free, snapshot.Cells);
        }

        /// <summary>Загружает все записи и передает их представлению.</summary>
        public void LoadRecords()
        {
            view.ShowRecords(ToDtos(logic.GetAll()));
        }

        void Delete(int id)
        {
            bool deleted = logic.Delete(id);
            view.ShowDeleteResult(deleted);
            if (!deleted)
                LoadRecords();
        }

        void Search(string str)
        {
            view.ShowSearch(ToDtos(logic.FindByCause(str)));
        }

        void ShowCells()
        {
            view.ShowCells(logic.BusyCells(), logic.FreeCells(), logic.Cells);
        }

        List<RecordDto> ToDtos(List<Record> list)
        {
            List<RecordDto> res = new List<RecordDto>();
            foreach (Record r in list)
                res.Add(RecordMapping.ToDto(r));
            return res;
        }
    }
}
