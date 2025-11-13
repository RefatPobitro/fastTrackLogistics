using System;

namespace FastTrackLogistics
{
    
    public class Package
    {
        
        private string identifier;
        private string description;
        private double weight;
        private double charge;
        private double distance;
        private double cost;
        private DateTime date;

        
        public string Identifier
        {
            get { return identifier; }
            set { identifier = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public double Weight
        {
            get { return weight; }
            set { weight = value; }
        }

        public double Charge
        {
            get { return charge; }
            set { charge = value; }
        }

        public double Distance
        {
            get { return distance; }
            set { distance = value; }
        }

        public double Cost
        {
            get { return cost; }
            set { cost = value; }
        }

        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }

        
        public Package()
        {
            Console.WriteLine("Package default constructor called.");
        }

        public Package(string id, string desc, double weight, double charge, double distance)
        {
            Identifier = id;
            Description = desc;
            Weight = weight;
            Charge = charge;
            Distance = distance;
            Date = DateTime.Now;
        }

        
        public virtual void CalculateCost()
        {
            Cost = Weight * Charge;
        }

        
        public void DisplayDetails()
        {
            Console.WriteLine("\n--- Package Details ---");
            Console.WriteLine($"ID: {Identifier}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} kg");
            Console.WriteLine($"Charge per kg: {Charge} tk");
            Console.WriteLine($"Distance: {Distance} km");
            Console.WriteLine($"Total Cost: {Cost} tk");
            Console.WriteLine($"Date: {Date}");
        }
    }

    
    public class RegularPackage : Package
    {
        public RegularPackage(string id, string desc, double weight, double distance = 0)
            : base(id, desc, weight, 80, distance)
        { }

        public override void CalculateCost()
        {
            if (Distance == 0)
            {
               
                Cost = Weight * Charge;
            }
            else
            {
                
                double distanceCharge = (Distance > 500) ? Distance * 2 : Distance * 1.5;
                Cost = (Weight * Charge) + distanceCharge;
            }
        }
    }

    
    public class FastDeliveryPackage : Package
    {
        public FastDeliveryPackage(string id, string desc, double weight, double distance = 0)
            : base(id, desc, weight, 120, distance)
        { }

        public override void CalculateCost()
        {
            if (Distance == 0)
            {
                
                Cost = Weight * Charge;
            }
            else
            {
              
                double distanceCharge = (Distance > 500) ? Distance * 2 : Distance * 1.5;
                Cost = (Weight * Charge) + distanceCharge;
            }
        }
    }

    
    class Program
    {
        static void Main(string[] args)
        {
            
            RegularPackage pkg1 = new RegularPackage("R001", "Books", 10);
            pkg1.CalculateCost();
            pkg1.DisplayDetails();

            
            FastDeliveryPackage pkg2 = new FastDeliveryPackage("F001", "Electronics", 5, 600);
            pkg2.CalculateCost();
            pkg2.DisplayDetails();

            Console.ReadLine();
        }
    }
}
