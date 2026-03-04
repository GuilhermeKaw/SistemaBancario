using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBancario
{
    public delegate void NotificacaoAlerta(string mensagem);
    public class Sistema
    {
        #region Alerta

        public void Notificar(NotificacaoAlerta notificacao, string mensagem)
        {
            Console.WriteLine("Notificação de Alerta: " + mensagem);
        }
        #endregion
    }

    public class ContaBancaria
    {
        private string _titular;
        private double _saldo;
        private double _limiteExtra;

        public string Titular
        {
            get { return _titular; }
            set { _titular = value; }
        }

        public double Saldo
        {
            get { return _saldo; }
            private set { _saldo = value; }
        }

        public double LimiteExtra
        {
            get { return _limiteExtra; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Erro: Limite extra não pode ser negativo.");
                    _limiteExtra = 0;
                }
                else
                {
                    _limiteExtra = value;
                }
            }
        }

        public ContaBancaria(string titular, double saldoInicial, double limiteExtra)
        {
            Titular = titular;
            Saldo = saldoInicial;
            LimiteExtra = limiteExtra;
        }
        public void Depositar(double valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
                Console.WriteLine($"Depósito de R$ {valor} realizado com sucesso.");
            }
        }

        public void Sacar(double valor, NotificacaoAlerta alerta)
        {
            if (valor <= 0)
            {
                Console.WriteLine("Valor inválido para saque.");
                return;
            }

            if (Saldo + LimiteExtra >= valor)
            {
                Saldo -= valor;
                Console.WriteLine($"Saque de R$ {valor} realizado com sucesso.");

                if (valor > 1000 || Saldo < 0)
                {
                    alerta?.Invoke(
                        $"ALERTA: Saque de alto valor ou uso de limite detectado na conta de {Titular}."
                    );
                }
            }
            else
            {
                Console.WriteLine("Saldo insuficiente.");
            }
        }
    }
}