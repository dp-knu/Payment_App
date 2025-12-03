using Payment_App.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Payment_App
{
    public partial class MainWindow : Window
    {
        private readonly List<PaymentBase> payments = new();

        public MainWindow()
        {
            InitializeComponent();
            cmbType.SelectionChanged += (s, e) => UpdatePanels();
            UpdatePanels();
        }

        private void UpdatePanels()
        {
            panelCard.Visibility = cmbType.SelectedIndex == 0 ? Visibility.Visible : Visibility.Collapsed;
            panelPayPal.Visibility = cmbType.SelectedIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Txt_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox tb && tb.Foreground == Brushes.Gray)
            {
                tb.Text = "";
                tb.Foreground = Brushes.Black;
            }
        }

        private void Txt_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox tb && string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = tb.Tag?.ToString() ?? "";
                tb.Foreground = Brushes.Gray;
            }
        }

        private void ExecutePayment_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(txtAmount.Text, out double amount) || amount <= 0)
                    throw new Exception("Введіть коректну суму!");

                PaymentBase payment = cmbType.SelectedIndex switch
                {
                    0 => new CreditCardPayment(amount, txtCardNumber.Text),
                    1 => new PayPalPayment(amount, txtEmail.Text),
                    2 => new DirectPayment(amount),
                    _ => throw new Exception("Оберіть тип платежу")
                };

                payments.Add(payment);
                RefreshList();
                tbResult.Text = $"Успішно виконано!\n{payment.GetPaymentInfo()}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RefreshList()
        {
            lvPayments.Items.Clear();

            foreach (var p in payments)
            {
                double fee = p is IFeeCalculable f ? f.CalculateFee(p.Amount) : 0.0;
                double cashback = p is ICashbackProvider c ? c.CalculateCashback(p.Amount) : 0.0;

                string type = p switch
                {
                    CreditCardPayment => "Кредитна картка",
                    PayPalPayment => "PayPal",
                    DirectPayment => "Прямий платіж (без комісії)",
                    _ => "Невідомо"
                };

                lvPayments.Items.Add(new
                {
                    Type = type,
                    Amount = $"{p.Amount:F2} грн",
                    Fee = $"{fee:F2} грн",
                    Cashback = $"{cashback:F2} грн",
                    Info = p.GetPaymentInfo()
                });
            }

            double totalCashback = payments.OfType<ICashbackProvider>().Sum(p => p.CalculateCashback(p.Amount));
            double totalFee = payments.OfType<IFeeCalculable>().Sum(p => p.CalculateFee(p.Amount));

            tbResult.Text += $"\n\nВсього кешбеку: {totalCashback:F2} грн";
            tbResult.Text += $"\nВсього комісій: {totalFee:F2} грн";
        }
    }
}