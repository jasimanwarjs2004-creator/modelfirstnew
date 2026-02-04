using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class modcrud
    {
        ModelFirstContainer mbs = new ModelFirstContainer();
        public void addcustomer()
        {
            try
            {
                customers c = new customers();
                c.custId = 101;
                c.custname = "raj";
                c.address = address.chennai;
                c.location=System.Data.Entity.Spatial.DbGeography.FromText("POINT(12.9716 77.5946)");
                mbs.customers.Add(c);
                int i = mbs.SaveChanges();
                Console.WriteLine(i);

                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void display()
        {
            var res = from t in mbs.customers
                      select t;
            foreach(var t  in res)
            {
                Console.WriteLine($"{t.custId}      {t.custname}   { t.address} { t.location}");
            }

        }
    }
}
