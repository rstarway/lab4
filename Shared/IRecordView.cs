namespace Shared
{
    /// <summary>
    /// Ввод и изменение данных одной записи.
    /// </summary>
    public interface IRecordView
    {
        /// <summary>Передает заполненные поля. Для новой записи ID равен нулю.</summary>
        event Action<RecordDto> SaveRequested;

        /// <summary>Открывает ввод новой записи с пустыми полями.</summary>
        void ShowNewRecord();

        /// <summary>Показывает данные существующей записи и предлагает их изменить.</summary>
        /// <param name="record">Данные записи для редактирования.</param>
        void ShowRecord(RecordDto record);

        /// <summary>Сообщает, что выбранную запись уже удалили.</summary>
        void ShowMissingRecord();

        /// <summary>Показывает результат сохранения.</summary>
        /// <param name="error">Текст ошибки или пустая строка, если запись сохранена.</param>
        /// <param name="message">Сообщение об успешном сохранении.</param>
        void ShowSaveResult(string error, string message);
    }
}
