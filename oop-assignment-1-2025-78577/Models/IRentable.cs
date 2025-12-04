namespace oop_assignment_1_2024_78577.Models;

public interface IRentable
{
    bool Borrow();
    void ReturnRental();
    double CheckPrice();
    bool CheckBorrowed();
    void ChangePrice(double price);
    string Display();
}