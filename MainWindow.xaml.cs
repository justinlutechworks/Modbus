using System;
using System.Collections.Generic;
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
using EasyModbus;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            String ComNumber = "COM" + COM.Text;
            ModbusClient modbusClient = new ModbusClient(ComNumber);

            try
            {

                modbusClient.Connect();

                if (rtu_Function.Text == "1")
                {

                    bool[] result = modbusClient.ReadCoils(int.Parse(rtu_StartAddress.Text), int.Parse(rtu_Quantity.Text));

                    for (int i = 0; i < result.Length; i++)
                    {

                        rtu_ShowResult.Text += $"{result[i]} [{DateTime.Now:yyyy/MM/dd HH:mm:ss}]\n";

                    }

                }

                if (rtu_Function.Text == "4")
                {
                    int[] result = modbusClient.ReadInputRegisters(int.Parse(rtu_StartAddress.Text), int.Parse(rtu_Quantity.Text));

                    for (int i = 0; i < result.Length; i++)
                    {


                        rtu_ShowResult.Text += $"{result[i]} [{DateTime.Now:yyyy/MM/dd HH:mm:ss}]\n";
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}\n{ex.StackTrace}");
            }

            finally {

                modbusClient.Disconnect();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e) { 

            ModbusClient modbusClient = new ModbusClient(IP.Text,502);

            try
            {

                modbusClient.Connect();

                if (tcp_Function.Text == "1")
                {

                    bool[] result = modbusClient.ReadCoils(int.Parse(tcp_StartAddress.Text), int.Parse(tcp_Quantity.Text));

                    for (int i = 0; i < result.Length; i++)
                    {

                        tcp_ShowResult.Text += $"{result[i]} [{DateTime.Now:yyyy/MM/dd HH:mm:ss}]\n";

                    }

                }

                if (tcp_Function.Text == "4")
                {
                    int[] result = modbusClient.ReadInputRegisters(int.Parse(tcp_StartAddress.Text), int.Parse(tcp_Quantity.Text));

                    for (int i = 0; i < result.Length; i++)
                    {

                        tcp_ShowResult.Text += $"{result[i]} [{DateTime.Now:yyyy/MM/dd HH:mm:ss}]\n";
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}\n{ex.StackTrace}");
            }

            finally
            {

                modbusClient.Disconnect();
            }
        }
    }
}
