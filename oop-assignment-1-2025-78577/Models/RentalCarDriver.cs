namespace oop_assignment_1_2024_78577.Models
{
    class RentalCarDriver
    {
        static void Main()
        {
            Console.WriteLine("Rental Car Driver");

            var car1 = new RentalCar(manufacturer:"Toyota",  model:"Corolla", bodyType:"Saloon",      registrationNumber:"12-D-12345", price:49.99, borrowed:false);
            var car2 = new RentalCar(manufacturer:"Ford",   model:"Focus",   bodyType:"HatchBack",   registrationNumber:"14-D-54321", price:44.50, borrowed:true);
            var car3 = new RentalCar(manufacturer:"Mazda",   model:"MX-5",    bodyType:"Convertible", registrationNumber:"15-D-00001", price:79.00, borrowed:false);
            var car4 = new RentalCar(manufacturer:"Hyundai", model:"Tucson",  bodyType:"CrossOver",   registrationNumber:"16-D-22222", price:65.00, borrowed:false);

            var cars = new[] { car1, car2, car3, car4 };

            Console.WriteLine("\nInitial cars:\n");
            foreach (var c in cars) c.DisplayToConsole();

            Console.WriteLine("\nDemonstrating borrow/return/change price:\n");

            Console.WriteLine($"Attempt borrow car2 (expected to fail): {car2.Borrow()}");
            car2.ReturnRental();
            Console.WriteLine($"Borrow car2 now: {car2.Borrow()}");

            Console.WriteLine($"\ncar1 price before: {car1.CheckPrice():C}");
            car1.ChangePrice(55.00);
            Console.WriteLine($"car1 price after:  {car1.CheckPrice():C}\n");

            Console.WriteLine("Updated cars:\n");
            foreach (var c in cars) c.DisplayToConsole();

            Console.WriteLine("\nDriver finished. Press any key to exit.");
            Console.ReadKey();
        }
    }
}
