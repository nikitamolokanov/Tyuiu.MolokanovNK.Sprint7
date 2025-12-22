

namespace Tyuiu.MolokanovNK.Sprint7.V1.Lib
{
    public class DataService
    {
        public class Data_MNK
        {
            // Добавляем конструктор для инициализации свойств
            public Data_MNK()
            {
                Number = "";    // Инициализируем пустой строкой
                Brand = "";     // Инициализируем пустой строкой
                Color = "";     // Инициализируем пустой строкой
            }

            // Или можно сделать свойства nullable:
            // public string? Number { get; set; }
            // public string? Brand { get; set; }
            // public string? Color { get; set; }

            public string Number { get; set; }
            public string Brand { get; set; }
            public int Power { get; set; }
            public string Color { get; set; }
        }

        public class CarService_MNK
        {

            private List<Data_MNK> _cars = new();
            private readonly string _file = "cars.csv";

            // Загрузка данных из файла
            public int Load(Action<string> logMessage = null)
            {
                _cars.Clear();
                int loadedCount = 0;

                if (!File.Exists(_file))
                {
                    logMessage?.Invoke($"Файл {_file} не существует");
                    return 0;
                }

                try
                {
                    var lines = File.ReadAllLines(_file);
                    foreach (var line in lines)
                    {
                        var parts = line.Split(';');
                        if (parts.Length >= 4)
                        {
                            var car = new Data_MNK
                            {
                                Number = parts[0],
                                Brand = parts[1],
                                Power = int.TryParse(parts[2], out int power) ? power : 0,
                                Color = parts[3]
                            };
                            _cars.Add(car);
                            loadedCount++;
                        }
                    }
                    logMessage?.Invoke($"Загружено {loadedCount} записей об автомобилях");
                    return loadedCount;
                }
                catch (Exception ex)
                {
                    logMessage?.Invoke($"Ошибка при загрузке данных: {ex.Message}");
                    return 0;
                }
            }

            // Сохранение данных в файл
            public void Save()
            {
                try
                {
                    File.WriteAllLines(_file,
                        _cars.Select(c => $"{c.Number};{c.Brand};{c.Power};{c.Color}"));
                    Console.WriteLine($"Сохранено {_cars.Count} записей об автомобилях в {_file}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при сохранении данных: {ex.Message}");
                }
            }

            // Сохранение указанного списка 
            public void Save(List<Data_MNK> cars)
            {
                _cars = cars;
                Save();
            }

            // Добавление автомобиля
            public void Add(Data_MNK car)
            {
                _cars.Add(car);
                Console.WriteLine($"Добавлен автомобиль: {car.Number} - {car.Brand}");
            }

            // Получение всех автомобилей
            public List<Data_MNK> GetAll() => _cars;

            // Редактирование автомобиля
            public bool Edit(string number, Data_MNK updatedCar)
            {
                var car = _cars.FirstOrDefault(c => c.Number == number);
                if (car != null)
                {
                    car.Brand = updatedCar.Brand;
                    car.Power = updatedCar.Power;
                    car.Color = updatedCar.Color;
                    Console.WriteLine($"Отредактирован автомобиль: {number}");
                    return true;
                }
                return false;
            }

            // Удаление автомобиля
            public bool Delete(string number)
            {
                var car = _cars.FirstOrDefault(c => c.Number == number);
                if (car != null)
                {
                    _cars.Remove(car);
                    Console.WriteLine($"Удален автомобиль: {number}");
                    return true;
                }
                return false;
            }

            // Получение статистики по мощности
            public (int count, double avgPower, int minPower, int maxPower, int totalPower)
        GetPowerStats()
            {
                if (_cars.Count == 0)
                    return (0, 0, 0, 0, 0);

                int total = 0;
                int min = _cars[0].Power;
                int max = _cars[0].Power;

                foreach (var car in _cars)
                {
                    total += car.Power;
                    if (car.Power < min) min = car.Power;
                    if (car.Power > max) max = car.Power;
                }

                return (_cars.Count, (double)total / _cars.Count, min, max, total);
            }


            // Получение статистики по маркам
            public Dictionary<string, (int count, double avgPower)> GetBrandStats()
            {
                var result = new Dictionary<string, (int, double)>();

                foreach (var group in _cars.GroupBy(c => c.Brand))
                {
                    int totalPower = group.Sum(c => c.Power);
                    result[group.Key] = (group.Count(), (double)totalPower / group.Count());
                }

                return result;
            }

            // Получение данных для гистограммы мощности
            public Dictionary<string, int> GetPowerHistogram(int interval = 50)
            {
                var histogram = new Dictionary<string, int>();

                if (_cars.Count == 0)
                    return histogram;

                int minPower = _cars.Min(c => c.Power);
                int maxPower = _cars.Max(c => c.Power);

                // Создание диапазонов
                for (int start = minPower; start <= maxPower; start += interval)
                {
                    int end = start + interval - 1;
                    string range = $"{start}-{end}";
                    int count = _cars.Count(c => c.Power >= start && c.Power <= end);

                    if (count > 0)
                        histogram[range] = count;
                }

                return histogram;
            }

