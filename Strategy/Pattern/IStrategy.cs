using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy.Pattern
{
    public interface IStrategy
    {
        void Pay(decimal amount);
    }
}
