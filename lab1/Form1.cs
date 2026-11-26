using Shared;

namespace lab1
{
    /// <summary>
    /// Главное окно: таблица записей, поиск и камеры.
    /// </summary>
    public partial class Form1 : Form, IRecordView
    {
        bool saved;

        public event Action RecordsRequested;
        public event Action<RecordDto> AddRequested;
        public event Action<RecordDto> EditRequested;
        public event Action<int> DeleteRequested;
        public event Action<string> SearchRequested;
        public event Action CellsRequested;
        public event Action<int> RecordRequested;

        /// <summary>
        /// Создает главное окно.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Запрашивает записи при запуске приложения.
        /// </summary>
        public void LoadRecords()
        {
            if (RecordsRequested != null)
                RecordsRequested();
        }

        /// <summary>
        /// Показывает записи в таблице.
        /// </summary>
        /// <param name="list">Записи для показа</param>
        public void ShowRecords(List<RecordDto> list)
        {
            dataGridView1.Rows.Clear();
            foreach (RecordDto r in list)
            {
                dataGridView1.Rows.Add(r.ID, r.Name, r.Age, r.Date.ToShortDateString(), r.Cause, r.Cell);
            }
        }

        /// <summary>
        /// Кнопка «Добавить»: открывает карточку, пока запись не добавится или пользователь не нажмет «Отмена».
        /// </summary>
        /// <param name="sender">Кнопка</param>
        /// <param name="e">Данные события</param>
        private void button1_Click(object sender, EventArgs e)
        {
            using (RecordForm f = new RecordForm())
            {
                while (f.ShowDialog() == DialogResult.OK)
                {
                    saved = false;
                    if (AddRequested != null)
                        AddRequested(ReadRecord(f, 0));
                    if (saved)
                        return;
                }
            }
        }

        /// <summary>
        /// Кнопка «Изменить»: открывает карточку выбранной записи.
        /// </summary>
        /// <param name="sender">Кнопка</param>
        /// <param name="e">Данные события</param>
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выбери запись в таблице");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            if (RecordRequested != null)
                RecordRequested(id);
        }

        /// <summary>
        /// Показывает карточку и передает измененные данные.
        /// </summary>
        public void ShowRecord(RecordDto r)
        {
            if (r == null)
            {
                MessageBox.Show("Записи уже нет, обнови таблицу");
                return;
            }

            using (RecordForm f = new RecordForm(r))
            {
                while (f.ShowDialog() == DialogResult.OK)
                {
                    saved = false;
                    if (EditRequested != null)
                        EditRequested(ReadRecord(f, r.ID));
                    if (saved)
                        return;
                }
            }
        }

        RecordDto ReadRecord(RecordForm f, int id)
        {
            RecordDto r = new RecordDto();
            r.ID = id;
            r.Name = f.name;
            r.Age = f.age;
            r.Date = f.date;
            r.Cause = f.cause;
            r.Cell = f.cell;
            return r;
        }

        /// <summary>
        /// Показывает ошибку сохранения в карточке.
        /// </summary>
        public void ShowSaveResult(string err, string message)
        {
            saved = err == "";
            if (!saved)
                MessageBox.Show(err);
        }

        /// <summary>
        /// Кнопка «Удалить»: удаляет выбранную запись после подтверждения.
        /// </summary>
        /// <param name="sender">Кнопка</param>
        /// <param name="e">Данные события</param>
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выбери запись в таблице");
                return;
            }

            if (MessageBox.Show("Точно удалить?", "Удаление", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                if (DeleteRequested != null)
                    DeleteRequested(id);
            }
        }

        /// <summary>
        /// Сообщает, если выбранная запись уже удалена.
        /// </summary>
        public void ShowDeleteResult(bool deleted)
        {
            if (!deleted)
                MessageBox.Show("Записи уже нет");
        }

        /// <summary>
        /// Кнопка «Найти»: показывает записи с нужной причиной смерти.
        /// </summary>
        /// <param name="sender">Кнопка</param>
        /// <param name="e">Данные события</param>
        private void button5_Click(object sender, EventArgs e)
        {
            if (SearchRequested != null)
                SearchRequested(textBox6.Text);
        }

        /// <summary>
        /// Выводит найденные записи в таблицу.
        /// </summary>
        public void ShowSearch(List<RecordDto> list)
        {
            ShowRecords(list);
            if (list.Count == 0)
                MessageBox.Show("Ничего не найдено");
        }

        /// <summary>
        /// Кнопка «Показать все»: сбрасывает поиск.
        /// </summary>
        /// <param name="sender">Кнопка</param>
        /// <param name="e">Данные события</param>
        private void button6_Click(object sender, EventArgs e)
        {
            textBox6.Text = "";
            LoadRecords();
        }

        /// <summary>
        /// Кнопка «Камеры»: показывает занятые и свободные камеры.
        /// </summary>
        /// <param name="sender">Кнопка</param>
        /// <param name="e">Данные события</param>
        private void button7_Click(object sender, EventArgs e)
        {
            if (CellsRequested != null)
                CellsRequested();
        }

        /// <summary>
        /// Показывает количество и номера камер.
        /// </summary>
        public void ShowCells(List<int> busy, List<int> free, int cells)
        {
            label8.Text = "Занято: " + busy.Count + " (" + string.Join(", ", busy) + ")\nСвободно: " + free.Count + " (" + string.Join(", ", free) + ")";
        }
    }
}
