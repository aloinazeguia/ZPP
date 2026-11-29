using BerzeroTxat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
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
using ZerbitzariaTxat;
using System.ComponentModel;
using static BerzeroTxat.Txata;



namespace ZerbitzariaTxat
{
    /// <summary>
    /// Interaction logic for HasierakoLehioa.xaml
    /// </summary>
    public partial class HasierakoLehioa : Window
    {
        private TcpListener listenerZer;
        private Thread entzuteThread;
        private bool martxan = false;
        private List<TcpClient> konenktatutakoBezeroak = new List<TcpClient>();

        private readonly object locckBerezorakZerrenda = new object();
        private readonly object lockTxata = new object();

        private const int ServerPort = 2000;
        

        public HasierakoLehioa()
        {
            InitializeComponent();
        }

        private void btnArrancar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                listenerZer = new TcpListener(IPAddress.Parse("127.0.0.1"), ServerPort);
                listenerZer.Start();
                martxan = true;

                btnArrancar.IsEnabled = false;
                btnArrancar.Content = "Zerbitzaria piztuta...";
                btnParar.IsEnabled = true;
                txtTxata.AppendText("Zerbitzaria martxan dago.\n");

                Console.WriteLine("Zerbitzaria martxan dago.");


                entzuteThread = new Thread(EntzunKonexioak);
                entzuteThread.IsBackground = true;
                entzuteThread.Start();
                MessageBox.Show("Zerbitzaria martxan dago.");

                //BezeroLehioa ireki probak egiteko
                BerzeroTxat.Txata bezeroa = new BerzeroTxat.Txata();
                bezeroa.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errorea zerbitzaria pizterakoan: {ex.Message}");

            }
        }
        private void Window_Closing(object sender, CancelEventArgs e)
        {
            ItxiZerbitzaria();
        }

        private void btnParar_Click(object sender, RoutedEventArgs e)
        {
            ItxiZerbitzaria();
        }
        private void EntzunKonexioak()
        {
            while (martxan)
            {
                try
                {
                    TcpClient bezeroBerria = listenerZer.AcceptTcpClient();

                    // Egiaztatu ea 5 bezero baino gehiago dauden
                    lock (locckBerezorakZerrenda)
                    {
                        konenktatutakoBezeroak.Add(bezeroBerria);
                    }
                    Dispatcher.Invoke(() =>
                    {
                        txtTxata.AppendText($"Bezero berria konektatu da {ServerPort} portuan.");
                        txtNumeroClientes.Text = konenktatutakoBezeroak.Count.ToString();

                    });

                    Thread bezeroHaria = new Thread(() => KudeatuBezeroaKonexioa(bezeroBerria));
                    bezeroHaria.IsBackground = true;
                    bezeroHaria.Start();
                }
                catch (SocketException)
                {
                    // Zerbitzaria gelditzean AcceptTcpClient-ek salbuespena botatzen du; normala da
                    break;
                }
                catch (Exception)
                {
                    if (!martxan) break;
                }
            }
        }
        private void KudeatuBezeroaKonexioa(TcpClient bezeroaBerria)
        {
            try
            {
                NetworkStream stream = bezeroaBerria.GetStream();
                byte[] buffer = new byte[1024];
                while(martxan && stream.Read(buffer,0, buffer.Length) != 0) { }
                

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errorea bezeroa kudeatzerakoan: {ex.Message}");
            }
        }
        private void ItxiZerbitzaria()
        {
            if (!martxan) return;
            martxan = false;
            listenerZer.Stop();
            lock (locckBerezorakZerrenda)
            {
                foreach (var bezeroa in konenktatutakoBezeroak)
                {
                    bezeroa.Close();
                    
                }
                konenktatutakoBezeroak.Clear();
            }
            Dispatcher.Invoke(() =>
            {
                txtTxata.AppendText("Zerbitzaria gelditu da.\n");
                txtNumeroClientes.Text = "0";
                btnArrancar.IsEnabled = true;
                btnArrancar.Content = "Piztu Zerbitzaria";
                btnParar.IsEnabled = false;
            });
        }
    }
}
