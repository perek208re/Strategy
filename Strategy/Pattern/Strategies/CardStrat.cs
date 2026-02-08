using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Strategy.Pattern.Strategies
{
    public class CardStrat : IStrategy
    {
        public void Pay(decimal amount)
        {
            MessageBox.Show($"Operation complet by Privat24\nAmount: {amount}");
        }
    }
}
