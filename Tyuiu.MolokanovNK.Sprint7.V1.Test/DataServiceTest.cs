using Tyuiu.MolokanovNK.Sprint7.V1.Lib;
using static Tyuiu.MolokanovNK.Sprint7.V1.Lib.DataService;

namespace Tyuiu.MolokanovNK.Sprint7.V1.Test
{
    [TestClass]
    public class ShortTests_MNK
    {
        [TestMethod]
        public void Test1()
        {
            var s = new DataService.CarService_MNK();
            var cars = new List<DataService.Data_MNK>
        {
            new DataService.Data_MNK() { Number = "A1", Brand = "Toyota" }
        } ;

            s.Save(cars);
            s.Load();
            Assert.AreEqual(2, s.GetAll().Count);
            File.Delete("cars.csv");
        }


        [TestMethod]
        public void Test2()
        {

            // 1. Создаем сервис
            var service = new DataService.CarService_MNK();

            // 2. Создаем список отдельно
            var carsList = new List<DataService.Data_MNK>();

            // 3. Создаем первую машину
            var car1 = new DataService.Data_MNK();
            car1.Number = "A123AA";
            car1.Brand = "Toyota";
            car1.Power = 100;
            car1.Color = "Red";

            // 4. Создаем вторую машину
            var car2 = new DataService.Data_MNK();
            car2.Number = "B456BB";
            car2.Brand = "BMW";
            car2.Power = 200;
            car2.Color = "Black";

            // 5. Добавляем машины в список
            carsList.Add(car1);
            carsList.Add(car2);

            // 6. Добавляем машины в сервис через Add()
            foreach (var car in carsList)
            {
                service.Add(car);
            }

            // 7. Сохраняем
            service.Save();  // БЕЗ параметров!

            // 8. Создаем НОВЫЙ сервис для чистого теста
            var service2 = new DataService.CarService_MNK();

            // 9. Загружаем и проверяем
            service2.Load();
            var stats = service2.GetPowerStats();

            // Средняя мощность = (100 + 200) / 2 = 150
            Assert.AreEqual(150, stats.avgPower);

            // 10. Очищаем
            File.Delete("cars.csv");
        }
    }
}
