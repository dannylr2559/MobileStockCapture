using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;


namespace MobileStockCapture
{
    public partial class Form1 : Form
    {
        //In memory representation of tblMobilePhones
        private class MobilePhone
        {
            public string MobileCode { get; set; } = string.Empty;
            public string Make { get; set; } = string.Empty;
            public int Quantity { get; set; }
        }

        //Table
        private static readonly List<MobilePhone> tblMobilePhones = new List<MobilePhone>();

        public Form1()
        {
            InitializeComponent();
        }

        //1.2.1
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var code = textCode.Text.Trim();
            var make = textMake.Text.Trim();
            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(make))
            {
                labelOutput.Text = "Please enter Mobile Code and Make";
                return;
            }

            if (!int.TryParse(textQuantity.Text.Trim(), out var qty) || qty < 0)
            {
                labelOutput.Text = "Invalid Quantity";
                return;
            }

            //Record
            tblMobilePhones.Add(new MobilePhone
            {
                MobileCode = code,
                Make = make,
                Quantity = qty
            });
            labelOutput.Text = "Record Added";
        }

        //1.2.2
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            var code = textCode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                labelOutput.Text = "Please enter Mobile Code";
                return;
            }

            var found = tblMobilePhones.FirstOrDefault(m => string.Equals(m.MobileCode, code, StringComparison.OrdinalIgnoreCase));
            if (found != null)
            {
                tblMobilePhones.Remove(found);
                //Display "Record Deleted" when deleted
                labelOutput.Text = "Record Deleted";
            }
            else
            {
                labelOutput.Text = "Record NOT Found";
            }
        }

        //1.2.3
        private void buttonFind_Click(object sender, EventArgs e)
        {
            var code = textCode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                labelOutput.Text = "Please enter Mobile Code";
                return;
            }
            var found = tblMobilePhones.FirstOrDefault(m => string.Equals(m.MobileCode, code, StringComparison.OrdinalIgnoreCase));
            if (found != null)
            {
                //Display "Record Found" when found
                labelOutput.Text = "Record Found";
            }
            else
            {
                //Display "Record NOT Found" when not found
                labelOutput.Text = "Record NOT Found";
            }
        }
    }
}
