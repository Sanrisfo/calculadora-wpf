using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PrimeraInterfaz
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        }
        string numeroConcatenado ="";
        string primerNumero = "";
        string segundoNumero = "";
        string operacion = "";
        bool calculoTerminado = false;
        private void ButtonClick(object sender, RoutedEventArgs e)
        {
            if (calculoTerminado == true)
            {
                numeroConcatenado = "";
                calculoTerminado = false;
            }
                
            Button numeroIngresado = (Button)sender;
            numeroConcatenado = string.Concat(numeroConcatenado, numeroIngresado.Content.ToString());
            ActualizarPantalla(numeroConcatenado);
        }
        private void Clear(object sender, RoutedEventArgs e)
        {
            numeroConcatenado = "";
            primerNumero = "";
            segundoNumero = "";
            operacion = "";
            calculoTerminado = false;
            ActualizarOperador("");
            ActualizarPantalla("0");
        }

        private void Undo(object sender, RoutedEventArgs e)
        {
            if(numeroConcatenado.Length > 1)
            {
                numeroConcatenado = numeroConcatenado.Remove(numeroConcatenado.Length - 1);
                ActualizarPantalla(numeroConcatenado);
            }
            else if (numeroConcatenado.Length == 1)
            {
                numeroConcatenado = "";
                ActualizarPantalla("0");
            }
        }

        private void Punto(object sender, RoutedEventArgs e)
        {
            if (calculoTerminado == true)
            {
                numeroConcatenado = "";
                calculoTerminado = false;
            }

            if (numeroConcatenado.Length == 0)
                numeroConcatenado = "0.";
            
            else if (!numeroConcatenado.Contains("."))
                numeroConcatenado = string.Concat(numeroConcatenado, ".");

            ActualizarPantalla(numeroConcatenado);
        }
        private void ActualizarPantalla(string mostrar)
        {
            Pantalla.Text = mostrar;
        }
        private void ActualizarOperador(string simboloOperador)
        {
            Operador.Text = simboloOperador;
        }

        private void OperacionAritmetica(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(numeroConcatenado) && string.IsNullOrEmpty(primerNumero))
                primerNumero = "0";

            else if (!string.IsNullOrEmpty(numeroConcatenado))
                primerNumero = numeroConcatenado;

            if (calculoTerminado == true)
            {
                calculoTerminado = false;
            }
            
            numeroConcatenado = "";
            Button operacionBoton = (Button)sender;
            operacion = operacionBoton.Content.ToString();
            ActualizarOperador(operacion);
        }

        private void Igual(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(primerNumero) || string.IsNullOrEmpty(numeroConcatenado))
                return;

            segundoNumero = numeroConcatenado;
            double num1 = double.Parse(primerNumero);
            double num2 = double.Parse(segundoNumero);
            double resultado = 0;

            switch (operacion)
            {
                case "+":
                    resultado = num1 + num2;
                    break;
                case "-":
                    resultado = num1 - num2;
                    break;
                case "/":
                    if (num2 == 0)
                    {
                        numeroConcatenado = "";
                        primerNumero = "";
                        segundoNumero = "";
                        operacion = "";
                        ActualizarOperador("");
                        ActualizarPantalla("Error");
                        return;
                    }
                    
                    resultado = num1 / num2;
                    break;
                case "x":
                    resultado = num1 * num2;
                    break;
            }
            numeroConcatenado = resultado.ToString();
            primerNumero = "";
            operacion = "";
            ActualizarOperador("");
            ActualizarPantalla(numeroConcatenado);
            calculoTerminado = true;
        }
    }
}
