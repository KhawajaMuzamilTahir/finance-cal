namespace finance_cal.Models
{
    public class LoanModel
    {
        public double LoanAmount { get; set; }
        public double InterestRate { get; set; } // Annual interest rate in percent
        public int LoanTerm { get; set; } // Loan term in years

        public double MonthlyPayment
        {
            get
            {
                double r = InterestRate / 100 / 12;
                int n = LoanTerm * 12;
                return (LoanAmount * r) / (1 - Math.Pow(1 + r, -n));
            }
        }

        public double TotalPayment => MonthlyPayment * LoanTerm * 12;
        public double TotalInterest => TotalPayment - LoanAmount;
    }
}
