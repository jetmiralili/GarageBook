using System.Text.RegularExpressions;
using GarageBook.Core.Models;

namespace GarageBook.Core.Services;

public class CustomerService
{
    private readonly Workshop _workshop;

    public CustomerService(Workshop workshop)
    {
        _workshop = workshop;
    }

    public List<Customer> Search(string text = "")
    {
        return _workshop.Data.Customers
            .Where(c => TextSearch.Matches(text, c.FullName, c.Phone, c.Email))
            .OrderBy(c => c.FullName)
            .ToList();
    }

    public Customer? Find(int id) => _workshop.Data.Customers.FirstOrDefault(c => c.Id == id);

    /// <summary>Adds the customer when Id is 0, otherwise updates the existing one.</summary>
    public Task SaveAsync(Customer input)
    {
        Validate(input);

        return _workshop.ChangeAsync(data =>
        {
            var customer = data.Customers.FirstOrDefault(c => c.Id == input.Id);
            if (customer == null)
            {
                if (input.Id != 0)
                    throw new RuleException("This customer no longer exists.");
                customer = new Customer { Id = data.NextId() };
                data.Customers.Add(customer);
            }

            customer.FullName = input.FullName.Trim();
            customer.Phone = input.Phone.Trim();
            customer.Email = input.Email.Trim();
            customer.Notes = input.Notes.Trim();
        });
    }

    public Task DeleteAsync(int id)
    {
        return _workshop.ChangeAsync(data =>
        {
            if (data.Vehicles.Any(v => v.CustomerId == id))
                throw new RuleException("This customer still has vehicles. Delete the vehicles first.");
            data.Customers.RemoveAll(c => c.Id == id);
        });
    }

    private static void Validate(Customer input)
    {
        int digits = input.Phone.Count(char.IsDigit);
        bool phoneIsValid = Regex.IsMatch(input.Phone.Trim(), @"^[0-9+\-/() ]+$") && digits >= 6 && digits <= 15;
        string email = input.Email.Trim();

        var checker = new FieldChecker();
        checker.Check(input.FullName.Trim().Length >= 2, nameof(Customer.FullName), "Enter the customer's full name.");
        checker.Check(phoneIsValid, nameof(Customer.Phone), "Enter a phone number with 6 to 15 digits.");
        checker.Check(email == "" || Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"),
            nameof(Customer.Email), "Enter an email like name@example.com, or leave it empty.");
        checker.ThrowIfAny();
    }
}
