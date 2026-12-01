namespace ClassObjectMethods
{
    public class Calculator
    {
        public string PrintWelcome()
        {
            return "Welcome to the Calculator!";
        }
        public int Add(int a, int b)
        {
            return a + b;
        }
        public int Multiply(int a, int b=1)
        {
            return a * b;
        }
        
    }
}