using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Form_filler.Models;

namespace Form_filler
{
    public partial class MainForm : Form
    {
        // Оголошуємо наші сервіси
        private readonly DatabaseManager _db;
        private readonly MorphologyService _morphologyService;
        private readonly IDocumentGenerator _docGenerator;

        // Шлях до папки, куди будуть зберігатися готові документи
        private readonly string _outputDirectory;

        public MainForm()
        {
            InitializeComponent();

            SQLitePCL.Batteries.Init();

            // Ініціалізуємо сервіси (Dependency Injection "вручну")
            _db = new DatabaseManager();
            _morphologyService = new MorphologyService();

            // Генератор документів потребує сервісу морфології для роботи
            _docGenerator = new WordDocumentGenerator(_morphologyService);

            // Встановлюємо папку "GeneratedDocs" поруч із .exe файлом програми
            _outputDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GeneratedDocs");

            // Прив'язуємо події до кнопок і завантаження форми
            this.Load += MainForm_Load;
            btnGenerate.Click += BtnGenerate_Click;
            btnOpenFolder.Click += BtnOpenFolder_Click;
            btnExit.Click += BtnExit_Click;
        }

        private async void MainForm_Load(object? sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Завантаження бази даних...";
                
                var peopleList = await _db.GetAllPersonsAsync();
                var templatesList = await _db.GetAllTemplatesAsync();

                // Асинхронно завантажуємо список осіб з бази даних
                cmbPeople.DataSource = peopleList;
                cmbPeople.DisplayMember = "FullName";

                // Асинхронно завантажуємо список шаблонів документів
                cmbTemplates.DataSource = templatesList;
                cmbTemplates.DisplayMember = "TemplateName";

                // Оновлюємо таблицю історії згенерованих документів
                await UpdateHistoryGridAsync();

                lblStatus.Text = "Готово до роботи";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка БД: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Помилка підключення";
            }
        }

        // Обробка натискання на головну кнопку "Згенерувати"
        private async void BtnGenerate_Click(object? sender, EventArgs e)
        {
            // Отримуємо обрані об'єкти з ComboBox-ів
            var selectedPerson = cmbPeople.SelectedItem as Person;
            var selectedTemplate = cmbTemplates.SelectedItem as Template;

            if (selectedPerson == null || selectedTemplate == null)
            {
                MessageBox.Show("Будь ласка, оберіть особу та шаблон.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                lblStatus.Text = "Створення документа...";
                btnGenerate.Enabled = false; // Вимикаємо кнопку, щоб не натиснули двічі

                // 1. Генеруємо Word-файл
                string savedFilePath = await _docGenerator.GenerateDocumentAsync(selectedPerson, selectedTemplate, _outputDirectory);

                // 2. Створюємо запис для історії
                var historyRecord = new GeneratedDocument
                {
                    PersonID = selectedPerson.PersonID,
                    TemplateID = selectedTemplate.TemplateID,
                    GeneratedFilePath = savedFilePath
                };

                // 3. Зберігаємо історію в базу даних
                await _db.SaveDocumentRecordAsync(historyRecord);

                await UpdateHistoryGridAsync(); // Оновлюємо таблицю на екрані!

                lblStatus.Text = "Документ успішно створено!";
                MessageBox.Show($"Документ збережено:\n{savedFilePath}", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при створенні документа:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Сталася помилка";
            }
            finally
            {
                btnGenerate.Enabled = true; // Вмикаємо кнопку назад
            }
        }

        private async Task UpdateHistoryGridAsync()
        {
            // Отримуємо красиві дані з бази
            var history = await _db.GetHistoryAsync();

            // Прив'язуємо їх до DataGridView
            dgvHistory.DataSource = null; // Очищаємо старі дані
            dgvHistory.DataSource = history; // Заливаємо нові

            // Налаштовуємо заголовки колонок
            if (dgvHistory.Columns["DocumentID"] != null)
                dgvHistory.Columns["DocumentID"].HeaderText = "ID";

            if (dgvHistory.Columns["PersonName"] != null)
                dgvHistory.Columns["PersonName"].HeaderText = "Особа";

            if (dgvHistory.Columns["TemplateName"] != null)
                dgvHistory.Columns["TemplateName"].HeaderText = "Шаблон";

            if (dgvHistory.Columns["CreationDate"] != null)
                dgvHistory.Columns["CreationDate"].HeaderText = "Дата створення";

            if (dgvHistory.Columns["FilePath"] != null)
            {
                dgvHistory.Columns["FilePath"].HeaderText = "Шлях до файлу";
                dgvHistory.Columns["FilePath"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        // Обробка кнопки "Відкрити папку"
        private void BtnOpenFolder_Click(object? sender, EventArgs e)
        {
            if (Directory.Exists(_outputDirectory))
            {
                // Відкриває Провідник Windows у потрібній папці
                Process.Start("explorer.exe", _outputDirectory);
            }
            else
            {
                MessageBox.Show("Папка ще не створена. Згенеруйте хоча б один документ.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Обробка кнопки "Вихід"
        private void BtnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}