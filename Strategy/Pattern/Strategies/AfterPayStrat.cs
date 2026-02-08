using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Strategy.Pattern.Strategies
{
    public class AfterPayStrat : IStrategy
    {
        public void Pay(decimal amount)
        {
            MessageBox.Show($"We are waiting for you!\nDo not forget the amount of money: {amount}");
        }
    }
}