            // Получение данных для круговой диаграммы по цветам
            public Dictionary<string, int> GetColorDistribution()
            {
                return _cars
                    .GroupBy(c => c.Color)
                    .ToDictionary(g => g.Key, g => g.Count());
            }

            // Отображение всех автомобилей
            public void DisplayAllCars()
            {
                if (_cars.Count == 0)
                {
                    Console.WriteLine("Нет записей об автомобилях");
                    return;
                }

                Console.WriteLine($"{"Номер",-15} {"Марка",-15} {"Мощность",-10} {"Цвет",-10}");
                Console.WriteLine(new string('-', 50));

                foreach (var car in _cars)
                {
                    Console.WriteLine($"{car.Number,-15} {car.Brand,-15} {car.Power,-10} {car.Color,-10}");
                }
            }

            // Поиск автомобилей по критериям
            public List<Data_MNK> Search(string brand = null, int? minPower = null, int? maxPower = null, string color = null)
            {
                var query = _cars.AsEnumerable();

                if (!string.IsNullOrEmpty(brand))
                    query = query.Where(c => c.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase));

                if (minPower.HasValue)
                    query = query.Where(c => c.Power >= minPower.Value);

                if (maxPower.HasValue)
                    query = query.Where(c => c.Power <= maxPower.Value);

                if (!string.IsNullOrEmpty(color))
                    query = query.Where(c => c.Color.Equals(color, StringComparison.OrdinalIgnoreCase));

                return query.ToList();
            }

                // 1. СОРТИРОВКА ПО МОЩНОСТИ (от маленькой к большой)
            public List<Data_MNK> SortCarsByPowerSmallToBig()
            {
                // Берем все машины и сортируем по мощности
                List<Data_MNK> sortedList = new List<Data_MNK>();

                // Копируем все машины в новый список
                foreach (var car in _cars)
                {
                    sortedList.Add(car);
                }

                // Простая сортировка
                for (int i = 0; i < sortedList.Count - 1; i++)
                {
                    for (int j = 0; j < sortedList.Count - 1 - i; j++)
                    {
                        if (sortedList[j].Power > sortedList[j + 1].Power)
                        {
                            // Меняем местами
                            Data_MNK temp = sortedList[j];
                            sortedList[j] = sortedList[j + 1];
                            sortedList[j + 1] = temp;
                        }
                    }
                }

                return sortedList;
            }

            // 2. СОРТИРОВКА ПО МОЩНОСТИ 
            public List<Data_MNK> SortCarsByPowerBigToSmall()
            {
                List<Data_MNK> sortedList = new List<Data_MNK>();

                // Копируем
                foreach (var car in _cars)
                {
                    sortedList.Add(car);
                }

                // Сортировка наоборот
                for (int i = 0; i < sortedList.Count - 1; i++)
                {
                    for (int j = 0; j < sortedList.Count - 1 - i; j++)
                    {
                        if (sortedList[j].Power < sortedList[j + 1].Power) 
                        {
                            Data_MNK temp = sortedList[j];
                            sortedList[j] = sortedList[j + 1];
                            sortedList[j + 1] = temp;
                        }
                    }
                }

                return sortedList;
            }

            // 3. СОРТИРОВКА ПО НАЗВАНИЮ МАРКИ (А-Я)
            public List<Data_MNK> SortCarsByBrandAToZ()
            {
                List<Data_MNK> sortedList = new List<Data_MNK>();

                foreach (var car in _cars)
                {
                    sortedList.Add(car);
                }

                // Сравниваем названия марок как обычные слова
                for (int i = 0; i < sortedList.Count - 1; i++)
                {
                    for (int j = 0; j < sortedList.Count - 1 - i; j++)
                    {
                        // String.Compare сравнивает слова: если больше 0, значит первое слово "больше"
                        if (string.Compare(sortedList[j].Brand, sortedList[j + 1].Brand) > 0)
                        {
                            Data_MNK temp = sortedList[j];
                            sortedList[j] = sortedList[j + 1];
                            sortedList[j + 1] = temp;
                        }
                    }
                }

                return sortedList;
            }

            // 4. СОРТИРОВКА ПО НОМЕРУ (А-Я)
            public List<Data_MNK> SortCarsByNumber()
            {
                List<Data_MNK> sortedList = new List<Data_MNK>();

                foreach (var car in _cars)
                {
                    sortedList.Add(car);
                }

                for (int i = 0; i < sortedList.Count - 1; i++)
                {
                    for (int j = 0; j < sortedList.Count - 1 - i; j++)
                    {
                        if (string.Compare(sortedList[j].Number, sortedList[j + 1].Number) > 0)
                        {
                            Data_MNK temp = sortedList[j];
                            sortedList[j] = sortedList[j + 1];
                            sortedList[j + 1] = temp;
                        }
                    }
                }

                return sortedList;
            }
        }
        


    
    }
}
