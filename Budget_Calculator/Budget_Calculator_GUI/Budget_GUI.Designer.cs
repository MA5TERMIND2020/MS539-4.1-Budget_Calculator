namespace Budget_Calculator_GUI
{
    partial class Budget_GUI
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label_Title = new Label();
            label_Income = new Label();
            textBox_Income = new TextBox();
            label_Rent = new Label();
            textBox_Rent = new TextBox();
            label_Utilities = new Label();
            textBox_Utilities = new TextBox();
            label_Food = new Label();
            textBox_Food = new TextBox();
            label_Transportation = new Label();
            textBox_Transportation = new TextBox();
            label_Entertainment = new Label();
            textBox_Entertainment = new TextBox();
            button_Calculate = new Button();
            label_Total_Expenses_text = new Label();
            label_Remaining_Income_text = new Label();
            label_Savings_Percent_text = new Label();
            label_Budget_Status_text = new Label();
            label_Total_Expenses = new Label();
            label_Remaining_Income = new Label();
            label_Savings_Percent = new Label();
            label_Budget_Status = new Label();
            button_Clear = new Button();
            pictureBox_Financial_Bliss = new PictureBox();
            Button_Export = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox_Financial_Bliss).BeginInit();
            SuspendLayout();
            // 
            // label_Title
            // 
            label_Title.AutoSize = true;
            label_Title.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_Title.Location = new Point(469, 34);
            label_Title.Name = "label_Title";
            label_Title.Size = new Size(279, 30);
            label_Title.TabIndex = 0;
            label_Title.Text = "Monthly Budget Calculator";
            // 
            // label_Income
            // 
            label_Income.AutoSize = true;
            label_Income.Location = new Point(70, 110);
            label_Income.Name = "label_Income";
            label_Income.Size = new Size(95, 15);
            label_Income.TabIndex = 1;
            label_Income.Text = "Monthly Income";
            // 
            // textBox_Income
            // 
            textBox_Income.Location = new Point(220, 110);
            textBox_Income.Name = "textBox_Income";
            textBox_Income.Size = new Size(100, 23);
            textBox_Income.TabIndex = 2;
            // 
            // label_Rent
            // 
            label_Rent.AutoSize = true;
            label_Rent.Location = new Point(70, 175);
            label_Rent.Name = "label_Rent";
            label_Rent.Size = new Size(94, 15);
            label_Rent.TabIndex = 3;
            label_Rent.Text = "Rent / Mortgage";
            // 
            // textBox_Rent
            // 
            textBox_Rent.Location = new Point(220, 175);
            textBox_Rent.Name = "textBox_Rent";
            textBox_Rent.Size = new Size(100, 23);
            textBox_Rent.TabIndex = 4;
            // 
            // label_Utilities
            // 
            label_Utilities.AutoSize = true;
            label_Utilities.Location = new Point(70, 233);
            label_Utilities.Name = "label_Utilities";
            label_Utilities.Size = new Size(46, 15);
            label_Utilities.TabIndex = 5;
            label_Utilities.Text = "Utilities";
            // 
            // textBox_Utilities
            // 
            textBox_Utilities.Location = new Point(220, 233);
            textBox_Utilities.Name = "textBox_Utilities";
            textBox_Utilities.Size = new Size(100, 23);
            textBox_Utilities.TabIndex = 6;
            // 
            // label_Food
            // 
            label_Food.AutoSize = true;
            label_Food.Location = new Point(70, 286);
            label_Food.Name = "label_Food";
            label_Food.Size = new Size(34, 15);
            label_Food.TabIndex = 7;
            label_Food.Text = "Food";
            // 
            // textBox_Food
            // 
            textBox_Food.Location = new Point(220, 286);
            textBox_Food.Name = "textBox_Food";
            textBox_Food.Size = new Size(100, 23);
            textBox_Food.TabIndex = 8;
            // 
            // label_Transportation
            // 
            label_Transportation.AutoSize = true;
            label_Transportation.Location = new Point(70, 338);
            label_Transportation.Name = "label_Transportation";
            label_Transportation.Size = new Size(84, 15);
            label_Transportation.TabIndex = 9;
            label_Transportation.Text = "Transportation";
            // 
            // textBox_Transportation
            // 
            textBox_Transportation.Location = new Point(220, 338);
            textBox_Transportation.Name = "textBox_Transportation";
            textBox_Transportation.Size = new Size(100, 23);
            textBox_Transportation.TabIndex = 10;
            // 
            // label_Entertainment
            // 
            label_Entertainment.AutoSize = true;
            label_Entertainment.Location = new Point(70, 393);
            label_Entertainment.Name = "label_Entertainment";
            label_Entertainment.Size = new Size(82, 15);
            label_Entertainment.TabIndex = 11;
            label_Entertainment.Text = "Entertainment";
            // 
            // textBox_Entertainment
            // 
            textBox_Entertainment.Location = new Point(220, 393);
            textBox_Entertainment.Name = "textBox_Entertainment";
            textBox_Entertainment.Size = new Size(100, 23);
            textBox_Entertainment.TabIndex = 12;
            // 
            // button_Calculate
            // 
            button_Calculate.Location = new Point(150, 471);
            button_Calculate.Name = "button_Calculate";
            button_Calculate.Size = new Size(75, 23);
            button_Calculate.TabIndex = 13;
            button_Calculate.Text = "Calculate Budget";
            button_Calculate.UseVisualStyleBackColor = true;
            button_Calculate.Click += button_Calculate_Click;
            // 
            // label_Total_Expenses_text
            // 
            label_Total_Expenses_text.AutoSize = true;
            label_Total_Expenses_text.Location = new Point(609, 110);
            label_Total_Expenses_text.Name = "label_Total_Expenses_text";
            label_Total_Expenses_text.Size = new Size(86, 15);
            label_Total_Expenses_text.TabIndex = 14;
            label_Total_Expenses_text.Text = "Total Expenses:";
            // 
            // label_Remaining_Income_text
            // 
            label_Remaining_Income_text.AutoSize = true;
            label_Remaining_Income_text.Location = new Point(609, 151);
            label_Remaining_Income_text.Name = "label_Remaining_Income_text";
            label_Remaining_Income_text.Size = new Size(110, 15);
            label_Remaining_Income_text.TabIndex = 15;
            label_Remaining_Income_text.Text = "Remaining Income:";
            // 
            // label_Savings_Percent_text
            // 
            label_Savings_Percent_text.AutoSize = true;
            label_Savings_Percent_text.Location = new Point(609, 197);
            label_Savings_Percent_text.Name = "label_Savings_Percent_text";
            label_Savings_Percent_text.Size = new Size(93, 15);
            label_Savings_Percent_text.TabIndex = 16;
            label_Savings_Percent_text.Text = "Savings Percent:";
            // 
            // label_Budget_Status_text
            // 
            label_Budget_Status_text.AutoSize = true;
            label_Budget_Status_text.Location = new Point(609, 236);
            label_Budget_Status_text.Name = "label_Budget_Status_text";
            label_Budget_Status_text.Size = new Size(83, 15);
            label_Budget_Status_text.TabIndex = 17;
            label_Budget_Status_text.Text = "Budget Status:";
            // 
            // label_Total_Expenses
            // 
            label_Total_Expenses.AutoSize = true;
            label_Total_Expenses.Location = new Point(745, 113);
            label_Total_Expenses.Name = "label_Total_Expenses";
            label_Total_Expenses.Size = new Size(34, 15);
            label_Total_Expenses.TabIndex = 18;
            label_Total_Expenses.Text = "$0.00";
            // 
            // label_Remaining_Income
            // 
            label_Remaining_Income.AutoSize = true;
            label_Remaining_Income.Location = new Point(745, 151);
            label_Remaining_Income.Name = "label_Remaining_Income";
            label_Remaining_Income.Size = new Size(34, 15);
            label_Remaining_Income.TabIndex = 19;
            label_Remaining_Income.Text = "$0.00";
            // 
            // label_Savings_Percent
            // 
            label_Savings_Percent.AutoSize = true;
            label_Savings_Percent.Location = new Point(745, 197);
            label_Savings_Percent.Name = "label_Savings_Percent";
            label_Savings_Percent.Size = new Size(38, 15);
            label_Savings_Percent.TabIndex = 20;
            label_Savings_Percent.Text = "0.00%";
            // 
            // label_Budget_Status
            // 
            label_Budget_Status.AutoSize = true;
            label_Budget_Status.Location = new Point(745, 241);
            label_Budget_Status.Name = "label_Budget_Status";
            label_Budget_Status.Size = new Size(106, 15);
            label_Budget_Status.TabIndex = 21;
            label_Budget_Status.Text = "Waiting for Input...";
            // 
            // button_Clear
            // 
            button_Clear.Location = new Point(245, 471);
            button_Clear.Name = "button_Clear";
            button_Clear.Size = new Size(75, 23);
            button_Clear.TabIndex = 22;
            button_Clear.Text = "Clear";
            button_Clear.UseVisualStyleBackColor = true;
            button_Clear.Click += button_Clear_Click;
            // 
            // pictureBox_Financial_Bliss
            // 
            pictureBox_Financial_Bliss.BackgroundImage = Properties.Resources.Financial_Bliss;
            pictureBox_Financial_Bliss.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox_Financial_Bliss.BorderStyle = BorderStyle.Fixed3D;
            pictureBox_Financial_Bliss.Location = new Point(367, 286);
            pictureBox_Financial_Bliss.Name = "pictureBox_Financial_Bliss";
            pictureBox_Financial_Bliss.Size = new Size(587, 350);
            pictureBox_Financial_Bliss.TabIndex = 23;
            pictureBox_Financial_Bliss.TabStop = false;
            // 
            // Button_Export
            // 
            Button_Export.Location = new Point(179, 523);
            Button_Export.Name = "Button_Export";
            Button_Export.Size = new Size(141, 23);
            Button_Export.TabIndex = 24;
            Button_Export.Text = "Export a Report";
            Button_Export.UseVisualStyleBackColor = true;
            Button_Export.Click += this.Button_Export_Click;
            // 
            // Budget_GUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1152, 638);
            Controls.Add(Button_Export);
            Controls.Add(pictureBox_Financial_Bliss);
            Controls.Add(button_Clear);
            Controls.Add(label_Budget_Status);
            Controls.Add(label_Savings_Percent);
            Controls.Add(label_Remaining_Income);
            Controls.Add(label_Total_Expenses);
            Controls.Add(label_Budget_Status_text);
            Controls.Add(label_Savings_Percent_text);
            Controls.Add(label_Remaining_Income_text);
            Controls.Add(label_Total_Expenses_text);
            Controls.Add(button_Calculate);
            Controls.Add(textBox_Entertainment);
            Controls.Add(label_Entertainment);
            Controls.Add(textBox_Transportation);
            Controls.Add(label_Transportation);
            Controls.Add(textBox_Food);
            Controls.Add(label_Food);
            Controls.Add(textBox_Utilities);
            Controls.Add(label_Utilities);
            Controls.Add(textBox_Rent);
            Controls.Add(label_Rent);
            Controls.Add(textBox_Income);
            Controls.Add(label_Income);
            Controls.Add(label_Title);
            Name = "Budget_GUI";
            Text = "Personal Budget Calculator";
            Load += Budget_GUI_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox_Financial_Bliss).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_Title;
        private Label label_Income;
        private TextBox textBox_Income;
        private Label label_Rent;
        private TextBox textBox_Rent;
        private Label label_Utilities;
        private TextBox textBox_Utilities;
        private Label label_Food;
        private TextBox textBox_Food;
        private Label label_Transportation;
        private TextBox textBox_Transportation;
        private Label label_Entertainment;
        private TextBox textBox_Entertainment;
        private Button button_Calculate;
        private Label label_Total_Expenses_text;
        private Label label_Remaining_Income_text;
        private Label label_Savings_Percent_text;
        private Label label_Budget_Status_text;
        private Label label_Total_Expenses;
        private Label label_Remaining_Income;
        private Label label_Savings_Percent;
        private Label label_Budget_Status;
        private Button button_Clear;
        private PictureBox pictureBox_Financial_Bliss;
        private Button Button_Export;
    }
}
