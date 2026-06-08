using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HospitalManagementSystem
{ 
    abstract class HospitalMember
    {
      public static int ID {  get; set; }
        public static string Name { get; set; }
    }
    class Patient:HospitalMember
    {
       public int RegesterPatient()
        {
            int pid = 20;
           return Patient.ID =pid++ ;
            

        }
    }
    class Doctor:HospitalMember
    {
        public bool isdoctoravailable;
        string day = DateTime.Now.DayOfWeek.ToString();
        public string dg(int id)
        {
            Doctor.ID = id;
            if (day == "Sunday")
                isdoctoravailable = false;
            else
                isdoctoravailable = true;
           return Doctor.Name = "Dr.Rani (Gynachologist)";
            
        }
        public string dc(int id)
        {
            Doctor.ID = id;
            if (day == "Sunday" )
                isdoctoravailable = false;
            else
                isdoctoravailable = true;
           
           return Doctor.Name = "Dr.Ram (Cardiologist)";
        }
        public string dd(int id)
        {
            Doctor.ID = id;
            if (day == "Sunday" || day == "Wednesday") 
                isdoctoravailable = true;
            else
                isdoctoravailable = false;
            return Doctor.Name = "Dr.Murali(Dentist)";
        }
        public string dcs(int id)
        {
            Doctor.ID = id;
            if (day == "Sunday" || day == "Wednesday" || day=="Thursday" )
                isdoctoravailable = true;
            else
                isdoctoravailable = false;
            return Doctor.Name = "Dr.Abhi(ChildrenSpecialist)";
        }
        public string dsc(int id)
        {
            Doctor.ID = id;
            if (day == "Sunday")
                isdoctoravailable = true;
            else
                isdoctoravailable = false;
           
            return Doctor.Name = "Dr.Surya(SkinCare)";
        }


    }
    internal class Program
    {
        
        static void Main(string[] args)
        {
             menu:
            Console.WriteLine("Select\n1---Appointment\n2---Bill For in patient\n3---Bill for outpatient");
            int num = int.Parse(Console.ReadLine());
            if (num == 1)
            {
              AddDoctor dobj=new AddDoctor();
                dobj.AddDoc();
            }
            else if(num==2)
            {
                BillforInPatient bin=new BillforInPatient();
                bin.GenerateBill();
            }
            else if(num==3)
            {
                BillforOutPatient bout=new BillforOutPatient();
                bout.GenerateBill();
            }
            Console.WriteLine("If You want to Continue Enter\n 1--Yes\n0--No");
            int con = int.Parse(Console.ReadLine());
            if (con == 1)
                goto menu;
            else
                Console.WriteLine("Thanks for Visiting");
        }
    }
}
