using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    internal class Appointment
    {
        public string pname;
        public int page;
        public string paddress;
        public int did;
        public ulong pmno { get; set; }

        public int GetPatientDetails()
        {
            Console.WriteLine("Enter Patient Name:");
            pname = Console.ReadLine();
            Console.WriteLine("Enter Patient Age:");
            page = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Patient Address:");
            paddress = Console.ReadLine();
            Console.WriteLine("Enter Patiet Mobile Number:");
            pmno = ulong.Parse(Console.ReadLine());
            Console.WriteLine("Enter Consult DoctorID:\n1001---Gynachologist\n1002---Cardiologist\n1003---Dentist\n1004---ChildrenSpecialist\n1005---SkinCare");
            
            return did = int.Parse(Console.ReadLine());

        }
        
        public void SetAppointment(string dname)
        {
            Console.WriteLine("Dear " + pname + ", Your Appointment is Confirmed Today and Here the Details");
            Patient p = new Patient();
            Console.WriteLine("Appontment ID: " + p.RegesterPatient());

            Console.WriteLine("Doctor : " + dname);
            Bill b = new Bill();
            b.GenerateBill();

        }
        public void CancelAppointment()
        {
            Console.WriteLine("Dear " + pname + ", Your Appointment is Cancelled Because Doctor is Not Available today");
            
        }

    }
}
