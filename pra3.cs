using System;

namespace ExpenseTrackingModule
{
    class Expense
    {
        private string category;
        private double amount;

        // Constructor
        public Expense(string category, double amount)
        {
            this.category = category;
            this.amount = amount;
        }

        public void DisplayExpense()
        {
            Console.WriteLine("Category : " + category);
            Console.WriteLine("Amount   : ₹" + amount);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("===== Expense Tracking Module =====");

                Console.Write("Enter expense category: ");
                string category = Console.ReadLine();

                Console.Write("Enter expense amount: ");
                double amount = Convert.ToDouble(Console.ReadLine());

                // Validate amount
                if (amount <= 0)
                {
                    throw new ArgumentException(
                        "Expense amount must be greater than zero.");
                }

                Expense expense = new Expense(category, amount);

                Console.WriteLine("\n--- Expense Details ---");
                expense.DisplayExpense();
            }
            catch (FormatException)
            {
                Console.WriteLine(
                    "Error: Please enter a valid numeric amount.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nExpense tracking operation completed.");
            }

            Console.ReadLine();
        }
    }
}