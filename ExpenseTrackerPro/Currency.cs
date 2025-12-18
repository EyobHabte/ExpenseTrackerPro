using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerPro
{
    class Currency
    {
        static void main()
        {
            CultureInfo culture = new CultureInfo("am-ET");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            culture.NumberFormat.CurrencySymbol = "ETB";
            Application.SetCompatibleTextRenderingDefault(true);
            Form1 loginForm=new Form1();
            DialogResult loginResult=loginForm.ShowDialog();
            if (loginResult == DialogResult.OK)
            {
                Application.Run(new MainForm());
            }
           
        }
    }
}
