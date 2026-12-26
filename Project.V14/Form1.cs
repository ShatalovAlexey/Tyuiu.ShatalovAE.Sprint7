using Tyuiu.ShatalovAE.Sprint7.Project.V14.Lib;
using System.Linq;
namespace Project.V14
{
    public partial class Form1 : Form
    {
        readonly List<Route> routes = new List<Route>();
        public Form1()
        {
            InitializeComponent();
            SetupCommands();
            dataGridViewRoutes_SAE.Columns.Add("columnRouteNumber_SAE", "Номер маршрута");
            dataGridViewRoutes_SAE.Columns.Add("columnTransportType_SAE", "Вид транспорта");
            dataGridViewRoutes_SAE.Columns.Add("columnTravelTime_SAE", "Время пути, мин");

            var route = new Route();
            route.Number = "22А";
            route.TransportType = "Автобус";
            route.TravelMinutes = 28;
            routes.Add(route);

            RefreshRoutes();
        }
        void RefreshRoutes()
        {
            dataGridViewRoutes_SAE.Rows.Clear();
            string search = textBoxSearch_SAE.Text.Trim();
            string filter = textBoxFilter_SAE.Text.Trim();
            foreach (Route item in routes)
            {
                if (!item.Number.Contains(search, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (!item.TransportType.Contains(filter, StringComparison.OrdinalIgnoreCase))
                    continue;
                int rowIndex = dataGridViewRoutes_SAE.Rows.Add(
                    item.Number, item.TransportType, item.TravelMinutes);
                dataGridViewRoutes_SAE.Rows[rowIndex].Tag = item;
            }
            panelStats_SAE.Invalidate();
        }
        void SetupCommands()
        {
            Text = "Справочник городских маршрутов";

            var mainMenu_SAE = new MenuStrip { Name = "mainMenu_SAE" };
            var fileMenu_SAE = new ToolStripMenuItem("Файл") { Name = "fileMenu_SAE" };
            var openMenuItem_SAE = new ToolStripMenuItem("Открыть CSV") { Name = "openMenuItem_SAE" };
            var saveMenuItem_SAE = new ToolStripMenuItem("Сохранить CSV") { Name = "saveMenuItem_SAE" };
            openMenuItem_SAE.Click += (_, _) => OpenCsv();
            saveMenuItem_SAE.Click += (_, _) => SaveCsv();
            fileMenu_SAE.DropDownItems.Add(openMenuItem_SAE);
            fileMenu_SAE.DropDownItems.Add(saveMenuItem_SAE);

            var helpMenu_SAE = new ToolStripMenuItem("Справка") { Name = "helpMenu_SAE" };
            var guideMenuItem_SAE = new ToolStripMenuItem("Как пользоваться") { Name = "guideMenuItem_SAE" };
            var aboutMenuItem_SAE = new ToolStripMenuItem("О программе") { Name = "aboutMenuItem_SAE" };
            guideMenuItem_SAE.Click += (_, _) => MessageBox.Show(
                "Введи номер, вид транспорта и минуты. Нажми «Добавить».\n"
                + "Для правки выбери строку, заполни поля и нажми «Изменить».\n"
                + "Поиск и фильтр меняют только вид таблицы. Для сортировки нажми на заголовок столбца.\n"
                + "Сохранение и открытие CSV находятся в меню «Файл».", "Как пользоваться");
            aboutMenuItem_SAE.Click += (_, _) => MessageBox.Show(
                "Справочник городских маршрутов\nСпринт 7, вариант 14\nАвтор: Шаталов А. Е.", "О программе");
            helpMenu_SAE.DropDownItems.Add(guideMenuItem_SAE);
            helpMenu_SAE.DropDownItems.Add(aboutMenuItem_SAE);
            mainMenu_SAE.Items.Add(fileMenu_SAE);
            mainMenu_SAE.Items.Add(helpMenu_SAE);

            var toolbar_SAE = new ToolStrip { Name = "toolbar_SAE", ShowItemToolTips = true };
            var openToolButton_SAE = new ToolStripButton("Открыть")
            { Name = "openToolButton_SAE", ToolTipText = "Загрузить маршруты из CSV" };
            var saveToolButton_SAE = new ToolStripButton("Сохранить")
            { Name = "saveToolButton_SAE", ToolTipText = "Записать все маршруты в CSV" };
            openToolButton_SAE.Click += (_, _) => OpenCsv();
            saveToolButton_SAE.Click += (_, _) => SaveCsv();
            toolbar_SAE.Items.Add(openToolButton_SAE);
            toolbar_SAE.Items.Add(saveToolButton_SAE);

            Controls.Add(toolbar_SAE);
            Controls.Add(mainMenu_SAE);
            MainMenuStrip = mainMenu_SAE;
            toolbar_SAE.SendToBack();
            mainMenu_SAE.SendToBack();

            components ??= new System.ComponentModel.Container();
            var tips = new ToolTip(components);
            tips.SetToolTip(textBoxNumber_SAE, "Номер маршрута, например 22A");
            tips.SetToolTip(textBoxTransportType_SAE, "Например: автобус или трамвай");
            tips.SetToolTip(textBoxTravelMinutes_SAE, "Целое число минут больше нуля");
            tips.SetToolTip(textBoxSearch_SAE, "Поиск по номеру маршрута");
            tips.SetToolTip(textBoxFilter_SAE, "Показать маршруты выбранного вида транспорта");
            tips.SetToolTip(buttonAddRoute_SAE, "Добавить маршрут из полей ввода");
            tips.SetToolTip(buttonEditRoute_SAE, "Заменить данные выбранного маршрута");
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBoxTransportType_SAE_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxTravelMinutes_SAE_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonAddRoute_SAE_Click(object sender, EventArgs e)
        {
            string number = textBoxNumber_SAE.Text.Trim();
            string transportType = textBoxTransportType_SAE.Text.Trim();

            if (number == "" || transportType == "")
            {
                MessageBox.Show("Введи номер маршрута и вид транспорта.");
                return;
            }

            if (!int.TryParse(textBoxTravelMinutes_SAE.Text, out int minutes) || minutes <= 0)
            {
                MessageBox.Show("Время пути должно быть целым числом больше нуля.");
                return;
            }

            var route = new Route();
            route.Number = number;
            route.TransportType = transportType;
            route.TravelMinutes = minutes;
            routes.Add(route);
            RefreshRoutes();
        }

        private void buttonEditRoute_SAE_Click(object sender, EventArgs e)
        {
            string number = textBoxNumber_SAE.Text.Trim();
            string transportType = textBoxTransportType_SAE.Text.Trim();

            if (number == "" || transportType == "")
            {
                MessageBox.Show("Введи номер маршрута и вид транспорта.");
                return;
            }

            if (!int.TryParse(textBoxTravelMinutes_SAE.Text, out int minutes) || minutes <= 0)
            {
                MessageBox.Show("Время пути должно быть целым числом больше нуля.");
                return;
            }
            var route = dataGridViewRoutes_SAE.CurrentRow?.Tag as Route;
            if (route == null)
            {
                MessageBox.Show("Выбери маршрут в таблице.");
                return;
            }

            route.Number = number;
            route.TransportType = transportType;
            route.TravelMinutes = minutes;
            RefreshRoutes();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveCsv();
        }
        private void SaveCsv()
        {
            using var dialog = new SaveFileDialog();
            dialog.Filter = "CSV-файлы (*.csv)|*.csv";
            dialog.FileName = "routes.csv";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                RouteCsv.Save(dialog.FileName, routes);
                MessageBox.Show("Маршруты сохранены.");
            }
            catch (System.IO.IOException)
            {
                MessageBox.Show("Не удалось записать файл. Проверь, не открыт ли он в другой программе.");
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Нет доступа к файлу. Выбери другую папку.");
            }
        }

        private void buttonOpenCsv_SAE_Click(object sender, EventArgs e)
        {
            OpenCsv();
        }
        private void OpenCsv()
        {
            using var dialog = new OpenFileDialog();
            dialog.Filter = "CSV-файлы (*.csv)|*.csv";
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var loaded = RouteCsv.Load(dialog.FileName);
                routes.Clear();
                routes.AddRange(loaded);
                RefreshRoutes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть CSV: " + ex.Message);
            }
        }

        private void textBoxSearch_SAE_TextChanged(object sender, EventArgs e)
        {
            RefreshRoutes();
        }

        private void textBoxFilter_SAE_TextChanged(object sender, EventArgs e)
        {
            RefreshRoutes();
        }

        private void panelStats_SAE_Paint(object sender, PaintEventArgs e)
        {
            var shown = new List<Route>();
            foreach (DataGridViewRow row in dataGridViewRoutes_SAE.Rows)
            {
                if (row.Tag is Route route)
                    shown.Add(route);
            }

            if (shown.Count == 0)
            {
                e.Graphics.DrawString("Нет маршрутов", Font, System.Drawing.Brushes.Black, 8, 8);
                return;
            }

            string stats = $"Маршрутов: {shown.Count} | Всего: {shown.Sum(r => (long)r.TravelMinutes)} мин | "
                + $"Среднее: {shown.Average(r => r.TravelMinutes):0.#} | "
                + $"Мин: {shown.Min(r => r.TravelMinutes)} | Макс: {shown.Max(r => r.TravelMinutes)}";
            e.Graphics.DrawString(stats, Font, System.Drawing.Brushes.Black, 8, 8);
            e.Graphics.DrawString("Маршруты по видам транспорта (до 5 видов)", Font, System.Drawing.Brushes.Black, 8, 26);

            var groups = shown.GroupBy(r => r.TransportType)
                              .OrderByDescending(g => g.Count()).Take(5).ToList();
            int maxCount = groups[0].Count();
            int y = 45;
            foreach (var group in groups)
            {
                int count = group.Count();
                int width = (int)(Math.Max(0, panelStats_SAE.ClientSize.Width - 200)
                                  * (double)count / maxCount);
                e.Graphics.DrawString($"{group.Key}: {count}", Font, System.Drawing.Brushes.Black, 8, y);
                e.Graphics.FillRectangle(System.Drawing.Brushes.SteelBlue, 170, y + 2, width, 13);
                y += 20;
            }
        }
    }
}
