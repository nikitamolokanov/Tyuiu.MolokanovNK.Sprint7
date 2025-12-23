using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


using Tyuiu.MolokanovNK.Sprint7.V1.Lib;
using static Tyuiu.MolokanovNK.Sprint7.V1.Lib.DataService;

namespace Tyuiu.MolokanovNK.Sprint7.V1
{
    public partial class FormMain_MNK : Form
    {
        public FormMain_MNK()
        {
            InitializeComponent();
            openFileDialog_MNK.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialog_MNK.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
        }

        static string openFilePath;
        DataService.CarService_MNK ds = new DataService.CarService_MNK(); // ← короче

        public static DataService.Data_MNK[] LoadFromFileData(string filepath)
        {
            if (!File.Exists(filepath))
                return new DataService.Data_MNK[0];

            string[] lines = File.ReadAllLines(filepath);
            int rows = lines.Length;

            DataService.Data_MNK[] arrayValues = new DataService.Data_MNK[rows];

            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');
                if (line_r.Length >= 4)
                {
                    arrayValues[r] = new DataService.Data_MNK();
                    arrayValues[r].Number = line_r[0];
                    arrayValues[r].Brand = line_r[1];

                    if (int.TryParse(line_r[2], out int power))
                        arrayValues[r].Power = power;
                    else
                        arrayValues[r].Power = 0;

                    arrayValues[r].Color = line_r[3];
                }
            }

            return arrayValues;
        }

        private void buttonOpenFile_MNK_Click(object sender, EventArgs e)
        {
            openFileDialog_MNK.ShowDialog();
            openFilePath = openFileDialog_MNK.FileName;

            if (!string.IsNullOrEmpty(openFilePath))
            {
                DataService.Data_MNK[] arrayValues = LoadFromFileData(openFilePath);

                dataGridViewCars_MNK.ColumnCount = 4;
                dataGridViewCars_MNK.RowCount = arrayValues.Length;

                dataGridViewCars_MNK.Columns[0].HeaderText = "Номер";
                dataGridViewCars_MNK.Columns[1].HeaderText = "Марка";
                dataGridViewCars_MNK.Columns[2].HeaderText = "Мощность";
                dataGridViewCars_MNK.Columns[3].HeaderText = "Цвет";

                for (int i = 0; i < 4; i++)
                {
                    dataGridViewCars_MNK.Columns[i].Width = 100;
                }

                for (int r = 0; r < arrayValues.Length; r++)
                {
                    if (arrayValues[r] != null)
                    {
                        dataGridViewCars_MNK.Rows[r].Cells[0].Value = arrayValues[r].Number;
                        dataGridViewCars_MNK.Rows[r].Cells[1].Value = arrayValues[r].Brand;
                        dataGridViewCars_MNK.Rows[r].Cells[2].Value = arrayValues[r].Power;
                        dataGridViewCars_MNK.Rows[r].Cells[3].Value = arrayValues[r].Color;
                    }
                }

                // Сохраняем в сервис
                var carsList = new System.Collections.Generic.List<DataService.Data_MNK>(arrayValues);
                ds.Save(carsList);

                // Обновляем статистику
                UpdateStatistics();

                buttonSave_MNK.Enabled = true;
                buttonAdd_MNK.Enabled = true;
                buttonDelete_MNK.Enabled = true;

                toolStripStatusLabel_MNK.Text = $"Загружено {arrayValues.Length} записей";
            }
        }

        private void UpdateStatistics()
        {
            var stats = ds.GetPowerStats();

            labelCount_MNK.Text = $"Количество: {stats.count}";
            labelAvgPower_MNK.Text = $"Средняя: {stats.avgPower:F1}";
            labelMinPower_MNK.Text = $"Мин: {stats.minPower}";
            labelMaxPower_MNK.Text = $"Макс: {stats.maxPower}";
            labelTotalPower_MNK.Text = $"Общая: {stats.totalPower}";
        }

