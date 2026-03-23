using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TravelExpenses
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                int days = int.Parse(txtDays.Text);
                double airfare = double.Parse(txtAirfare.Text);
                double carRental = double.Parse(txtCarRental.Text);
                double milesDriven = double.Parse(txtMilesDriven.Text);
                double parkingFees = double.Parse(txtParking.Text);
                double taxiCharges = double.Parse(txtTaxi.Text);
                double registrationFees = double.Parse(txtConference.Text);
                double lodgingPerNight = double.Parse(txtLodging.Text);

                // Actual Expenses
                double lodgingTotal = lodgingPerNight * days;
                double vehicleExpense = milesDriven * 0.27;
                double totalExpenses = airfare + carRental + vehicleExpense + parkingFees + taxiCharges + registrationFees + lodgingTotal + (days * 37);

                // Allowable Expenses
                double allowedMeals = days * 37;
                double allowedParking = Math.Min(parkingFees, days * 10);
                double allowedTaxi = Math.Min(taxiCharges, days * 20);
                double allowedLodging = Math.Min(lodgingTotal, days * 95);
                double allowedVehicle = vehicleExpense;
                double allowedTotal = airfare + carRental + allowedVehicle + allowedParking + allowedTaxi + registrationFees + allowedLodging + allowedMeals;

                double excess = 0;
                double saved = 0;

                if (totalExpenses > allowedTotal)
                    excess = totalExpenses - allowedTotal;
                else
                    saved = allowedTotal - totalExpenses;

                // Display
                lblTotalExpenses.Text = $"Total Expenses: ${totalExpenses:F2}";
                lblAllowed.Text = $"Total Allowable: ${allowedTotal:F2}";
                lblExcess.Text = $"Excess to Pay: ${excess:F2}";
                lblSaved.Text = $"Amount Saved: ${saved:F2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please enter valid value for all fields.\n\n" + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
