using Budget_Calculator_Engine;

namespace Budget_Calculator_GUI
{
    public partial class Budget_GUI : Form
    {
        Budget_Calculator budget = new Budget_Calculator();
        public Budget_GUI()
        {
            InitializeComponent();
        }
        private void Budget_GUI_Load(object sender, EventArgs e) { }

        private void button_Calculate_Click(object sender, EventArgs e)
        {
            budget.MonthlyIncome = decimal.Parse(textBox_Income.Text); //Store the user's input in the DLL variables
            budget.Rent = decimal.Parse(textBox_Rent.Text);
            budget.Utilities = decimal.Parse(textBox_Utilities.Text);
            budget.Food = decimal.Parse(textBox_Food.Text);
            budget.Transportation = decimal.Parse(textBox_Transportation.Text);
            budget.Entertainment = decimal.Parse(textBox_Entertainment.Text);

            decimal totalExpenses = budget.CalculateTotalExpenses(); //Call the methods from the DLL and store the results in variables
            decimal remainingIncome = budget.CalculateRemainingIncome();
            decimal savingsPercentage = budget.CalculateSavingsPercentage();
            string budgetStatus = budget.GetBudgetStatus();

            label_Total_Expenses.Text = totalExpenses.ToString("C"); //Display the results on the form
            label_Remaining_Income.Text = remainingIncome.ToString("C");
            label_Savings_Percent.Text = savingsPercentage.ToString("0.00") + "%";
            label_Budget_Status.Text = budgetStatus;
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            textBox_Income.Clear(); //Clear the input fields
            textBox_Rent.Clear();
            textBox_Utilities.Clear();
            textBox_Food.Clear();
            textBox_Transportation.Clear();
            textBox_Entertainment.Clear();

            label_Total_Expenses.Text = "$0.00"; //Reset the results labels to their default values
            label_Remaining_Income.Text = "$0.00";
            label_Savings_Percent.Text = "0.00%";
            label_Budget_Status.Text = "Waiting for Input...";

            textBox_Income.Focus(); //Set the focus back to the first input field for convenience
        }

        private void Button_Export_Click(object sender, EventArgs e)
        {
            try
            {   //Try to open a SaveFileDialog
                SaveFileDialog saveFileDialog = new SaveFileDialog();

                saveFileDialog.Filter = "Text Files (*.txt)|*.txt";
                saveFileDialog.Title = "Save Budget Report";
                saveFileDialog.FileName = "BudgetReport.txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK) //If successful, write the data to a txt file
                {
                    using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                    {
                        writer.WriteLine("PERSONAL BUDGET REPORT");
                        writer.WriteLine("----------------------");
                        writer.WriteLine();

                        writer.WriteLine($"Monthly Income: {textBox_Income.Text}");
                        writer.WriteLine($"Rent / Mortgage: {textBox_Rent.Text}");
                        writer.WriteLine($"Utilities: {textBox_Utilities.Text}");
                        writer.WriteLine($"Food: {textBox_Food.Text}");
                        writer.WriteLine($"Transportation: {textBox_Transportation.Text}");
                        writer.WriteLine($"Entertainment: {textBox_Entertainment.Text}");

                        writer.WriteLine();
                        writer.WriteLine("CALCULATED RESULTS");
                        writer.WriteLine("------------------");

                        writer.WriteLine($"Total Expenses: {label_Total_Expenses.Text}");
                        writer.WriteLine($"Remaining Income: {label_Remaining_Income.Text}");
                        writer.WriteLine($"Savings Percent: {label_Savings_Percent.Text}");
                        writer.WriteLine($"Budget Status: {label_Budget_Status.Text}");
                    }

                    MessageBox.Show(
                        "Budget report exported successfully!",
                        "Export Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) //If there was an error, show the error
            {
                MessageBox.Show(
                    "Error exporting file:\n" + ex.Message,
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

    }
}
