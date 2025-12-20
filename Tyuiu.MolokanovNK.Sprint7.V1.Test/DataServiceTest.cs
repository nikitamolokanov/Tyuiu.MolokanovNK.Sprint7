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
        };

            s.Save(cars);
            s.Load();
            Assert.AreEqual(1, s.GetAll().Count);
            File.Delete("cars.csv");
        }

        [TestMethod]
        public void Test2()
        {
            var s = new DataService.CarService_MNK();
            s.Save(new List<DataService.Data_MNK>
        {
            new DataService.Data_MNK() { Power = 100 },
            new DataService.Data_MNK() { Power = 200 }
        });

            s.Load();
            var stats = s.GetPowerStats();
            Assert.AreEqual(150, stats.avgPower);
            File.Delete("cars.csv");
        }

        [TestCleanup]
        public void Clean()
        {
            if (File.Exists("cars.csv"))
                File.Delete("cars.csv");
        }
    }
}
