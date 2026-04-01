using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TE_GPIO.Communication
{
    public abstract class CommunicationFactory
    {
        public abstract ICommunication Create(ConnectionParameters connParams);
    }

    public class ConcreteCommunicationFactory : CommunicationFactory
    {
        public override ICommunication Create(ConnectionParameters connParams)
        {
            if (connParams is RS232ConnectionParameters rs232ConnParam)
            {
                return new RS232Communication(rs232ConnParam);
            }

            return new UnknownCommunication();        
        }
     }
}
