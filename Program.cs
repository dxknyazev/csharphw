using System;

namespace CarsApp
{
    public enum CarType
    {
        Tesla,
        BMW,
        Toyota,
        Audi,
        Unknown
    }

    public interface ICar
    {
        string Brand { get; }
        int SeatsCount { get; }
        string OnBoardSystem { get; }
        string GetDescription();
    }

    public interface IElectric
    {
        int BatteryCapacity { get; }
        void Charge();
    }

    public interface IMechanical
    {
        string FuelType { get; }
        void Refuel();
    }

    public interface IAutomatical
    {
        string TransmissionType { get; }
    }

    public interface IManualTransmission
    {
        string TransmissionType { get; }
    }

    public abstract class ACar : ICar
    {
        public string Brand { get; protected set; }
        public int SeatsCount { get; protected set; }
        public string OnBoardSystem { get; protected set; }

        protected ACar(string brand, int seatsCount, string onBoardSystem)
        {
            Brand = brand;
            SeatsCount = seatsCount;
            OnBoardSystem = onBoardSystem;
        }

        public abstract string GetDescription();
    }

    public abstract class ElectricCar : ACar, IElectric, IAutomatical
    {
        public int BatteryCapacity { get; protected set; }
        public string TransmissionType => "автоматической коробкой передач";

        protected ElectricCar(string brand, int seatsCount, string onBoardSystem, int batteryCapacity)
            : base(brand, seatsCount, onBoardSystem)
        {
            BatteryCapacity = batteryCapacity;
        }

        public void Charge()
        {
            Console.WriteLine($"{Brand} заряжается.");
        }

        public override string GetDescription()
        {
            return $"{Brand}: electrical car with {TransmissionType}, {SeatsCount} местами, {OnBoardSystem} на борту";
        }
    }

    public abstract class MechanicalCar : ACar, IMechanical
    {
        public string FuelType { get; protected set; }

        protected MechanicalCar(string brand, int seatsCount, string onBoardSystem, string fuelType)
            : base(brand, seatsCount, onBoardSystem)
        {
            FuelType = fuelType;
        }

        public void Refuel()
        {
            Console.WriteLine($"{Brand} заправляется топливом: {FuelType}");
        }
    }

    public abstract class AutomaticMechanicalCar : MechanicalCar, IAutomatical
    {
        public string TransmissionType => "автоматической коробкой передач";

        protected AutomaticMechanicalCar(string brand, int seatsCount, string onBoardSystem, string fuelType)
            : base(brand, seatsCount, onBoardSystem, fuelType)
        {
        }

        public override string GetDescription()
        {
            return $"{Brand}: mechanical car with {TransmissionType}, {SeatsCount} местами, топливо: {FuelType}, {OnBoardSystem} на борту";
        }
    }

    public abstract class ManualMechanicalCar : MechanicalCar, IManualTransmission
    {
        public string TransmissionType => "механической коробкой передач";

        protected ManualMechanicalCar(string brand, int seatsCount, string onBoardSystem, string fuelType)
            : base(brand, seatsCount, onBoardSystem, fuelType)
        {
        }

        public override string GetDescription()
        {
            return $"{Brand}: mechanical car with {TransmissionType}, {SeatsCount} местами, топливо: {FuelType}, {OnBoardSystem} на борту";
        }
    }

    public class TeslaCar : ElectricCar
    {
        public TeslaCar() : base("Tesla", 5, "Android", 100)
        {
        }
    }

    public class BMWCar : AutomaticMechanicalCar
    {
        public BMWCar() : base("BMW", 5, "iDrive", "бензин")
        {
        }
    }

    public class ToyotaCar : ManualMechanicalCar
    {
        public ToyotaCar() : base("Toyota", 5, "Toyota Multimedia", "бензин")
        {
        }
    }

    public class AudiCar : AutomaticMechanicalCar
    {
        public AudiCar() : base("Audi", 5, "MMI", "дизель")
        {
        }
    }

    public static class CarFactory
    {
        public static ICar CreateCar(CarType carType)
        {
            switch (carType)
            {
                case CarType.Tesla:
                    return new TeslaCar();
                case CarType.BMW:
                    return new BMWCar();
                case CarType.Toyota:
                    return new ToyotaCar();
                case CarType.Audi:
                    return new AudiCar();
                default:
                    throw new ArgumentException("Неизвестный тип автомобиля");
            }
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Введите марку автомобиля или done для остановки ввода: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Пустой ввод. Попробуйте еще раз.");
                    continue;
                }

                if (input.Trim().ToLower() == "done")
                {
                    Console.WriteLine("Программа завершена.");
                    break;
                }

                CarType carType = ParseCarType(input);

                if (carType == CarType.Unknown)
                {
                    Console.WriteLine("Такой марки нет в программе.");
                    continue;
                }

                ICar car = CarFactory.CreateCar(carType);
                Console.WriteLine(car.GetDescription());
            }
        }

        public static CarType ParseCarType(string input)
        {
            switch (input.Trim().ToLower())
            {
                case "tesla":
                    return CarType.Tesla;
                case "bmw":
                    return CarType.BMW;
                case "toyota":
                    return CarType.Toyota;
                case "audi":
                    return CarType.Audi;
                default:
                    return CarType.Unknown;
            }
        }
    }
}
