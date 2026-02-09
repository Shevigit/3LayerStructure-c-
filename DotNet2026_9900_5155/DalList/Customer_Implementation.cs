

namespace Dal;

using DO;
using DalApi;
using System.Reflection;

//using System.Collections.Generic;

internal class Customer_Implementation : ICustomer
{
    //3.	מימוש מחלקות הגישה לנתונים בפרויקט DalList:


    //    עבור כל אחד מתתי הממשקים ממשו בתוך המחלקה DalList את התכונה(property) המתאימה שהוגדרה עבורו בממשק IDal, כך שיחזירו אובייקטים מהטיפוס שמממש את הממשק המתאים לכל ישות נתונים(יש לאתחל את התכונה בהגדרתה).
    //לדוגמא




    //כעת אחרי ש"עטפנו" את כל המחלקות הממשות של כל ישות במחלקה ראשית
    //DalList. אזי ניתן להפוך את כל מחלקות המימוש לבעלות הרשאת
    //internal,
    //שיהיו מוכרות רק בתוך פרויקט DalList
    //ולא מחוצה לו.
    public int Create(Customer item)
    {
     
        var q = DataSource.customers.Any(c => c.Customer_Id == item.Customer_Id);
        if (q)
            throw new DalIdExistsException("The customer is exists");
        else
        {
            DataSource.customers.Add(item);
          
            return item.Customer_Id;
        }
    }

    public void Delete(int id)
    {
     
        Customer c = Read(id);
        DataSource.customers.Remove(c);
      
    }

    public Customer? Read(Func<Customer, bool>? filter)
    {
      
        Customer customer = DataSource.customers.FirstOrDefault(c => filter(c));
        if (customer == null)
            throw new DalIdNotExistsException("The customer is not exists");

        return customer;
    }
    public Customer? Read(int id)
    {
       
        Customer customer = DataSource.customers.FirstOrDefault(c => c.Customer_Id == id);
        if (customer.Customer_Id != id)
            throw new DalIdNotExistsException("The customer is not exists");
     
        return customer;

    }
    public List<Customer?> ReadAll(Func<Customer, bool>? filter = null)
    {

        if (filter == null)
            return new List<Customer?>(DataSource.customers);
        var q = DataSource.customers.Where(x => filter(x));
    
        return q.ToList();
    }

    public void Update(Customer item)
    {
      
        Delete(item.Customer_Id);
        DataSource.customers.Add(item);
       

        //Console.WriteLine("the customer update");
        //שאלות:
        //מה לעשות עם פונקציית העדכון ששולחת קודם למחיקה ומדפיסה מחיקה.
        //מה לעשות עם שליחה לקטגויה ב askProduct ?
    }
}
