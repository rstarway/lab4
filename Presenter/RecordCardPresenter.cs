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

        /// <summary>Подключает карточку к бизнес-логике на время работы окна.</summary>
        /// <param name="view">Карточка записи.</param>
        /// <param name="logic">Бизнес-логика работы с записями.</param>
        public RecordCardPresenter(IRecordView view, ILogic logic)
        {
            this.view = view;
            this.logic = logic;
            view.SaveRequested += Save;
        }

        /// <summary>Открывает пустую карточку или загружает данные выбранной записи.</summary>
        /// <param name="id">ID выбранной записи или 0 для добавления.</param>
        /// <returns>false, если выбранной записи уже нет, иначе true.</returns>
        public bool Open(int id)
        {
            if (id == 0)
            {
                view.ShowNewRecord();
                return true;
            }

            Record record = logic.GetById(id);
            if (record == null)
            {
                view.ShowMissingRecord();
                return false;
            }

            view.ShowRecord(RecordMapping.ToDto(record));
            return true;
        }

        void Save(RecordDto record)
        {
            if (record.ID == 0)
            {
                string error = logic.Add(record.Name, record.Age, record.Date, record.Cause, record.Cell);
                view.ShowSaveResult(error, "Добавлено");
            }
            else
            {
                string error = logic.Edit(record.ID, record.Name, record.Age, record.Date, record.Cause, record.Cell);
                view.ShowSaveResult(error, "Изменено");
            }
        }

        /// <summary>Отписывается от сохранения при закрытии карточки.</summary>
        public void Dispose()
        {
            view.SaveRequested -= Save;
        }
    }
}
