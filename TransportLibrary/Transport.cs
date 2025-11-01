
namespace TransportLibrary
{
    public interface ITransport
    {
        double GetDeliveryCost(int distance);
    }

    public class Airbus : ITransport
    {
        public double GetDeliveryCost(int distance)
        {
            if (distance < 0)
                throw new ArgumentException("Distance cannot be negative.");
            // Cost per mile for a airbus might be $3.00
            return 3.00 * distance;
        }
    }

    public class Truck : ITransport
    {
        public double GetDeliveryCost(int distance)
        {
            if (distance < 0)
                throw new ArgumentException("Distance cannot be negative.");
            // Cost per mile for a truck might be $1.00
            return 1.00 * distance;
        }
    }

    public class Ship : ITransport
    {
        public double GetDeliveryCost(int distance)
        {
            if (distance < 0)
                throw new ArgumentException("Distance cannot be negative.");
            // Cost per mile for a ship might be $0.50
            return 0.50 * distance;
        }
    }

    public abstract class TransportFactory
    {
        public abstract ITransport CreateTransport();
    }

    public class TruckFactory : TransportFactory
    {
        public override ITransport CreateTransport()
        {
            return new Truck();
        }
    }

    public class ShipFactory : TransportFactory
    {
        public override ITransport CreateTransport()
        {
            return new Ship();
        }
    }

    public class AirbusFactory : TransportFactory
    {
        public override ITransport CreateTransport()
        {
            return new Airbus();
        }
    }
}
