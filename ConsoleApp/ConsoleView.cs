using Shared;

namespace ConsoleApp
{
    /// <summary>
    /// Показывает консольное меню и передает запросы презентеру.
    /// </summary>
    public class ConsoleView : IView, IRecordView
    {
        List<RecordDto> list = new List<RecordDto>();
        List<int> free = new List<int>();
        int cells;

        /// <inheritdoc/>
        public event Action RecordsRequested;
        /// <inheritdoc/>
        public event Action<int> RecordRequested;
        /// <inheritdoc/>
        public event Action<RecordDto> SaveRequested;
        /// <inheritdoc/>
        public event Action<int> DeleteRequested;
        /// <inheritdoc/>
        public event Action<string> SearchRequested;
        /// <inheritdoc/>
        public event Action CellsRequested;

        /// <summary>
        /// Показывает меню и обрабатывает ввод до выхода из программы.
        /// </summary>
        public void Run()
        {
            while (true)
            {
                try
                {
                    if (!Console.IsOutputRedirected)
                        Console.Clear();
                    Console.WriteLine("===== Учет поступлений в морг =====");
                    Console.WriteLine();
                    if (RecordsRequested != null)
                        RecordsRequested();
                    if (list.Count == 0)
                        Console.WriteLine("Записей нет");
                    foreach (RecordDto r in list)
                        Print(r);
                    Console.WriteLine();
                    if (CellsRequested != null)
                        CellsRequested();
                    Console.WriteLine("Свободные камеры: " + string.Join(", ", free));
                    Console.WriteLine("===================================");
                    Console.WriteLine("1 - добавить");
                    Console.WriteLine("2 - изменить");
                    Console.WriteLine("3 - удалить");
                    Console.WriteLine("4 - поиск по причине");
                    Console.WriteLine("0 - выход");
                    Console.Write("> ");
                    string s = Console.ReadLine();

                    if (s == null || s.Trim() == "0")
                        break;

                    switch (s.Trim())
                    {
                        case "1":
                            RecordRequested?.Invoke(0);
                            break;

                        case "2":
                            int? id = AskNumber("id: ", "ID должен быть положительным числом");
                            if (id > 0)
                                RecordRequested?.Invoke(id.Value);
                            else if (id.HasValue)
                                Console.WriteLine("ID должен быть положительным числом");
                            break;

                        case "3":
                            int? deleteId = AskNumber("id: ", "id должен быть числом");
                            if (deleteId != null && DeleteRequested != null)
                                DeleteRequested(deleteId.Value);
                            break;

                        case "4":
                            Console.Write("Причина: ");
                            string str = Console.ReadLine();
                            if (SearchRequested != null)
                                SearchRequested(str);
                            break;

                        default:
                            Console.WriteLine("Нет такого пункта");
                            break;
                    }

                    Console.WriteLine();
                    Console.Write("Нажми Enter...");
                    Console.ReadLine();
                }
                catch (Exception e)
                {
                    Console.WriteLine();
                    Console.WriteLine("Что-то пошло не так: " + e.Message);
                    Console.Write("Enter - попробовать еще раз, 0 - выход: ");
                    string a = Console.ReadLine();
                    if (a == null || a.Trim() == "0")
                        break;
                }
            }
        }

        /// <inheritdoc/>
        public void ShowRecords(List<RecordDto> list)
        {
            this.list = list;
        }

        /// <inheritdoc/>
        public void ShowSearch(List<RecordDto> list)
        {
            if (list.Count == 0)
                Console.WriteLine("Ничего не найдено");
            foreach (RecordDto r in list)
                Print(r);
        }

        /// <inheritdoc/>
        public void ShowCells(List<int> busy, List<int> free, int cells)
        {
            this.free = free;
            this.cells = cells;
        }

        /// <inheritdoc/>
        public void ShowNewRecord()
        {
            EnterRecord(0);
        }

        /// <inheritdoc/>
        public void ShowRecord(RecordDto record)
        {
            Print(record);
            EnterRecord(record.ID);
        }

        /// <inheritdoc/>
        public void ShowMissingRecord()
        {
            Console.WriteLine("Записи с таким id нет");
        }

        void EnterRecord(int id)
        {
            RecordDto record = AskRecord();
            if (record != null)
            {
                record.ID = id;
                SaveRequested?.Invoke(record);
            }
        }

        /// <inheritdoc/>
        public void ShowSaveResult(string error, string message)
        {
            if (error == "")
                Console.WriteLine(message);
            else
                Console.WriteLine(error);
        }

        /// <inheritdoc/>
        public void ShowDeleteResult(bool deleted)
        {
            if (deleted)
                Console.WriteLine("Удалено");
            else
                Console.WriteLine("Нет такой записи");
        }

        // Выводит одну запись одной строкой.
        void Print(RecordDto r)
        {
            Console.WriteLine(r.ID + " | " + r.Name + " | " + r.Age + " | " + r.Date.ToShortDateString() + " | " + r.Cause + " | камера " + r.Cell);
        }

        // Спрашивает число. Если ввели не число, пишет ошибку и возвращает null.
        int? AskNumber(string question, string error)
        {
            Console.Write(question);
            int n;
            if (!int.TryParse(Console.ReadLine(), out n))
            {
                Console.WriteLine(error);
                return null;
            }
            return n;
        }

        // Спрашивает поля записи. Сами данные проверяет бизнес-логика.
        RecordDto AskRecord()
        {
            RecordDto r = new RecordDto();
            Console.Write("ФИО: ");
            r.Name = Console.ReadLine();

            int? age = AskNumber("Возраст: ", "Возраст должен быть числом");
            if (age == null)
                return null;
            r.Age = age.Value;

            Console.Write("Дата (дд.мм.гггг): ");
            DateTime date;
            if (!DateTime.TryParse(Console.ReadLine(), out date))
            {
                Console.WriteLine("Неправильная дата");
                return null;
            }
            r.Date = date;

            Console.Write("Причина смерти: ");
            r.Cause = Console.ReadLine();

            int? cell = AskNumber("Камера (1-" + cells + "): ", "Камера должна быть числом");
            if (cell == null)
                return null;
            r.Cell = cell.Value;
            return r;
        }
    }
}
