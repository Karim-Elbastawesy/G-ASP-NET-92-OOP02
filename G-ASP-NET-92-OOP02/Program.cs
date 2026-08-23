using System;

namespace G_ASP_NET_92_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01

            #region a)
            // Class:
            // A reference type. Variables store a reference to the object.
            //
            // Struct:
            // A value type. Variables store the actual value.
            #endregion

            #region b)
            // Classes are more suitable for large applications because they support
            // inheritance, reference sharing, and are better for larger objects
            // with more complex behavior.
            #endregion

            #endregion


            #region Question02

            // a) Shipment is the parent class.
            //
            // b) ExpressShipment is the child class.
            //
            // c) ExpressShipment inherits the public members of Shipment,
            //    such as TrackingCode and other accessible members.
            //
            // d) Inheritance allows us to reuse common code instead of
            //    writing the same code again in every class.

            #endregion


            #region Practical

            // --------------------------------
            // Create Delivery Center
            // --------------------------------

            Console.Write("Enter center name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);


            // --------------------------------
            // Standard Shipment
            // --------------------------------

            Console.WriteLine("\n===== Standard Shipment =====");

            Console.Write("Tracking Code: ");
            string standardTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string standardDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal standardWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal standardDeliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string standardCity = Console.ReadLine();

            Console.Write("Street: ");
            string standardStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int standardBuildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress standardAddress =
                new DeliveryAddress(
                    standardCity,
                    standardStreet,
                    standardBuildingNumber
                );

            StandardShipment standardShipment =
                new StandardShipment(
                    standardTrackingCode,
                    standardDescription,
                    standardWeight,
                    standardDeliveryFee,
                    standardAddress
                );

            center.AddShipment(standardShipment);


            // --------------------------------
            // Express Shipment
            // --------------------------------

            Console.WriteLine("\n===== Express Shipment =====");

            Console.Write("Tracking Code: ");
            string expressTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal expressWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal expressDeliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string expressCity = Console.ReadLine();

            Console.Write("Street: ");
            string expressStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int expressBuildingNumber = int.Parse(Console.ReadLine());

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress expressAddress =
                new DeliveryAddress(
                    expressCity,
                    expressStreet,
                    expressBuildingNumber
                );

            ExpressShipment expressShipment =
                new ExpressShipment(
                    expressTrackingCode,
                    expressDescription,
                    expressWeight,
                    expressDeliveryFee,
                    expressAddress,
                    extraFee
                );

            center.AddShipment(expressShipment);


            // --------------------------------
            // International Shipment
            // --------------------------------

            Console.WriteLine("\n===== International Shipment =====");

            Console.Write("Tracking Code: ");
            string internationalTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal internationalWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal internationalDeliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string internationalCity = Console.ReadLine();

            Console.Write("Street: ");
            string internationalStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int internationalBuildingNumber = int.Parse(Console.ReadLine());

            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress internationalAddress =
                new DeliveryAddress(
                    internationalCity,
                    internationalStreet,
                    internationalBuildingNumber
                );

            InternationalShipment internationalShipment =
                new InternationalShipment(
                    internationalTrackingCode,
                    internationalDescription,
                    internationalWeight,
                    internationalDeliveryFee,
                    internationalAddress,
                    destinationCountry,
                    customsFee
                );

            center.AddShipment(internationalShipment);


            // --------------------------------
            // Print all shipments
            // --------------------------------

            Console.WriteLine("\n===== All Shipments =====");

            center.PrintAllShipments();


            // --------------------------------
            // Search for shipment
            // --------------------------------

            Console.Write("\nEnter tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\n===== Shipment Found =====");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            // --------------------------------
            // Remove shipment
            // --------------------------------

            Console.Write("\nEnter tracking code to remove: ");
            string removeCode = Console.ReadLine();

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
            {
                Console.WriteLine("Shipment removed successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            // --------------------------------
            // Print remaining shipments
            // --------------------------------

            Console.WriteLine("\n===== Remaining Shipments =====");

            center.PrintAllShipments();

            #endregion
        }
    }


    // ==================================================
    // DeliveryAddress
    // ==================================================

    struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(
            string city,
            string street,
            int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber}, {Street}, {City}";
        }
    }


    // ==================================================
    // Shipment
    // ==================================================

    class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;


        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }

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
            get
            {
                return description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }


        public decimal Weight
        {
            get
            {
                return weight;
            }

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
            get
            {
                return deliveryFee;
            }

            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }


        public DeliveryAddress Destination { get; set; }


        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }


        // Constructor 1
        public Shipment(string trackingCode)
        {
            this.trackingCode = "Unknown";
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;

            Destination =
                new DeliveryAddress(
                    "Unknown",
                    "Unknown",
                    0
                );

            TrackingCode = trackingCode;
        }


        // Constructor 2
        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            this.trackingCode = "Unknown";
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;

            Destination = destination;

            TrackingCode = trackingCode;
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


        public virtual void PrintShipment()
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight);
            Console.WriteLine("Delivery Fee: " + DeliveryFee);
            Console.WriteLine("Destination: " + Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost);
            Console.WriteLine("----------------------------");
        }
    }


    // ==================================================
    // StandardShipment
    // ==================================================

    class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
        }
    }


    // ==================================================
    // ExpressShipment
    // ==================================================

    class ExpressShipment : Shipment
    {
        private decimal extraFee;


        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }

            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }


        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }


        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
            ExtraFee = extraFee;
        }
    }


    // ==================================================
    // InternationalShipment
    // ==================================================

    class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;


        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }
        }


        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }

            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
            }
        }


        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }


        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }


        public override void PrintShipment()
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight);
            Console.WriteLine("Delivery Fee: " + DeliveryFee);
            Console.WriteLine("Destination: " + Destination.GetFullAddress());
            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine("Customs Fee: " + CustomsFee);
            Console.WriteLine("Estimated Cost: " + EstimatedCost);
            Console.WriteLine("----------------------------");
        }
    }


    // ==================================================
    // DeliveryCenter
    // ==================================================

    class DeliveryCenter
    {
        private Shipment[] shipments;

        public string CenterName { get; set; }


        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
        }


        // Integer Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }

                return null;
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }


        // String Indexer
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }


        // Add Shipment
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
            {
                return false;
            }

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }


        // Remove Shipment
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }


        // Print All Shipments
        public void PrintAllShipments()
        {
            Console.WriteLine("Center: " + CenterName);

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                }
            }
        }
    }
}