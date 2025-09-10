using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectronicDevices
{
    public interface IControl
    {
       public void PowerOn();
       public void PowerOff();
   
    }
}
