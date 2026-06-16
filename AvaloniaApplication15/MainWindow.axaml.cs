using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AvaloniaApplication15;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    private Dictionary<string, DateTime> clients = new();

    private async Task StartServer()
    {
        try
        {

            using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            socket.Bind(new IPEndPoint(IPAddress.Any, 9000));
            await Dispatcher.InvokeAsync(() =>
            {
                TextBoxLogs.Text += "Server started...";
                
            });
            byte[] buffer = new byte[65507];
            EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
            while (true)
            {
                int received = socket.ReceiveFrom(buffer, ref remoteEP);
                string clientKey = remoteEP.ToString()!;
                DateTime now = DateTime.Now;

                if (clients.ContainsKey(clientKey))
                {
                    if (now - clients[clientKey] > TimeSpan.FromMinutes(10))
                    {
                        clients.Remove(clientKey);
                        
                        await Dispatcher.InvokeAsync(() =>
                        {
                            TextBoxLogs.Text +=
                                $"\nClient {clientKey} unauthorized ";
                        });

                        continue; 
                    }
                }

                clients[clientKey] = now;
                string message = Encoding.UTF8.GetString(buffer, 0, received);
                await Dispatcher.InvokeAsync(() =>
                {
                    TextBoxLogs.Text += $"\n {remoteEP}:{message}";
                });
                if (message.ToLower().Contains("процесор"))
                {
                    string answer = "7000-12000 грн";
                    byte[] sendBytes = Encoding.UTF8.GetBytes(answer);
                    socket.SendTo(sendBytes, remoteEP);
                }else if (message.ToLower().Contains("материнська плата"))
                {
                    string answer = "5000-10000 грн";
                    byte[] sendBytes = Encoding.UTF8.GetBytes(answer);
                    socket.SendTo(sendBytes, remoteEP);
                }else if (message.ToLower().Contains("відеокарта"))
                {
                    string answer = "10000-100000 грн";
                    byte[] sendBytes = Encoding.UTF8.GetBytes(answer);
                    socket.SendTo(sendBytes, remoteEP);
                }else if (message.ToLower().Contains("оперативна пам'ять"))
                {
                    string answer = "10000-250000 грн";
                    byte[] sendBytes = Encoding.UTF8.GetBytes(answer);
                    socket.SendTo(sendBytes, remoteEP);
                }else if (message.ToLower().Contains("ssd"))
                {
                    string answer = "6000-20000 грн";
                    byte[] sendBytes = Encoding.UTF8.GetBytes(answer);
                    socket.SendTo(sendBytes, remoteEP);
                }
                else
                {
                    string answer = "Комплектуючий не знайдено";
                    byte[] sendBytes = Encoding.UTF8.GetBytes(answer);
                    socket.SendTo(sendBytes, remoteEP);
                }
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
            throw;
        }
    } 

    private async void ButtonStart_OnClick(object? sender, RoutedEventArgs e)
    {
        await Task.Run(StartServer);
    }
}