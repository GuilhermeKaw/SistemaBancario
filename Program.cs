namespace SistemaBancario
{
    public class Program
    {
        public static void EnviarEmail(string msg)
        {
            Console.WriteLine("Enviando E-mail: " + msg);
        }

        public static void EnviarSMS(string msg)
        {
            Console.WriteLine("Enviando SMS: " + msg);
        }

        public static void Main()
        {
            // Criação da conta
            ContaBancaria conta = new ContaBancaria("Guilherme Kawan", 2000, 500);

            Console.WriteLine("Saldo inicial: " + conta.Saldo);
            Console.WriteLine();

            // Situação 1 – saque de 300 com Email
            Console.WriteLine("Situação 1 – saque de 300 com Email");
            conta.Sacar(300, EnviarEmail);
            Console.WriteLine();

            // Situação 2 – saque de 1500 com Email
            Console.WriteLine("Situação 2 – saque de 1500 com Email");
            conta.Sacar(1500, EnviarEmail);
            Console.WriteLine();

            // Situação 3 – saque de 1000 com SMS
            Console.WriteLine("Situação 3 – saque de 1000 com SMS");
            conta.Sacar(1000, EnviarSMS);
            Console.WriteLine();

            // Situação 4 – depósito
            Console.WriteLine("Situação 4 – depósito");
            conta.Depositar(500);
            Console.WriteLine();

            Console.WriteLine("Saldo final: " + conta.Saldo);
            Console.ReadKey();
        }
    }
}
