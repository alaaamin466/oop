/*
     Copying a struct and a class

    a) Struct:
    A struct is a value type. When we copy a struct variable
    into another variable, a separate copy is created.
    Modifying the copy does not affect the original variable.

     Class:
    A class is a reference type. When we copy a class variable,
    both variables refer to the same object.
    Changing the object's data through one variable affects
    what the other variable shows.


     Encapsulation

    a) Three problems:
    1. Fields are public, so anyone can modify them directly.
    2. Invalid values can be assigned to Weight and DeliveryFee.
    3. There is no validation to protect the data.

    b) Solution:
    Use private fields and public properties to control access
    to data and validate values before assigning them.
    This protects the internal data and maintains valid values.
*/

using System;

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return BuildingNumber + " " + Street + ", " + City;
    }
}

public struct Shipment
{
    private string _trackingCode;
    private string _description;
    private double _weight;
    private decimal _deliveryFee;

    public DeliveryAddress Destination { get; set; }

    public string TrackingCode
    {
        get { return _trackingCode; }
    }

    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _description = value;
            }
        }
    }

    public double Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
            {
                _weight = value;
            }
        }
    }

    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
            {
                _deliveryFee = value;
            }
        }
    }

    public double EstimatedCost
    {
        get { return (double)DeliveryFee + (Weight * 5); }
    }

    public Shipment(string trackingCode)
    {
        _trackingCode = string.IsNullOrWhiteSpace(trackingCode)
            ? "Unknown" : trackingCode;

        _description = "Unknown";
        _weight = 1;
        _deliveryFee = 50;

        Destination = new DeliveryAddress("Unknown", "Unknown", 0);
    }

    public Shipment(string trackingCode, string description,
        double weight, decimal deliveryFee,
        DeliveryAddress destination)
    {
        _trackingCode = string.IsNullOrWhiteSpace(trackingCode)
            ? "Unknown" : trackingCode;

        _description = "Unknown";
        _weight = 1;
        _deliveryFee = 50;

        Destination = destination;

        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }

    public void PrintShipment()
    {
        Console.WriteLine("Tracking code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight + " kg");
        Console.WriteLine("Delivery fee: " + DeliveryFee + " EGP");
        Console.WriteLine("Destination: " +
            Destination.GetFullAddress());
        Console.WriteLine("Estimated cost: " +
            EstimatedCost + " EGP");
    }
}

public struct DeliveryCenter
{
    private Shipment[] shipments;

    public DeliveryCenter()
    {
        shipments = new Shipment[10];
    }

    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i].TrackingCode == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
}

class Program
{
    static void Main()
    {
        DeliveryCenter center = new DeliveryCenter();

        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine("Enter shipment " + i + " data");

            Console.Write("Tracking code: ");
            string trackingCode = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(trackingCode))
            {
                Console.Write("Enter a valid tracking code: ");
                trackingCode = Console.ReadLine();
            }

            Console.Write("Description: ");
            string description = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(description))
            {
                Console.Write("Enter a valid description: ");
                description = Console.ReadLine();
            }

            double weight;

            Console.Write("Weight: ");
            while (!double.TryParse(Console.ReadLine(), out weight)
                || weight <= 0)
            {
                Console.Write("Enter a valid weight: ");
            }

            decimal deliveryFee;

            Console.Write("Delivery fee: ");
            while (!decimal.TryParse(Console.ReadLine(), out deliveryFee)
                || deliveryFee <= 0)
            {
                Console.Write("Enter a valid delivery fee: ");
            }

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            int buildingNumber;

            Console.Write("Building number: ");
            while (!int.TryParse(Console.ReadLine(), out buildingNumber))
            {
                Console.Write("Enter a valid building number: ");
            }

            DeliveryAddress address =
                new DeliveryAddress(city, street, buildingNumber);

            Shipment shipment = new Shipment(
                trackingCode,
                description,
                weight,
                deliveryFee,
                address
            );

            if (center.AddShipment(shipment))
            {
                Console.WriteLine("\nShipment added successfully.");
                shipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Delivery center is full.");
            }

            Console.WriteLine();
        }

        Console.WriteLine("--- Struct copy test ---");

        DeliveryAddress original =
            new DeliveryAddress("Cairo", "Tahrir Street", 15);

        DeliveryAddress copy = original;

        copy.Street = "Makram Ebeid Street";
        copy.BuildingNumber = 20;

        Console.WriteLine("Original address: " +
            original.GetFullAddress());

        Console.WriteLine("Copied address: " +
            copy.GetFullAddress());
    }
}