using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Calcu
{
    public partial class MainWindow : Window
    {
        private double _valeurActuelle = 0;
        private string _operateur = "";
        private bool _resetDisplay = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BTN_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            string content = btn.Content.ToString();

            if (_resetDisplay)
            {
                TB_Display.Text = "";
                _resetDisplay = false;
            }

            TB_Display.Text += content;
        }

        // Opérateurs
        private void Operateur_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            _operateur = btn.Content.ToString();

            if (double.TryParse(TB_Display.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double val))
                _valeurActuelle = val;

            _resetDisplay = true;
        }

        // BTN égal
        private void BTN_Egal_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(TB_Display.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out double val2))
            {
                TB_Display.Text = "Erreur";
                return;
            }

            try
            {
                switch (_operateur)
                {
                    case "+": _valeurActuelle += val2; break;
                    case "-": _valeurActuelle -= val2; break;
                    case "*": _valeurActuelle *= val2; break;
                    case "/":
                        if (val2 == 0) throw new DivideByZeroException();
                        _valeurActuelle /= val2;
                        break;
                    case "√":
                        if (_valeurActuelle < 0) throw new Exception("Racine négative");
                        _valeurActuelle = Math.Sqrt(_valeurActuelle);
                        break;
                    case "x²":
                        _valeurActuelle = Math.Pow(_valeurActuelle, 2);
                        break;
                    case "Log":
                        if (_valeurActuelle <= 0) throw new Exception("Log invalide");
                        _valeurActuelle = Math.Log10(_valeurActuelle);
                        break;
                }

                TB_Display.Text = _valeurActuelle.ToString(CultureInfo.CurrentCulture);
            }
            catch (DivideByZeroException)
            {
                TB_Display.Text = "Erreur : /0";
            }
            catch (Exception ex)
            {
                TB_Display.Text = "Erreur : " + ex.Message;
            }

            _resetDisplay = true;
        }

        // Effacer
        private void BTN_Clear_Click(object sender, RoutedEventArgs e)
        {
            TB_Display.Text = "";
            _valeurActuelle = 0;
            _operateur = "";
        }
    }
}
