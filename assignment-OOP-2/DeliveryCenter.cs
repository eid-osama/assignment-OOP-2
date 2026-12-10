
using assignment_OOP_2;

public class DeliveryCenter
{
    public string CenterName { get; set; }

    private Shipment[] shipments = new Shipment[20];
    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < shipments.Length)
                return shipments[index];

            return default;
        }
        set
        {
            if (index >= 0 && index < shipments.Length)
                shipments[index] = value;
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null &&
                    shipment.TrackingCode == trackingCode)
                {
                    return shipment;
                }
            }

            return default;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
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

    public void PrintAllShipments()
    {
        foreach (Shipment shipment in shipments)
        {
            if (shipment != null)
            {
                Console.WriteLine(
                    $"Tracking Code: {shipment.TrackingCode}");

                Console.WriteLine(
                    $"Description: {shipment.Description}");

                Console.WriteLine(
                    $"Weight: {shipment.Weight}");

                Console.WriteLine(
                    $"Delivery Fee: {shipment.DeliveryFee}");

                Console.WriteLine(
                    $"Estimated Cost: {shipment.EstimatedCost}");

                Console.WriteLine("--------------------------");
            }
        }
    }
}
