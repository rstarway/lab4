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
        readonly IRecordView recordView;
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
            view.AddRequested += Add;
            view.EditRequested += Edit;
            view.DeleteRequested += Delete;
            view.SearchRequested += Search;
            view.CellsRequested += ShowCells;
            logic.RecordsChanged += RefreshRecords;

            recordView = view as IRecordView;
            if (recordView != null)
                recordView.RecordRequested += OpenRecord;
        }

        /// <summary>
        /// Отписывается от событий представления и бизнес-логики при закрытии приложения.
        /// </summary>
        public void Dispose()
        {
            view.RecordsRequested -= LoadRecords;
            view.AddRequested -= Add;
            view.EditRequested -= Edit;
            view.DeleteRequested -= Delete;
            view.SearchRequested -= Search;
            view.CellsRequested -= ShowCells;
            logic.RecordsChanged -= RefreshRecords;

            if (recordView != null)
                recordView.RecordRequested -= OpenRecord;
        }

        void RefreshRecords()
        {
            LoadRecords();
            ShowCells();
        }

        void LoadRecords()
        {
            view.ShowRecords(ToDtos(logic.GetAll()));
        }

        void Add(RecordDto r)
        {
            string err = logic.Add(r.Name, r.Age, r.Date, r.Cause, r.Cell);
            view.ShowSaveResult(err, "Добавлено");
        }

        void Edit(RecordDto r)
        {
            string err = logic.Edit(r.ID, r.Name, r.Age, r.Date, r.Cause, r.Cell);
            view.ShowSaveResult(err, "Изменено");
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

        void OpenRecord(int id)
        {
            Record r = logic.GetById(id);
            if (r == null)
            {
                recordView.ShowRecord(null);
                LoadRecords();
                return;
            }
            recordView.ShowRecord(ToDto(r));
        }

        List<RecordDto> ToDtos(List<Record> list)
        {
            List<RecordDto> res = new List<RecordDto>();
            foreach (Record r in list)
                res.Add(ToDto(r));
            return res;
        }

        RecordDto ToDto(Record r)
        {
            RecordDto x = new RecordDto();
            x.ID = r.ID;
            x.Name = r.Name;
            x.Age = r.Age;
            x.Date = r.Date;
            x.Cause = r.Cause;
            x.Cell = r.Cell;
            return x;
        }
    }
}
