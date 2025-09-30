using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace UgyfelMegrendelesek
{
	public partial class NewEnrollmentsWindow : Window
	{
		private string kapcsolat1;

		public NewEnrollmentsWindow(string kapcsolatString)
		{
			InitializeComponent();
			kapcsolat1 = kapcsolatString;
			Betoltes();
		}

		private void Betoltes()
		{
			using var kapcsolat = new MySqlConnection(kapcsolat1);
			kapcsolat.Open();

			try
			{
				string ugyfellekerdezes = "SELECT Id, Name FROM customers;";
				var ugyfeladapter = new MySqlDataAdapter(ugyfellekerdezes, kapcsolat1);
				var ugyfelTabla = new DataTable();
				ugyfeladapter.Fill(ugyfelTabla);
				combougyfel.ItemsSource = ugyfelTabla.DefaultView;
				combougyfel.DisplayMemberPath = "Name";
				combougyfel.SelectedValuePath = "Id";
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hiba történt:\n" + ex.Message,
					"Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void Mentes_Click(object sender, RoutedEventArgs e)
		{
			//Ügyfél kiválasztása
			if (combougyfel.SelectedValue == null)
			{
				MessageBox.Show("Válassz ki egy ügyfelet!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			//Termék neve
			string termekneve = txttermek.Text.Trim();
			if (string.IsNullOrWhiteSpace(termekneve))
			{
				MessageBox.Show("A termék nevét kötelező megadni!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			//Mennyiség
			string mennyisegSzoveg = txtmennyiseg.Text.Trim();
			if (!int.TryParse(mennyisegSzoveg, out int mennyiseg) || mennyiseg <= 0)
			{
				MessageBox.Show("Adj meg egy érvényes, pozitív egész számot mennyiségként!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			//Dátum
			if (!txtDate.SelectedDate.HasValue)
			{
				MessageBox.Show("Válassz ki egy dátumot!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			DateTime datum = txtDate.SelectedDate.Value;
			bool kiszallitva = checkkiszallitva.IsChecked == true;
			int ugyfelId = Convert.ToInt32(combougyfel.SelectedValue);

			try
			{
				using var kapcsolat = new MySqlConnection(kapcsolat1);
				kapcsolat.Open();

				string parancs = @"INSERT INTO orders 
(CustomerId, Product, Quantity, OrderDate, Delivered)
VALUES 
(@customerId, @product, @quantity, @orderDate, @delivered)";

				using var add = new MySqlCommand(parancs, kapcsolat);
				add.Parameters.AddWithValue("@customerId", ugyfelId);
				add.Parameters.AddWithValue("@product", termekneve);
				add.Parameters.AddWithValue("@quantity", mennyiseg);
				add.Parameters.AddWithValue("@orderDate", datum.ToString("yyyy-MM-dd HH:mm:ss"));
				add.Parameters.AddWithValue("@delivered", kiszallitva);

				add.ExecuteNonQuery();

				MessageBox.Show("Sikeres jelentkezés!", "Mentés", MessageBoxButton.OK, MessageBoxImage.Information);
				Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hiba történt:\n" + ex.Message,
					"Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}
	}
}
