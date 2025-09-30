using MySql.Data.MySqlClient;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UgyfelMegrendelesek
{
	public partial class MainWindow : Window
	{
		private string kapcsolatString = "" +
			"server=localhost;" +
			"user=root;" +
			"database=shop;" +
			"password=;";
		public MainWindow()
		{
			InitializeComponent();
			Betoltes();
		}
		private void Betoltes()
		{
			try
			{
				using var kapcsolat = new MySqlConnection(kapcsolatString);
				kapcsolat.Open();

				string sql = @"
				SELECT 
  o.Id AS RendelésAzonosító, 
  c.Name AS Vásárló, 
  c.Email AS Email, 
  c.IsActive AS ÜgyfélStátusz, 
  o.Product AS Termék, 
  o.Quantity AS Mennyiség, 
  NULLIF(o.OrderDate, '0000-00-00 00:00:00') AS RendelésDátum, 
  o.Delivered AS Kiszállítva 
FROM Customers c 
LEFT JOIN Orders o ON o.CustomerId = c.Id;
";

				using var adapter = new MySqlDataAdapter(sql, kapcsolat);
				var tabla = new DataTable();
				adapter.Fill(tabla);

				dataGridUgyfelRendelesek.ItemsSource = tabla.DefaultView;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hiba történt:\n" + ex.Message,
					"Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void NewEnrollmentsWindowOpen(object sender, RoutedEventArgs e)
		{
			var ablak = new NewEnrollmentsWindow(kapcsolatString);
			ablak.Owner = this;
			ablak.ShowDialog();
			Betoltes();
		}
	}
}