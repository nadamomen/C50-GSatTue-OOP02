 
namespace C50_GSatTue_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InputHandler input = new InputHandler();
            DeliveryCenter deliverycenter = new DeliveryCenter();
            string centername;
            input.readString(out centername,"Delivery Centre Name: ");
            deliverycenter.CenterName = centername;
            StandardShipment standardShipment ;
            ExpressShipment expressShipment;
            InternationalShipment internationalShipment;
            
            string TrackingCode, Description, DestinationCountry;
            double Weight;
            decimal Deliveryfee , ExtraFee , CustomsFee;
            Console.WriteLine("Enter Standard Shipment: ");
            DeliveryAddress deliveryAddress = new DeliveryAddress();
            input.readString(out TrackingCode, "TrackingCode");
            input.readString(out Description, "Description");
            input.readDouble(out Weight, "Weight");
            input.readDecimal(out Deliveryfee,"Deliveryfee");
            standardShipment = new StandardShipment(TrackingCode, Description, Weight, Deliveryfee, deliveryAddress);

            Console.WriteLine("Enter Express Shipment: ");
            deliveryAddress = new DeliveryAddress();
            input.readString(out TrackingCode, "TrackingCode");
            input.readString(out Description, "Description");
            input.readDouble(out Weight, "Weight");
            input.readDecimal(out Deliveryfee, "Deliveryfee");
            input.readDecimal(out ExtraFee, "ExtraFee");
            expressShipment = new ExpressShipment(TrackingCode, Description, Weight, Deliveryfee, deliveryAddress, ExtraFee);

            Console.WriteLine("Enter international Shipment");
            deliveryAddress = new DeliveryAddress();
            input.readString(out TrackingCode, "TrackingCode");
            input.readString(out Description, "Description");
            input.readDouble(out Weight, "Weight");
            input.readDecimal(out Deliveryfee, "Deliveryfee");
            input.readString(out DestinationCountry, "DestinationCountry ");
            input.readDecimal(out CustomsFee, "Customs Fee");
            internationalShipment = new InternationalShipment(TrackingCode, Description, Weight, Deliveryfee, deliveryAddress,DestinationCountry, CustomsFee);

            DeliveryCenter deliveryCenter = new DeliveryCenter();
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);

            deliveryCenter.PrintAllShipments();

            Console.WriteLine("Enter tracking code to Remove: ");
            input.readString(out TrackingCode, "TrackingCode");
            bool b =  deliveryCenter.RemoveShipment(TrackingCode);
            if(b) Console.WriteLine("found shipment , shipment removed successfuly");
            else Console.WriteLine("didn't find shipment");
            
            Console.WriteLine("Enter tracking code to search for: ");
            input.readString(out TrackingCode, "TrackingCode");
            if (deliverycenter[TrackingCode] != default) Console.WriteLine("found");
            else Console.WriteLine("didn't find");
            Console.WriteLine("remaining shipments: ");
            deliveryCenter.PrintAllShipments();


        }
    }
}
