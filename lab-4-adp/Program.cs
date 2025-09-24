using lab_4_adp;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Выберите транспорт:");
Console.WriteLine("1 - Автомобиль");
Console.WriteLine("2 - Мотоцикл");
Console.WriteLine("3 - Самолёт");
Console.WriteLine("4 - Велосипед");

string choice = Console.ReadLine();

Console.Write("Введите модель: ");
string model = Console.ReadLine();

Console.Write("Введите скорость (км/ч): ");
int speed = int.Parse(Console.ReadLine());

TransportFactory factory = choice switch
{
    "1" => new CarFactory(),
    "2" => new MotorcycleFactory(),
    "3" => new PlaneFactory(),
    "4" => new BicycleFactory(),
    _ => null
};

if (factory == null)
{
    Console.WriteLine("Ошибка: выбран неверный транспорт.");
    return;
}

ITransport transport = factory.CreateTransport(model, speed);
transport.Move();
transport.FuelUp();