using System.Windows.Forms;
namespace TravelExpenses
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtDays = new System.Windows.Forms.TextBox();
            this.txtAirfare = new System.Windows.Forms.TextBox();
            this.txtCarRental = new System.Windows.Forms.TextBox();
            this.txtMilesDriven = new System.Windows.Forms.TextBox();
            this.txtParking = new System.Windows.Forms.TextBox();
            this.txtTaxi = new System.Windows.Forms.TextBox();
            this.txtConference = new System.Windows.Forms.TextBox();
            this.txtLodging = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblTotalExpenses = new System.Windows.Forms.Label();
            this.lblAllowed = new System.Windows.Forms.Label();
            this.lblExcess = new System.Windows.Forms.Label();
            this.lblSaved = new System.Windows.Forms.Label();

            // Labels for input fields
            this.SuspendLayout();

            int leftLabelX = 30, leftTextBoxX = 250, startY = 20, spacingY = 30;

            CreateLabel("lblDays", "Number of days on the trip:", leftLabelX, startY + spacingY * 0);
            CreateTextBox(txtDays, leftTextBoxX, startY + spacingY * 0);

            CreateLabel("lblAirfare", "Amount of air fare:", leftLabelX, startY + spacingY * 1);
            CreateTextBox(txtAirfare, leftTextBoxX, startY + spacingY * 1);

            CreateLabel("lblCarRental", "Amount of car rental fees:", leftLabelX, startY + spacingY * 2);
            CreateTextBox(txtCarRental, leftTextBoxX, startY + spacingY * 2);

            CreateLabel("lblMiles", "Number of miles driven:", leftLabelX, startY + spacingY * 3);
            CreateTextBox(txtMilesDriven, leftTextBoxX, startY + spacingY * 3);

            CreateLabel("lblParking", "Amount of parking fees:", leftLabelX, startY + spacingY * 4);
            CreateTextBox(txtParking, leftTextBoxX, startY + spacingY * 4);

            CreateLabel("lblTaxi", "Amount of taxi charges:", leftLabelX, startY + spacingY * 5);
            CreateTextBox(txtTaxi, leftTextBoxX, startY + spacingY * 5);

            CreateLabel("lblConference", "Conference registration fees:", leftLabelX, startY + spacingY * 6);
            CreateTextBox(txtConference, leftTextBoxX, startY + spacingY * 6);

            CreateLabel("lblLodging", "Lodging charges (per night):", leftLabelX, startY + spacingY * 7);
            CreateTextBox(txtLodging, leftTextBoxX, startY + spacingY * 7);

            // Calculate button
            btnCalculate.Location = new System.Drawing.Point(leftLabelX, startY + spacingY * 8 + 10);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new System.Drawing.Size(140, 30);
            btnCalculate.Text = "Calculate";
            btnCalculate.Click += new System.EventHandler(this.BtnCalculate_Click);

            // Result labels
            lblTotalExpenses.AutoSize = true;
            lblTotalExpenses.Location = new System.Drawing.Point(leftLabelX, startY + spacingY * 10);
            lblTotalExpenses.Name = "lblTotalExpenses";
            lblTotalExpenses.Size = new System.Drawing.Size(0, 13);

            lblAllowed.AutoSize = true;
            lblAllowed.Location = new System.Drawing.Point(leftLabelX, startY + spacingY * 11);
            lblAllowed.Name = "lblAllowed";
            lblAllowed.Size = new System.Drawing.Size(0, 13);

            lblExcess.AutoSize = true;
            lblExcess.Location = new System.Drawing.Point(leftLabelX, startY + spacingY * 12);
            lblExcess.Name = "lblExcess";
            lblExcess.Size = new System.Drawing.Size(0, 13);

            lblSaved.AutoSize = true;
            lblSaved.Location = new System.Drawing.Point(leftLabelX, startY + spacingY * 13);
            lblSaved.Name = "lblSaved";
            lblSaved.Size = new System.Drawing.Size(0, 13);

            // Add controls
            this.Controls.Add(txtDays);
            this.Controls.Add(txtAirfare);
            this.Controls.Add(txtCarRental);
            this.Controls.Add(txtMilesDriven);
            this.Controls.Add(txtParking);
            this.Controls.Add(txtTaxi);
            this.Controls.Add(txtConference);
            this.Controls.Add(txtLodging);
            this.Controls.Add(btnCalculate);
            this.Controls.Add(lblTotalExpenses);
            this.Controls.Add(lblAllowed);
            this.Controls.Add(lblExcess);
            this.Controls.Add(lblSaved);

            // Form setup
            this.ClientSize = new System.Drawing.Size(520, 600);
            this.Name = "Form1";
            this.Text = "Travel Expense Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void CreateLabel(string name, string text, int x, int y)
        {
            Label label = new Label();
            label.Name = name;
            label.Text = text;
            label.AutoSize = true;
            label.Location = new System.Drawing.Point(x, y);
            this.Controls.Add(label);
        }

        private void CreateTextBox(TextBox textBox, int x, int y)
        {
            textBox.Location = new System.Drawing.Point(x, y);
            textBox.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(textBox);
        }

        private System.Windows.Forms.TextBox txtDays;
        private System.Windows.Forms.TextBox txtAirfare;
        private System.Windows.Forms.TextBox txtCarRental;
        private System.Windows.Forms.TextBox txtMilesDriven;
        private System.Windows.Forms.TextBox txtParking;
        private System.Windows.Forms.TextBox txtTaxi;
        private System.Windows.Forms.TextBox txtConference;
        private System.Windows.Forms.TextBox txtLodging;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblTotalExpenses;
        private System.Windows.Forms.Label lblAllowed;
        private System.Windows.Forms.Label lblExcess;
        private System.Windows.Forms.Label lblSaved;
    }
}