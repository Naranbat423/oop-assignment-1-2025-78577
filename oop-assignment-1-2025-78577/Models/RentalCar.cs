namespace oop_assignment_1_2024_78577.Models
{
    public class RentalCar : RentalItem, IRentable
    {
        public string RegistrationNumber { get; set; }
        public double Price { get; set; } 
        public bool Borrowed { get; private set; }
        
        public RentalCar(string manufacturer, string model, string bodyType, string registrationNumber, double price, bool borrowed) 
            : base(manufacturer, model, bodyType)
        {
            BodyType = bodyType;
            RegistrationNumber = registrationNumber;
            Price = price;
            Borrowed = borrowed;
        }
        
        public RentalCar(string manufacturer, string model, string bodyType, string registrationNumber, double price)
            : this(manufacturer, model, bodyType, registrationNumber, price, borrowed:false)
        {
        }
        
        public RentalCar(string manufacturer, string model, string bodyType)
            : this(manufacturer, model, bodyType, registrationNumber:"UNKNOWN", price:0.0, borrowed:false)
        {
        }

 
        public bool Borrow()
        {
            if (Borrowed) return false;
            Borrowed = true;
            return true;
        }

        public void ReturnRental()
        {
            Borrowed = false;
        }

        public void ChangePrice(double price)
        {
            Price = price;
        }

        public double CheckPrice()
        {
            return Price;
        }

        public bool CheckBorrowed()
        {
            return Borrowed;
        }
        
        public override string Display()
        {
            return
                "************************************\n" +
                $"Manufacturer: {Manufacturer}\n" +
                $"Model: {Model}\n" +
                $"BodyType: {BodyType}\n" +
                $"RegistrationNumber: {RegistrationNumber}\n" +
                $"Price: {Price:C}\n" +
                $"Borrowed: {Borrowed}\n";
        }

        public string BodyType { get; set; }
        
        public void DisplayToConsole()
        {
            Console.WriteLine(Display());
        }
    }
}
