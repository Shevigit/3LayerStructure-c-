


namespace DalApi;
using DO;

public interface ICustomer
{
    int Create(Customer item); //Creates new entity object in DAL
        Customer? Read(int id); //Reads entity object by its ID 
    List<Customer> ReadAll(Func<Customer, bool>? filter = null); //stage 1 only, Reads all entity objects
    void Update(Customer item); //Updates entity object
    void Delete(int id); //Deletes an object by its Id

}
