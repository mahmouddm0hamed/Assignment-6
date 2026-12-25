
#region Part 01

// Question 1:
// a) What is the difference between a class and a struct?
// - A class is a reference type stored on the heap (copied by reference), supports inheritance, and can be null.
// - A struct is a value type usually stored on the stack (copied by value), does not support inheritance, and is meant for small, lightweight data objects.

// b) Why are classes more suitable than structs for large applications?
// - Classes avoid expensive copying of large data because only a reference is passed around.
// - They support full OOP features like inheritance and polymorphism, making large systems easier to organize, extend, and maintain.

// Question 2:
// a) Parent class: Shipment
// b) Child class: ExpressShipment
// c) Members inherited by ExpressShipment: TrackingCode (and any other public/protected members defined in Shipment)
// d) Why is inheritance better than duplicating the same code in multiple classes?
// - It promotes code reuse, reduces duplication, keeps the code easier to maintain (changes are made in one place), and allows polymorphism.

#endregion
DeliveryCenter center = new DeliveryCenter();
Console.WriteLine("Enter Delivery Center Name:");
center.CenterName = Console.ReadLine();



Console.WriteLine("Standard Shipment Data : ");

Console.Write("Enter Tracking Code: ");
string trackingCode = Console.ReadLine();


Console.Write("Enter Description: ");
string description = Console.ReadLine() ?? string.Empty;

Console.Write("Enter Weight (KG): ");
decimal weight = Convert.ToDecimal( Console.ReadLine());

Console.Write("Enter Delivery Fee: ");
decimal deliveryFee = Convert.ToDecimal(Console.ReadLine());

Console.Write("Enter City: ");
string city = Console.ReadLine() ?? string.Empty;

Console.Write("Enter Street: ");
string street = Console.ReadLine() ?? string.Empty;

Console.Write("Enter Building Number: ");
int buildingNumber = Convert.ToInt32(Console.ReadLine());
DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, buildingNumber);
StandardShipment Standard = new StandardShipment(trackingCode, description, weight, deliveryFee, deliveryAddress);







Console.WriteLine("Express Shipment Data : ");

Console.Write("Enter Tracking Code: ");
 trackingCode = Console.ReadLine();


Console.Write("Enter Description: ");
 description = Console.ReadLine() ?? string.Empty;

Console.Write("Enter Weight (KG): ");
 weight = Convert.ToDecimal(Console.ReadLine());

Console.Write("Enter Delivery Fee: ");
deliveryFee = Convert.ToDecimal(Console.ReadLine());


Console.Write("Enter Extra Fee: ");
decimal extraFee = Convert.ToDecimal(Console.ReadLine()); 





Console.Write("Enter City: ");
 city = Console.ReadLine() ?? string.Empty;

Console.Write("Enter Street: ");
 street = Console.ReadLine() ?? string.Empty;

Console.Write("Enter Building Number: ");
 buildingNumber = Convert.ToInt32(Console.ReadLine());
DeliveryAddress deliveryAddress2 = new DeliveryAddress(city, street, buildingNumber);
ExpressShipment Express = new ExpressShipment(trackingCode, description, weight, deliveryFee, deliveryAddress2,extraFee);







Console.WriteLine("International Shipment Data : ");

Console.Write("Enter Tracking Code: ");
trackingCode = Console.ReadLine();


Console.Write("Enter Description: ");
description = Console.ReadLine() ?? string.Empty;

Console.Write("Enter Weight (KG): ");
weight = Convert.ToDecimal(Console.ReadLine());

Console.Write("Enter Delivery Fee: ");
deliveryFee = Convert.ToDecimal(Console.ReadLine());


Console.Write("Enter Custom Fee: ");
decimal customFee = Convert.ToDecimal(Console.ReadLine());

Console.Write("Enter Destination Country: ");

string destinationCountry =Console.ReadLine() ?? string.Empty;



Console.Write("Enter City: ");
city = Console.ReadLine() ?? string.Empty;

Console.Write("Enter Street: ");
street = Console.ReadLine() ?? string.Empty;

Console.Write("Enter Building Number: ");
buildingNumber = Convert.ToInt32(Console.ReadLine());
DeliveryAddress deliveryAddress3 = new DeliveryAddress(city, street, buildingNumber);
InternationalShipment International = new InternationalShipment(trackingCode, description, weight, deliveryFee, deliveryAddress3, destinationCountry, customFee);





if (center.AddShipment(Standard)) Console.WriteLine("Shipment Added Successfully.");
if (center.AddShipment(Express)) Console.WriteLine("Shipment Added Successfully.");
if (center.AddShipment(International)) Console.WriteLine("Shipment Added Successfully.");


Console.WriteLine($"\nDelivery Center: {center.CenterName}");
center.PrintAllShipments();


Console.Write("\nEnter Tracking Code to Search: ");
string searchCode = Console.ReadLine() ?? string.Empty;
Shipment? found = center[searchCode];
Console.WriteLine(found != null
    ? $"Found: {found.TrackingCode} - {found.Description} - Cost: {found.EstimatedCost} EGP"
    : "Shipment not found.");



    Console.Write("\nEnter Tracking Code to Remove: ");