        private void buttonSave_MNK_Click(object sender, EventArgs e)
        {
            saveFileDialog_MNK.FileName = "OutPutFileTask7.csv";
            saveFileDialog_MNK.InitialDirectory = Directory.GetCurrentDirectory();
            saveFileDialog_MNK.ShowDialog();

            string path = saveFileDialog_MNK.FileName;

            if (!string.IsNullOrEmpty(path))
            {
                FileInfo fileInfo = new FileInfo(path);
                bool fileExists = fileInfo.Exists;

                if (fileExists)
                {
                    File.Delete(path);
                }

                int rows = dataGridViewCars_MNK.Rows.Count;
                int colums = dataGridViewCars_MNK.Columns.Count;

                string str = "";

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < colums; j++)
                    {
                        if (j != colums - 1)
                        {
                            str = str + dataGridViewCars_MNK.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str = str + dataGridViewCars_MNK.Rows[i].Cells[j].Value;
                        }
                    }
                    File.AppendAllText(path, str + Environment.NewLine);
                    str = "";
                }

                toolStripStatusLabel_MNK.Text = $"Сохранено в {Path.GetFileName(path)}";
            }
        }

        private void buttonAdd_MNK_Click(object sender, EventArgs e)
        {
            var cars = ds.GetAll();

            Random random = new Random();

            // Списки возможных значений
            string[] brands = { "Toyota", "BMW", "Mercedes", "Audi", "Honda", "Ford", "Chevrolet", "Volkswagen", "Hyundai", "Kia" };
            string[] colors = { "Красный", "Синий", "Зеленый", "Черный", "Белый", "Серый", "Желтый", "Серебристый" };

            // Генерируем случайный номер (буквы и цифры)
            string randomNumber = GenerateRandomNumber(random);
            string randomBrand = brands[random.Next(brands.Length)];
            int randomPower = random.Next(80, 300); // Мощность от 80 до 300 л.с.
            string randomColor = colors[random.Next(colors.Length)];

            cars.Add(new DataService.Data_MNK
            {
                Number = randomNumber,
                Brand = randomBrand,
                Power = randomPower,
                Color = randomColor
            });

            ds.Save(cars);

            // Обновляем таблицу
            buttonOpenFile_MNK_Click(sender, e);

            toolStripStatusLabel_MNK.Text = $"Добавлен автомобиль: {randomNumber} - {randomBrand}";
        }

        // Метод для генерации случайного номера
        private string GenerateRandomNumber(Random random)
        {
            // Формат: буква-цифры-буквы (пример: A123BC)
            char letter1 = (char)('A' + random.Next(26)); // Первая буква
            char letter2 = (char)('A' + random.Next(26)); // Последняя буква
            char letter3 = (char)('A' + random.Next(26)); // Еще буква

            int digits = random.Next(100, 1000); // Три цифры

            return $"{letter1}{digits:000}{letter2}{letter3}";
        }

        private void buttonDelete_MNK_Click(object sender, EventArgs e)
        {
            if (dataGridViewCars_MNK.SelectedRows.Count > 0)
            {
                int index = dataGridViewCars_MNK.SelectedRows[0].Index;
                var cars = ds.GetAll();

                if (index < cars.Count)
                {
                    cars.RemoveAt(index);
                    ds.Save(cars);

                    // Обновляем таблицу
                    buttonOpenFile_MNK_Click(sender, e);

                    toolStripStatusLabel_MNK.Text = "Автомобиль удален";
                }
            }
        }

        private void buttonSearch_MNK_Click(object sender, EventArgs e)
        {
            string searchText = textBoxSearch_MNK.Text;
            if (string.IsNullOrWhiteSpace(searchText))
                return;

            var cars = ds.GetAll();
            dataGridViewCars_MNK.Rows.Clear();

            foreach (var car in cars)
            {
                if (car.Number.Contains(searchText) ||
                    car.Brand.Contains(searchText) ||
                    car.Color.Contains(searchText) ||
                    car.Power.ToString().Contains(searchText))
                {
                    dataGridViewCars_MNK.Rows.Add(car.Number, car.Brand, car.Power, car.Color);
                }
            }

            toolStripStatusLabel_MNK.Text = $"Поиск выполнен";
        }

        private void buttonEdit_MNK_Click(object sender, EventArgs e)
        {
            if (dataGridViewCars_MNK.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку");
                return;
            }

            int rowIndex = dataGridViewCars_MNK.CurrentRow.Index;
            var cars = ds.GetAll();

            if (rowIndex >= cars.Count) return;

            var car = cars[rowIndex];

            // Редактируем прямо в таблице
            dataGridViewCars_MNK.ReadOnly = false;
            dataGridViewCars_MNK.BeginEdit(true);

            // Ждем завершения редактирования
            MessageBox.Show("Измените значения прямо в таблице и нажмите Enter",
                           "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 1. Метод для отображения автомобилей в таблице
        private void DisplayCars_MNK()
        {
            var cars = ds.GetAll();

            // Очищаем таблицу
            dataGridViewCars_MNK.Rows.Clear();

            // Заполняем таблицу
            foreach (var car in cars)
            {
                dataGridViewCars_MNK.Rows.Add(car.Number, car.Brand, car.Power, car.Color);
            }

            // Настраиваем заголовки столбцов
            if (dataGridViewCars_MNK.Columns.Count == 4)
            {
                dataGridViewCars_MNK.Columns[0].HeaderText = "Номер";
                dataGridViewCars_MNK.Columns[1].HeaderText = "Марка";
                dataGridViewCars_MNK.Columns[2].HeaderText = "Мощность";
                dataGridViewCars_MNK.Columns[3].HeaderText = "Цвет";
            }
        }

        // 2. Метод для обновления статистики
        private void UpdateStatistics_MNK()
        {
            var stats = ds.GetPowerStats();


            if (statusStrip_MNK != null)
            {
                statusStrip_MNK.Text = $"Всего: {stats.count} машин | " +
                                      $"Средняя мощность: {stats.avgPower:F1} л.с. | " +
                                      $"Мин: {stats.minPower} | Макс: {stats.maxPower}";
            }

            // Или можно вывести в текстовое поле
            if (panelStats_MNK != null)
            {
                panelStats_MNK.Text = $"Количество автомобилей: {stats.count}\r\n" +
                                       $"Средняя мощность: {stats.avgPower:F1} л.с.\r\n" +
                                       $"Минимальная мощность: {stats.minPower} л.с.\r\n" +
                                       $"Максимальная мощность: {stats.maxPower} л.с.\r\n" +
                                       $"Суммарная мощность: {stats.totalPower} л.с.";
            }
        }

        // 3. Метод для обновления фильтра марок
        private void UpdateBrandFilter_MNK()
        {
            var cars = ds.GetAll();
            var brands = cars.Select(c => c.Brand).Distinct().ToList();

            // ComboBox для фильтрации
            if (comboBoxFilter_MNK != null)
            {
                comboBoxFilter_MNK.Items.Clear();
                comboBoxFilter_MNK.Items.Add("Все марки");

                foreach (var brand in brands)
                {
                    comboBoxFilter_MNK.Items.Add(brand);
                }

                comboBoxFilter_MNK.SelectedIndex = 0;
            }


        }

        // 4. Метод для обновления статуса
        private void UpdateStatus_MNK(string message)
        {
            if (toolStripStatusLabel_MNK != null)
            {
                toolStripStatusLabel_MNK.Text = message;
            }


            if (statusStrip_MNK != null)
            {
                statusStrip_MNK.Text = message;
            }

            // Выводим также в консоль для отладки
            Console.WriteLine(message);
        }

        private void dataGridViewCars_MNK_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var cars = ds.GetAll();
                if (e.RowIndex < cars.Count)
                {
                    var car = cars[e.RowIndex];
                    var updatedCar = new DataService.Data_MNK
                    {
                        Number = dataGridViewCars_MNK.Rows[e.RowIndex].Cells[0].Value?.ToString() ?? "",
                        Brand = dataGridViewCars_MNK.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "",
                        Power = int.TryParse(dataGridViewCars_MNK.Rows[e.RowIndex].Cells[2].Value?.ToString(), out int p) ? p : 0,
                        Color = dataGridViewCars_MNK.Rows[e.RowIndex].Cells[3].Value?.ToString() ?? ""
                    };

                    ds.Edit(car.Number, updatedCar);
                    ds.Save();
                }
            }
        }





        private void buttonDoneFilter_MNK_Click(object sender, EventArgs e)
        {
            var allCars = ds.GetAll();
            var result = allCars.ToList(); // Начинаем со всех

            // Фильтр по марке (если выбрана в ComboBox)
            if (comboBoxFilter_MNK != null && comboBoxFilter_MNK.SelectedIndex > 0)
            {
                string brand = comboBoxFilter_MNK.Text;
                result = result.Where(c => c.Brand == brand).ToList();
            }

            // Фильтр по номеру (если введен в TextBox)
            if (textBoxSearch_MNK != null && !string.IsNullOrWhiteSpace(textBoxSearch_MNK.Text))
            {
                string number = textBoxSearch_MNK.Text;
                result = result.Where(c => c.Number.Contains(number)).ToList();
            }

            // Отображаем результат
            dataGridViewCars_MNK.Rows.Clear();
            foreach (var car in result)
            {
                dataGridViewCars_MNK.Rows.Add(car.Number, car.Brand, car.Power, car.Color);
            }

            toolStripStatusLabel_MNK.Text = $"Найдено {result.Count} автомобилей";
        }

        // Проверяем, есть ли элементы фильтрации на форме
        private bool CheckFilterControlsExist()
        {
            // Ищем TextBox для поиска
            bool hasSearchBox = textBoxSearch_MNK != null;

            // Ищем ComboBox для фильтрации
            bool hasComboBox = comboBoxFilter_MNK != null;



            return hasSearchBox || hasComboBox;
        }

        // Отображение отфильтрованных данных
        private void DisplayFilteredCars(List<DataService.Data_MNK> cars, int totalCount)
        {
            // Очищаем таблицу
            dataGridViewCars_MNK.Rows.Clear();

            // Заполняем данными
            foreach (var car in cars)
            {
                dataGridViewCars_MNK.Rows.Add(car.Number, car.Brand, car.Power, car.Color);
            }

            // Обновляем статистику
            UpdateFilterStatistics(cars, totalCount);
        }

        // Обновление статистики фильтрации
        private void UpdateFilterStatistics(List<DataService.Data_MNK> cars, int totalCount)
        {
            // Количество найденных
            int foundCount = cars.Count;

            // Процент найденных
            double percentage = totalCount > 0 ? (foundCount * 100.0) / totalCount : 0;

            // Показываем в статусе
            toolStripStatusLabel_MNK.Text = $"Найдено: {foundCount} из {totalCount} ({percentage:F1}%)";

            // Если ничего не найдено
            if (foundCount == 0 && totalCount > 0)
            {
                MessageBox.Show("По заданным критериям ничего не найдено.",
                               "Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Обновляем основную статистику (если есть элементы)
            if (labelCount_MNK != null)
            {
                labelCount_MNK.Text = $"Количество: {foundCount}";

                // Рассчитываем остальную статистику только если есть данные
                if (foundCount > 0)
                {
                    int avgPower = (int)cars.Average(c => c.Power);
                    int minPower = cars.Min(c => c.Power);
                    int maxPower = cars.Max(c => c.Power);
                    int totalPower = cars.Sum(c => c.Power);

                    if (labelAvgPower_MNK != null)
                        labelAvgPower_MNK.Text = $"Средняя: {avgPower}";
                    if (labelMinPower_MNK != null)
                        labelMinPower_MNK.Text = $"Мин: {minPower}";
                    if (labelMaxPower_MNK != null)
                        labelMaxPower_MNK.Text = $"Макс: {maxPower}";
                    if (labelTotalPower_MNK != null)
                        labelTotalPower_MNK.Text = $"Общая: {totalPower}";
                }
            }
        }


        private void buttonDoneFilter_MNK_Click_Simple(object sender, EventArgs e)
        {


            // Проверяем поле поиска
            if (textBoxSearch_MNK == null || string.IsNullOrWhiteSpace(textBoxSearch_MNK.Text))
            {
                MessageBox.Show("Введите текст для поиска", "Внимание",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string searchText = textBoxSearch_MNK.Text.Trim();
            var allCars = ds.GetAll();

            // Ищем во всех полях
            var foundCars = allCars.Where(car =>
                car.Number.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                car.Brand.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                car.Color.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                car.Power.ToString().Contains(searchText)
            ).ToList();

            // Отображаем результат
            dataGridViewCars_MNK.Rows.Clear();
            foreach (var car in foundCars)
            {
                dataGridViewCars_MNK.Rows.Add(car.Number, car.Brand, car.Power, car.Color);
            }

            // Статус
            toolStripStatusLabel_MNK.Text = $"Найдено {foundCars.Count} автомобилей по запросу '{searchText}'";

            if (foundCars.Count == 0)
            {
                MessageBox.Show($"По запросу '{searchText}' ничего не найдено",
                               "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DisplayFilteredCars(List<Data_MNK> cars)
        {
            // Очищаем таблицу
            dataGridViewCars_MNK.Rows.Clear();

            // Заполняем отфильтрованными данными
            foreach (var car in cars)
            {
                dataGridViewCars_MNK.Rows.Add(car.Number, car.Brand, car.Power, car.Color);
            }
        }

        private void UpdateFilterStats(int totalCount, int filteredCount)
        {
            //  процент найденных
            double percentage = totalCount > 0 ? (filteredCount * 100.0) / totalCount : 0;


            if (labelFilter_MNK != null)
            {
                labelFilter_MNK.Text = $"Найдено: {filteredCount} ({percentage:F1}%)";
            }
        }

        private void buttonSort_MNK_Click(object sender, EventArgs e)
        {
            if (comboBoxSort_MNK?.SelectedIndex < 0) return;

            var cars = ds.GetAll();
            var sortedCars = comboBoxSort_MNK.Text switch
            {
                "По номеру (А-Я)" => cars.OrderBy(c => c.Number).ToList(),
                "По номеру (Я-А)" => cars.OrderByDescending(c => c.Number).ToList(),
                "По марке (А-Я)" => cars.OrderBy(c => c.Brand).ToList(),
                "По марке (Я-А)" => cars.OrderByDescending(c => c.Brand).ToList(),
                "По мощности (↑)" => cars.OrderBy(c => c.Power).ToList(),
                "По мощности (↓)" => cars.OrderByDescending(c => c.Power).ToList(),
                "По цвету (А-Я)" => cars.OrderBy(c => c.Color).ToList(),
                "По цвету (Я-А)" => cars.OrderByDescending(c => c.Color).ToList(),
                _ => cars
            };

            dataGridViewCars_MNK.Rows.Clear();
            foreach (var car in sortedCars)
                dataGridViewCars_MNK.Rows.Add(car.Number, car.Brand, car.Power, car.Color);

            toolStripStatusLabel_MNK.Text = $"Отсортировано: {comboBoxSort_MNK.Text}";
        }

        private void buttonGuide_MNK_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_MNK.ToolTipTitle = "О программе";
        }

        private void buttonHelp_MNK_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_MNK.ToolTipTitle = "Справка";
        }
        private void buttonOpenFile_MNK_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_MNK.ToolTipTitle = "Открыть CSV файл";
        }

        private void buttonSave_MNK_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_MNK.ToolTipTitle = "Сохранить в CSV";
        }

        private void buttonAdd_MNK_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_MNK.ToolTipTitle = "Добавить автомобиль";
        }

        private void buttonDelete_MNK_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_MNK.ToolTipTitle = "Удалить выбранный";
        }

        private void buttonSearch_MNK_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_MNK.ToolTipTitle = "Поиск по всем полям";
        }
        private void buttonEdit_MNK_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_MNK.ToolTipTitle = "Редактирование";

        }
        private void buttonChart_MNK_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_MNK.ToolTipTitle = "Заполнить график";
        }



        private void FormMain_MNK_Load(object sender, EventArgs e)
        {
            // Инициализация при загрузке формы
            buttonSave_MNK.Enabled = false;
            buttonAdd_MNK.Enabled = false;
            buttonDelete_MNK.Enabled = false;
        }



        private void comboBoxFilter_MNK_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ApplyBrandFilter()
        {
            string selectedBrand = comboBoxFilter_MNK.Text;
            var cars = ds.GetAll();

            var filteredCars = cars
                .Where(c => c.Brand.Equals(selectedBrand, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Обновляем таблицу
            dataGridViewCars_MNK.Rows.Clear();
            foreach (var car in filteredCars)
            {
                dataGridViewCars_MNK.Rows.Add(car.Number, car.Brand, car.Power, car.Color);
            }

            toolStripStatusLabel_MNK.Text = $"Показано {filteredCars.Count} автомобилей марки {selectedBrand}";
        }

        private void ShowAllCars()
        {
            var cars = ds.GetAll();
            dataGridViewCars_MNK.Rows.Clear();

            foreach (var car in cars)
            {
                dataGridViewCars_MNK.Rows.Add(car.Number, car.Brand, car.Power, car.Color);
            }

            toolStripStatusLabel_MNK.Text = $"Показаны все {cars.Count} автомобилей";
        }

        private void labelFilter_MNK_Click(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel_MNK_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewCars_MNK_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void statusStrip_MNK_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }



        private void panelStats_MNK_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonHelp_MNK_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void buttonGuide_MNK_Click(object sender, EventArgs e)
        {
            FormGuide formGuide = new FormGuide();
            formGuide.ShowDialog();
        }



        private void buttonChart_MNK_Click(object sender, EventArgs e)
        {
            var cars = ds.GetAll();

            if (cars.Count == 0)
            {
                MessageBox.Show("Нет данных");
                return;
            }

            // Очищаем график
            chartStats_MNK.Series.Clear();

            // Столбцы по маркам (сколько машин каждой марки)
            chartStats_MNK.Series.Add("Количество по маркам");

            // Группируем по маркам
            var brandGroups = cars
                .GroupBy(c => c.Brand)
                .Select(g => new { Brand = g.Key, Count = g.Count() })
                .ToList();

            foreach (var group in brandGroups)
            {
                chartStats_MNK.Series["Количество по маркам"].Points.AddY(group.Count);

                // Подписываем маркой
                int lastIndex = chartStats_MNK.Series["Количество по маркам"].Points.Count - 1;
                chartStats_MNK.Series["Количество по маркам"].Points[lastIndex].AxisLabel = group.Brand;
            }

            // МАКСИМАЛЬНАЯ мощность по маркам
            chartStats_MNK.Series.Add("Максимальная мощность");

            foreach (var group in brandGroups)
            {
                var carsOfBrand = cars.Where(c => c.Brand == group.Brand).ToList();
                int maxPower = carsOfBrand.Max(c => c.Power); // ← ВОТ ОНА!

                chartStats_MNK.Series["Максимальная мощность"].Points.AddY(maxPower);
            }

            toolStripStatusLabel_MNK.Text = $"График построен. Марок: {brandGroups.Count}";
        }

       

       
    }
}

       
    

