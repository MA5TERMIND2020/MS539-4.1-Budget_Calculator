namespace Budget_Calculator_Engine
{
    public class Budget_Calculator
    {
        private decimal monthlyIncome; //Create variables------------------------------------
        private decimal rent;
        private decimal utilities;
        private decimal food;
        private decimal transportation;
        private decimal entertainment;

        public decimal MonthlyIncome //Create getters and setters-----------------------------
        {
            get { return monthlyIncome; }
            set { monthlyIncome = value; }
        }

        public decimal Rent
        {
            get { return rent; }
            set { rent = value; }
        }

        public decimal Utilities
        {
            get { return utilities; }
            set { utilities = value; }
        }

        public decimal Food
        {
            get { return food; }
            set { food = value; }
        }

        public decimal Transportation
        {
            get { return transportation; }
            set { transportation = value; }
        }

        public decimal Entertainment
        {
            get { return entertainment; }
            set { entertainment = value; }
        }

        public decimal CalculateTotalExpenses() //Functions to calculate the budget data--------------
        {
            return rent + utilities + food + transportation + entertainment;
        }

        public decimal CalculateRemainingIncome()
        {
            return monthlyIncome - CalculateTotalExpenses();
        }

        public decimal CalculateSavingsPercentage()
        {
            if (monthlyIncome <= 0)
            {
                return 0;
            }

            return (CalculateRemainingIncome() / monthlyIncome) * 100;
        }

        public string GetBudgetStatus()
        {
            decimal remainingIncome = CalculateRemainingIncome();

            if (remainingIncome > 0)
            {
                return "You are within budget. Great job!";
            }
            else if (remainingIncome == 0)
            {
                return "You broke even. Not bad, but see if you can find ways to save a little more.";
            }
            else
            {
                return "You are over budget. Consider reducing your expenses or look for ways to bring in more income this month.";
            }
        }
    }
}
