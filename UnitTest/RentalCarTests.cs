using oop_assignment_1_2024_78577.Models;
using Xunit;
using Assert = Xunit.Assert;

namespace oop_assignment_1_2025_78577_test
{
    public class RentalCarTests
    {
        [Fact]
        public void Borrow_WhenNotBorrowed_ShouldReturnTrueAndSetBorrowed()
        {
            var car = new RentalCar(manufacturer:"Toyota", model:"Corolla", bodyType:"Saloon", registrationNumber:"12-D-12345", price:49.99, borrowed:false);

            var result = car.Borrow();

            Assert.True(result);
            Assert.True(car.CheckBorrowed());
        }

        [Fact]
        public void Borrow_WhenAlreadyBorrowed_ShouldReturnFalse()
        {
            var car = new RentalCar( manufacturer:"Ford", model:"Focus", bodyType:"HatchBack", registrationNumber:"14-D-54321", price:44.50, borrowed:true);

            var result = car.Borrow();

            Assert.False(result);
            Assert.True(car.CheckBorrowed());
        }

        [Fact]
        public void ReturnRental_ShouldSetBorrowedToFalse()
        {
            var car = new RentalCar(manufacturer:"Mazda", model:"MX-5", bodyType:"Convertible", registrationNumber:"15-D-00001", price:79.00, borrowed:true);

            car.ReturnRental();

            Assert.False(car.CheckBorrowed());
        }

        [Fact]
        public void ChangePrice_ShouldUpdatePrice()
        {
            var car = new RentalCar(manufacturer:"Hyundai",model:"Tucson", bodyType:"CrossOver", registrationNumber:"16-D-22222", price:65.00, borrowed:false);

            car.ChangePrice(70.00);

            Assert.Equal(70.00, car.CheckPrice(), precision: 2);
        }
    }
}