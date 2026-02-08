

namespace Dal;
using DO;
using DalApi;


//using System.Collections.Generic;

internal class Sale_Implementation : ISale
{
    //3.	מימוש מחלקות הגישה לנתונים בפרויקט DalList:
    //    שימו לב! תפקיד מחלקות הגישה בשכבת DAL הוא לאפשר גישה לנתונים בלבד, ע"י פעולות CRUD.
    //הלוגיקה היחידה שתהיה מותרת בשכבה זו היא:
    //1.	בדיקת תקינות של מזהה(וידוא שלא קיים בהוספה או וידוא שקיים בשליפה, עדכון ומחיקה)
    //2.	סינון לפי פילטר המועבר משכבה עליונה(שייך לשלב מתקדם יותר)
    //אסור לבצע בשכבה זו שום לוגיקה נוספת, כגון בדיקות קלט, או פעולות קלט/פלט.
    public int Create(Sale item)
    {
        Sale sale = item with { SaleId = DataSource.Config.CodeSale };
        DataSource.sales.Add(sale);
       
        return sale.SaleId;
     
    }

    public void Delete(int id)
    {
       
        Sale s = Read(id);
        DataSource.sales.Remove(s);
   
    }

    public Sale? Read(Func<Sale, bool> filter)
    {
      
        Sale sale = DataSource.sales.FirstOrDefault(c => filter(c));
        if (sale == null)
        {
          
            throw new DalIdNotExistsException("The sale is not exists");
        }
     
        return sale;
    }
    public Sale? Read(int id)
    {
       
        Sale sale = DataSource.sales.FirstOrDefault(s => s.SaleId == id);
        if (sale.SaleId != id)
        {
           
            throw new DalIdNotExistsException("The sale is not exists");
        }
       
        return sale;

    }
    public List<Sale?> ReadAll(Func<Sale, bool> filter = null)
    {
       
        if (filter == null)
        {
           
            return new List<Sale?>(DataSource.sales);
        }

        var q = DataSource.sales.Where(x => filter(x));
       
        return q.ToList();
    }

    public void Update(Sale item)
    {
       
        Delete(item.SaleId);
        DataSource.sales.Add(item);
  
    }
}
