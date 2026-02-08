using Strategy.Pattern;
using Strategy.Pattern.Strategies;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Strategy
{
    public partial class Form1 : Form
    {
        Service service = new Service();
        public Form1()
        {
            InitializeComponent();
            var items = new[]
            {
                new { Name = "Privat24", Strategy = (IStrategy)new CardStrat() },
                new { Name = "Prepayment", Strategy = (IStrategy)new PrePayStrat() },
                new { Name = "Afterpayment", Strategy = (IStrategy)new AfterPayStrat() }
            }.ToList();

            cbMethod.DataSource = items;
            cbMethod.DisplayMember = "Name";
            cbMethod.ValueMember = "Strategy";

        }

        private void btPay_Click(object sender, EventArgs e)
        {
            service.SetStrategy((IStrategy)cbMethod.SelectedValue);
            service.Execute(Convert.ToDecimal(tbAmount.Text));
        }
    }
}
