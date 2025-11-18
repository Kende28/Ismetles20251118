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

namespace Ismetles
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		List<string> nevek = new List<string>() { "Dzsaffar", "LSzultan", "Atatürk", "Senf", "Szulejmán" };
		List<string> kihivasok = new List<string>() { "Iszappakolás", "Barackevés", "Vízivás", "Seprűkihívás", "Viccmesélés" };
		public MainWindow()
		{
			InitializeComponent();
			ListboxokFeltoltese();
		}

		private void ListboxokFeltoltese()
		{
			lb_szultan.ItemsSource = nevek;
			lb_kihivas.ItemsSource = kihivasok;
		}

		private void btn_bevitel_Click(object sender, RoutedEventArgs e)
		{
			string adat = tb_muvelet.Text;
			string[] reszek = adat.Split(" ");
			int elso = int.Parse(reszek[0]);
			string muveletiJel = reszek[1];
			int masodik = int.Parse(reszek[2]);
			tb_muvelet.Text = "";
			string eredmeny = "Eredmény: ";
			switch (muveletiJel)
			{
				case "+":
					eredmeny += elso + masodik;
					break;
				case "-":
					eredmeny += elso - masodik;
					break;
				case "*":
					eredmeny += elso * masodik;
					break;
				case "/":
					if (masodik != 0)
					{
						eredmeny += elso / masodik;
					}
					else
					{
						eredmeny = "Nem értelmezhető";
						MessageBox.Show("Nullával nem osztunk", "FIGYELMEZTETÉS", MessageBoxButton.OK, MessageBoxImage.Error);
					}
					break;
				default:
					eredmeny = "Helytelen beviteli adatok";
					break;
			}

			lb_eredmeny.Content = eredmeny;
		}

		private void tb_szultan_GotFocus(object sender, RoutedEventArgs e)
		{
			var tb = sender as TextBox;
			if (tb != null && (tb.Text == "Új szultán" || tb.Text == "Új kihívás"))
			{
				tb.Clear();
			}
		}

		private void btn_adatbevitel_Click(object sender, RoutedEventArgs e)
		{
			string szultan = tb_szultan.Text;
			string kihivas = tb_kihivas.Text;
			tb_szultan.Clear();
			tb_kihivas.Clear();

			if (!string.IsNullOrEmpty(szultan) && szultan != "Új szultán")
			{
				nevek.Add(szultan);
				lb_szultan.Items.Refresh();
			}
			if (!string.IsNullOrEmpty(kihivas) && kihivas != "Új kihívás")
			{
				kihivasok.Add(kihivas);
				lb_kihivas.Items.Refresh();
			}
		}

		private void btn_torles_Click(object sender, RoutedEventArgs e)
		{
			List<string> torlendoKihivasok = lb_kihivas.SelectedItems.Cast<string>().ToList();
			List<string> torlendoSzultanok = lb_szultan.SelectedItems.Cast<string>().ToList();
			foreach (var item in torlendoKihivasok)
			{
				MessageBoxResult IgenNem = MessageBox.Show($"Biztosan törli a {item} elemet?", "FIGYELEM", MessageBoxButton.YesNo, MessageBoxImage.Warning);
				if (IgenNem == MessageBoxResult.Yes)
				{
					kihivasok.Remove(item);
					lb_kihivas.Items.Refresh();
				}
			}
			foreach (var item in torlendoSzultanok)
			{
				MessageBoxResult IgenNem = MessageBox.Show($"Biztosan törli a {item} elemet?", "FIGYELEM", MessageBoxButton.YesNo, MessageBoxImage.Warning);
				if (IgenNem == MessageBoxResult.Yes)
				{
					nevek.Remove(item);
					lb_szultan.Items.Refresh();
				}
			}
		}
	}
}