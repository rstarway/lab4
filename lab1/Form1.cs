using Shared;

namespace lab1
{
    /// <summary>
    /// Главное окно: таблица записей, поиск и камеры.
    /// </summary>
    public partial class Form1 : Form, IView
    {
        /// <inheritdoc/>
        public event Action RecordsRequested;
        /// <inheritdoc/>
        public event Action<int> DeleteRequested;
        /// <inheritdoc/>
        public event Action<string> SearchRequested;
        /// <inheritdoc/>
        public event Action CellsRequested;
        /// <summary>Запрашивает открытие карточки. Ноль означает создание новой записи.</summary>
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

        /// <summary>Сообщает, что запись исчезла, и запрашивает обновление таблицы.</summary>
        public void ShowMissingRecord()
        {
            MessageBox.Show(this, "Записи уже нет");
            LoadRecords();
        }

        /// <inheritdoc/>
        public void ShowRecords(List<RecordDto> list)
        {
            dataGridView1.Rows.Clear();
            foreach (RecordDto r in list)
            {
                dataGridView1.Rows.Add(r.ID, r.Name, r.Age, r.Date.ToShortDateString(), r.Cause, r.Cell);
            }
        }

        /// <summary>
        /// Кнопка «Добавить»: запрашивает открытие пустой карточки.
        /// </summary>
        /// <param name="sender">Кнопка</param>
        /// <param name="e">Данные события</param>
        private void button1_Click(object sender, EventArgs e)
        {
            RecordRequested?.Invoke(0);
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

        /// <inheritdoc/>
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

        /// <inheritdoc/>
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

        /// <inheritdoc/>
        public void ShowCells(List<int> busy, List<int> free, int cells)
        {
            label8.Text = "Занято: " + busy.Count + " (" + string.Join(", ", busy) + ")\nСвободно: " + free.Count + " (" + string.Join(", ", free) + ")";
        }
    }
}
