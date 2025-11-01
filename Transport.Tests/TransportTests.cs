using TransportLibrary;

namespace Transport.Tests
{
    [TestClass]
    public class TransportTests
    {        

        [TestMethod]
        public void Truck_GetDeliveryCost_ReturnsCorrectCost()
        {
            // Arrange
            var truck = new Truck();
            int distance = 100;
            double expectedCost = 100.00;

            // Act
            double actualCost = truck.GetDeliveryCost(distance);

            // Assert
            Assert.AreEqual(expectedCost, actualCost);
        }

        [TestMethod]
        public void Ship_GetDeliveryCost_ReturnsCorrectCost()
        {
            // Arrange
            var ship = new Ship();
            int distance = 100;
            double expectedCost = 50.00;

            // Act
            double actualCost = ship.GetDeliveryCost(distance);

            // Assert
            Assert.AreEqual(expectedCost, actualCost);
        }

        [TestMethod]
        public void Airbus_GetDeliveryCost_ReturnsCorrectCost()
        {
            // Arrange
            var airbus = new Airbus();
            int distance = 100;
            double expectedCost = 300.00;

            // Act
            double actualCost = airbus.GetDeliveryCost(distance);

            // Assert
            Assert.AreEqual(expectedCost, actualCost);
        }

        [TestMethod]
        public void TruckFactory_CreateTransport_ReturnsTruck()
        {
            // Arrange
            var truckFactory = new TruckFactory();

            // Act
            var transport = truckFactory.CreateTransport();

            // Assert
            Assert.IsInstanceOfType(transport, typeof(Truck));
        }

        [TestMethod]
        public void ShipFactory_CreateTransport_ReturnsShip()
        {
            // Arrange
            var shipFactory = new ShipFactory();

            // Act
            var transport = shipFactory.CreateTransport();

            // Assert
            Assert.IsInstanceOfType(transport, typeof(Ship));
        }

        [TestMethod]
        public void AirbusFactory_CreateTransport_ReturnsAirbus()
        {
            // Arrange
            var airbusFactory = new AirbusFactory();

            // Act
            var transport = airbusFactory.CreateTransport();

            // Assert
            Assert.IsInstanceOfType(transport, typeof(Airbus));
        }
    }
}