string removeCode = Console.ReadLine() ?? string.Empty;
Console.WriteLine(center.RemoveShipment(removeCode)
    ? "Shipment Removed Successfully."
    : "Shipment not found.");

Console.WriteLine("\nRemaining Shipments:");
for (int i = 1; i <= 20; i++)
{
    if (center[i] != null)
        Console.WriteLine($"Tracking Code: {center[i]!.TrackingCode}");
}





























public struct DeliveryAddress
{
    public string city, street;
    public int buildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        this.city = city;
        this.street = street;
        this.buildingNumber = buildingNumber;
    }
    public string GetFullAddress()
    {
        return $"{buildingNumber} {street}, {city}";
    }


}
public class Shipment
{

    private DeliveryAddress destination;
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;
    public Shipment() { }
    public Shipment(string trackingCode, string description, decimal weight,
                  decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public Shipment(string trackingCode)
    : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 1))
    {
    }


    public DeliveryAddress Destination
    {
        set
        {
            destination = value;
        }
        get => destination;

    }


    public string TrackingCode
    {
        get => trackingCode;

        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                trackingCode = value;
            }


        }
    }
    public string Description
    {
        get => description;

        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }

    }
    public decimal Weight
    {
        get => weight;
        set
        {
            if (value > 0)
            {
                weight = value;

            }
        }
    }

    public decimal DeliveryFee
    {
        get => deliveryFee;
        private set
        {
            if (value > 0)
            {
                deliveryFee = value;

            }
        }
    }
    public virtual decimal EstimatedCost
    {

        get
        {
            return DeliveryFee + (decimal)(Weight * 5);
        }
    }
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }

    }
    public virtual void PrintShipment()
    {
        Console.WriteLine($"TrackingCode: {TrackingCode} , Weight : {weight}Kg , Description: {Description} , Destination: {Destination.GetFullAddress()} , DeliveryFee: {DeliveryFee}EGP , EstimatedCost: {EstimatedCost} EGP");
    }

}
class DeliveryCenter
{

    private Shipment?[] shipments = new Shipment[21];
    public string CenterName { get => field; set { field = value; } }
    public Shipment? this[int index]
    {
        get
        {

            if (index <= 0 || index >= shipments.Length)
            {

                return null;
            }
            return shipments[index];

        }
        set
        {
            if (index >= 1 && index < shipments.Length)
                shipments[index] = value;
        }
    }
    public Shipment? this[string trackingCode]
    {


        get
        {

            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null && shipment.TrackingCode == trackingCode)
                    return shipment;
            }

            return null;
        }
    }


    public bool AddShipment(Shipment shipment)
    {



        for (int i = 1; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }
        return false;


    }

    public bool RemoveShipment(string trackingcode)
    {
        for(int i =1; i <= 20; i++)
        {
            if (shipments[i] != null&&trackingcode.Equals(shipments[i].TrackingCode))
            {
                shipments[i] = null;
 return true;
            }
               
            

        }
        return false;

    }
   public void PrintAllShipments()
    {
        for (int i = 1; i <= 20; i++)
        {

            if (shipments[i] != null)
            {

               shipments[i].PrintShipment();
            }
        }

    }








}
public class StandardShipment  : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight,
               decimal deliveryFee, DeliveryAddress destination)
        : base( trackingCode,  description,  weight,
                deliveryFee,  destination)
    {
    }
    public StandardShipment() { }






}
public class ExpressShipment : Shipment
{
    public decimal ExtraFee
    {
        get => field;
        set
        {
            if (value < 0)
            {
                Console.WriteLine("enter a valid value");
                field = 0;
            }
            else
            {
                field = value;
            }
        }
    }
   public ExpressShipment() { }
    public ExpressShipment(string trackingCode, string description, decimal weight,
               decimal deliveryFee, DeliveryAddress destination, decimal extraFee )
        : base(trackingCode, description, weight,
                deliveryFee, destination)
    {        ExtraFee = extraFee;

    }

     
    public override decimal EstimatedCost
    {

        get
        {
            return DeliveryFee + (decimal)(Weight * 5)+ExtraFee;
        }
    }
    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine($"ExtraFee: {ExtraFee} EGP");
    }



}

public class InternationalShipment : Shipment {
    public InternationalShipment() { }
    public string DestinationCountry
{
    get => field;
    set
    {
        if ( !string.IsNullOrWhiteSpace(value))
        {

            field = value;

        }
        else throw new ArgumentException("Destination country cannot be null, empty, or whitespace.", nameof(value));

        }
}
public decimal CustomsFee
{
    get => field;
    set
    {
        if (value >= 0)
        {
            field = value;
        }
        else throw new ArgumentOutOfRangeException(nameof(value), "Customs fee must be >= 0.");


        }
}
    
    public InternationalShipment (string trackingCode, string description, decimal weight,
               decimal deliveryFee, DeliveryAddress destination,string destinationCountry, decimal customsFee)
    :base(trackingCode, description, weight,
                deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }
    


    public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;
    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine($"DestinationCountry: {DestinationCountry} , CustomsFee: {CustomsFee} EGP");
    }


}