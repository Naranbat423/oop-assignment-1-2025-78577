namespace oop_assignment_1_2024_78577.Models;

public abstract class RentalItem
{
    public string Manufacturer { get; protected set; }
    public string Model { get; set; }
    public string Bodytype { get; protected set; }

    protected RentalItem(string manufacturer, string model, string bodytype)
    {
        Manufacturer = manufacturer;
        Model = model;
        Bodytype = bodytype;
    }
    public abstract string Display();
}
