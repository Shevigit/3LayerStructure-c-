
namespace Dal;

using DO;
using DalApi;

internal class Product_Implementation : IProduct
{
    // //3.	מימוש מחלקות הגישה לנתונים בפרויקט DalList:
    public int Create(Product item)
    {
       
        Product product = item with { Product_Id = DataSource.Config.CodeProductNum };
        DataSource.products.Add(item);
        return product.Product_Id;
      
    }

    public void Delete(int id)
    {
     
        Product p = Read(id);
        DataSource.products.Remove(p);
     
    }

    public Product? Read(Func<Product, bool>? filter)
    {
       
        Product product = DataSource.products.FirstOrDefault(c => filter(c));
        if (product == null)
            throw new DalIdNotExistsException("The product is not exists");
        return product;
    }
    public Product? Read(int id)
    {
      
        Product product = DataSource.products.FirstOrDefault(p => p.Product_Id == id);
        if (product.Product_Id != id)
            throw new DalIdNotExistsException("The product is not exists");
       
        return product;

    }
    public List<Product?> ReadAll(Func<Product, bool>? filter = null)
    {
        
        if (filter == null)
        {
          
            return new List<Product?>(DataSource.products);
        }
        var q = DataSource.products.Where(x => filter(x));
        return q.ToList();
    }

    public void Update(Product item)
    {
        
        Delete(item.Product_Id);
        DataSource.products.Add(item);
    
    }
}
