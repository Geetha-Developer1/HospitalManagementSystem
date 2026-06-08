using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    internal class AddDoctor
    {
        public void AddDoc()
        {
            string dname;
            Appointment a = new Appointment();
            int did = a.GetPatientDetails();
            Doctor d = new Doctor();
            if (did == 1001)
            {
                dname = d.dg(did);
                if (d.isdoctoravailable == true)
                    a.SetAppointment(dname);
                else
                    a.CancelAppointment();
            }

            else if (did == 1002)
            {
                dname = d.dc(did);
                if (d.isdoctoravailable == true)
                    a.SetAppointment(dname);
                else
                    a.CancelAppointment();
            }
            else if (did == 1003)
            {
                dname = d.dd(did);
                if (d.isdoctoravailable == true)
                    a.SetAppointment(dname);
                else
                    a.CancelAppointment();
            }
            else if (did == 1004)
            {
                dname = d.dcs(did);
                if (d.isdoctoravailable == true)
                    a.SetAppointment(dname);
                else
                    a.CancelAppointment();
            }
            else if (did == 1005)
            {
                dname = d.dsc(did);
                if (d.isdoctoravailable == true)
                    a.SetAppointment(dname);
                else
                    a.CancelAppointment();
            }
        }
    }
}
