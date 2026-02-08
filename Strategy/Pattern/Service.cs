using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Strategy.Pattern
{
    public class Service
    {
        private IStrategy strategy;
        public void SetStrategy(IStrategy strategy)
        {
            this.strategy = strategy;
        }
        public void Execute(decimal amount)
        {
            if (strategy != null)
                strategy.Pay(amount);
            else MessageBox.Show("Select payment method!");
        }
    }
}
