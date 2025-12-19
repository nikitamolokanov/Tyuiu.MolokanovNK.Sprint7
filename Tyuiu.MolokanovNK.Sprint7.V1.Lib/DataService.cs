namespace Tyuiu.MolokanovNK.Sprint7.V1.Lib
{
    public class DataService
    {
        public class Data_MNK
        {
            public string Number { get; set; }
            public string Brand { get; set; }
            public int Power { get; set; }
            public string Color { get; set; }
        }

        public class Service_MNK
        {
            private List<Data_MNK> _cars = new();
            private readonly string _file = "cars.csv";

            public void Load()
            {
                if (!File.Exists(_file)) return;
                _cars = File.ReadLines(_file).Select(line => line.Split(';')).Select(parts => new Data_MNK
                {
                        Number = parts[0],
                        Brand = parts[1],
                        Power = int.Parse(parts[2]),
                        Color = parts[3]
                }       ).ToList();
            }

            public void Save() =>File.WriteAllLines(_file, _cars.Select(c => $"{c.Number};{c.Brand};{c.Power};{c.Color}"));

            public void Add(Data_MNK car) => _cars.Add(car);
            public List<Data_MNK> GetAll() => _cars;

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

            
            public Dictionary<string, (int count, double avgPower)> GetBrandStats()
            {
                var result = new Dictionary<string, (int, double)>();

                foreach (var group in _cars.GroupBy(c => c.Brand))
                {
                    int totalPower = 0;
                    int minPower = group.First().Power;
                    int maxPower = group.First().Power;

                    foreach (var car in group)
                    {
                        totalPower += car.Power;
                        if (car.Power < minPower) minPower = car.Power;
                        if (car.Power > maxPower) maxPower = car.Power;
                    }

                    result[group.Key] = (group.Count(), (double)totalPower / group.Count());
                }

                return result;
            }
        }
    }
}
