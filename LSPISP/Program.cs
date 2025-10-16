namespace LSPISP
{
    internal class Program
    {

        static void Main(string[] args)
        {

            Car car = new Car();

            car.Drive();

            Airplane airplane = new Airplane();

            airplane.Fly();

            airplane.Drive();

        }

    }

}