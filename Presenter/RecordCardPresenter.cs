using BusinessLogic;
using Model;
using Shared;

namespace Presenter
{
    /// <summary>
    /// Загружает запись в карточку и сохраняет изменения через бизнес-логику.
    /// </summary>
    public class RecordCardPresenter : IDisposable
    {
        readonly IRecordView view;
        readonly ILogic logic;
        readonly int id;

        /// <summary>Подключает карточку к бизнес-логике на время работы окна.</summary>
        /// <param name="view">Карточка записи.</param>
        /// <param name="logic">Бизнес-логика работы с записями.</param>
        /// <param name="id">ID существующей записи или 0 для новой.</param>
        public RecordCardPresenter(IRecordView view, ILogic logic, int id)
        {
            this.view = view;
            this.logic = logic;
            this.id = id;
            view.SaveRequested += Save;
        }

        /// <summary>Заполняет карточку при редактировании. Для новой записи сохраняет пустые поля.</summary>
        /// <returns>false, если выбранной записи больше нет, иначе true.</returns>
        public bool Load()
        {
            if (id == 0)
                return true;

            Record record = logic.GetById(id);
            if (record == null)
                return false;

            view.ShowRecord(RecordMapping.ToDto(record));
            return true;
        }

        void Save(RecordDto record)
        {
            string error;
            if (id == 0)
                error = logic.Add(record.Name, record.Age, record.Date, record.Cause, record.Cell);
            else
                error = logic.Edit(id, record.Name, record.Age, record.Date, record.Cause, record.Cell);

            view.ShowSaveResult(error);
        }

        /// <summary>Отписывается от сохранения при закрытии карточки.</summary>
        public void Dispose()
        {
            view.SaveRequested -= Save;
        }
    }
}
