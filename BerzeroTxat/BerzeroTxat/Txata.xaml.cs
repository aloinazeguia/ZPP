using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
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

namespace BerzeroTxat
{
    /// <summary>
    /// Interaction logic for BezeroTxat.xaml
    /// </summary>
    public partial class Txata : Window
    {
        private TcpClient bezeroa;
        private Thread entzuteHaria;
        private bool konektatuta = false;

        private const int Port = 2000;
       
        public Txata()
        {
            InitializeComponent();
        }

        private void btnConectar_Click(object sender, RoutedEventArgs e)
        {
            string izena = txtIzena.Text.Trim();
                

            if (string.IsNullOrEmpty(izena))
            {
                MessageBox.Show("Mesedez, sartu izen bat.");
                return;
            }
            if (konektatuta) { return; }
            try
            {
                string serverIp = txtIp.Text.Trim();
                if (string.IsNullOrEmpty(serverIp))
                {
                    MessageBox.Show("Mesedez, sartu zerbitzariaren IP helbidea.");
                    return;
                }

                bezeroa = new TcpClient();
                bezeroa.Connect(IPAddress.Parse(serverIp), Port);
                konektatuta = true;

                txtHistorial.AppendText($"Konektatuta {serverIp}:{Port} helbidean.\n");

                //interfacea eguneratu
                btnConectar.IsEnabled = false;
                btnDesconectar.IsEnabled = true;
                txtIp.IsEnabled = false;
                txtIzena.IsEnabled = false;

                entzuteHaria = new Thread(ZerbitzariraKonektatu);
                entzuteHaria.IsBackground = true;
                entzuteHaria.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errorea konektatzean: {ex.Message}");
            }
        }
        private void Window_Closing(object sender, CancelEventArgs e)
        {
            Deskonektatu();
        }
        private void btnDesconectar_Click(object sender, RoutedEventArgs e)
        {
            Deskonektatu();
            txtHistorial.AppendText("Zerbitzaritik deskonektatu zara." + Environment.NewLine);
        }
        private void ZerbitzariraKonektatu()
        {
            try
            {
                NetworkStream stream = bezeroa.GetStream();
                byte[] buffer = new byte[1024];

                // Zerbitzariak konexioa ixten badu (Parar Server edo "X"), Read-ek 0 itzuliko du
                while (konektatuta && stream.Read(buffer, 0, buffer.Length) != 0)
                {
                    // 2. fasean hemen jasoko dira mezuak
                }
            }
            catch (Exception ex)
            {
                // Zerbitzaria erori edo itxi egin da
                MessageBox.Show($"Errorea zerbitzariarekin komunikatzean: {ex.Message}");
            }
            finally
            {
                // Zerbitzaria itxi bada, bezeroa ez da crasheatu behar, deskonektatu baizik
                if (konektatuta)
                {
                    Dispatcher.Invoke(() =>
                    {
                        Deskonektatu();
                        txtHistorial.AppendText("Zerbitzaria itxi egin da.\n");
                    });
                }
            }
        }
        private void Deskonektatu()
        {
            if (!konektatuta) return;

            konektatuta = false;

            try
            {
                bezeroa?.Close();
            }
            catch { }

            btnConectar.IsEnabled = true;
            btnDesconectar.IsEnabled = false;
            txtIp.IsEnabled = true;
            txtIzena.IsEnabled = true;
        }

        private void btnEnviar_Click(object sender, RoutedEventArgs e)
        {

        }


    }
}
