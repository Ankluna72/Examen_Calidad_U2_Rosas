Feature: Transport Cost

Scenario: Calculate delivery cost for truck
    Given the distance is 100 miles
    When I calculate the delivery cost for a truck
    Then the delivery cost should be 100.00

Scenario: Calculate delivery cost for ship
    Given the distance is 100 miles
    When I calculate the delivery cost for a ship
    Then the delivery cost should be 50.00

Scenario: Calculate delivery cost for airbus
    Given the distance is 100 miles
    When I calculate the delivery cost for an airbus
    Then the delivery cost should be 300.00
