using Model;

namespace BusinessLogic
{
    /// <summary>
    /// Записи и состояние камер, рассчитанное по тому же списку записей.
    /// </summary>
    public class RecordSnapshot
    {
        /// <summary>Записи после сохранения изменений, в порядке ID.</summary>
        public List<Record> Records { get; }
        /// <summary>Номера занятых камер по возрастанию.</summary>
        public List<int> Busy { get; }
        /// <summary>Номера свободных камер по возрастанию.</summary>
        public List<int> Free { get; }
        /// <summary>Общее количество камер.</summary>
        public int Cells { get; }

        /// <summary>Собирает данные для события об изменении записей.</summary>
        /// <param name="records">Список записей после изменения.</param>
        /// <param name="busy">Занятые камеры из этого списка.</param>
        /// <param name="free">Оставшиеся свободные камеры.</param>
        /// <param name="cells">Общее количество камер.</param>
        public RecordSnapshot(List<Record> records, List<int> busy, List<int> free, int cells)
        {
            Records = records;
            Busy = busy;
            Free = free;
            Cells = cells;
        }
    }
}
