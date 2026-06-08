using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    internal class Bill
    {
        public virtual void GenerateBill()
        {
            Console.WriteLine("Pay 200 For Appointment");
        }
    }
    class BillforInPatient : Bill 
    {
        public override void GenerateBill()
        {
        //chmno:
        //    Console.WriteLine("Enter your Mobile Number:");
        //    ulong mno = ulong.Parse(Console.ReadLine());
        //    Appointment ap = new Appointment();
        //    if (mno == ap.pmno)
        //    {
                Console.WriteLine("Enter Number od Days:");
                int days = int.Parse(Console.ReadLine());
                Console.WriteLine("Pay Amount: " + days * 1000);
            //}
            //else
            //{
            //    Console.WriteLine("Invalid Please Chack Again");
            //    goto chmno;
            //}

        }
    }
    class BillforOutPatient : Bill
    {
        public override void GenerateBill()
        {
            Console.WriteLine("Pay Amount: " + 2000);
        }
    }
}
