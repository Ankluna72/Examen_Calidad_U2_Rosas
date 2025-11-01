using TechTalk.SpecFlow;
using TransportLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Transport.Tests.Bdd.StepDefinitions
{
    [Binding]
    public class TransportCostStepDefinitions
    {
        private int _distance;
        private ITransport _transport;
        private double _cost;

        [Given(@"the distance is (.*) miles")]
        public void GivenTheDistanceIsMiles(int distance)
        {
            _distance = distance;
        }

        [When(@"I calculate the delivery cost for a truck")]
        public void WhenICalculateTheDeliveryCostForATruck()
        {
            _transport = new Truck();
            _cost = _transport.GetDeliveryCost(_distance);
        }

        [When(@"I calculate the delivery cost for a ship")]
        public void WhenICalculateTheDeliveryCostForAShip()
        {
            _transport = new Ship();
            _cost = _transport.GetDeliveryCost(_distance);
        }

        [When(@"I calculate the delivery cost for an airbus")]
        public void WhenICalculateTheDeliveryCostForAnAirbus()
        {
            _transport = new Airbus();
            _cost = _transport.GetDeliveryCost(_distance);
        }

        [Then(@"the delivery cost should be (.*)")]
        public void ThenTheDeliveryCostShouldBe(double cost)
        {
            Assert.AreEqual(cost, _cost);
        }
    }
}
