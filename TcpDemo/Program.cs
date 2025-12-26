using System.Net;
using System.Net.Sockets;
using System.Text;

namespace TcpDemo
{
    internal class TcpDemo
    {
        static void Main(string[] args)
        {
            int resultNum = -1;
            do
            {
                Console.Write("TcpDemo options:\n" +
                    "1. Create server\n" +
                    "2. Connect to server\n" +
                    "3. Quit\n\n" +
                    "Your choice: ");
                string response = Console.ReadLine();
                bool validNum = int.TryParse(response, out resultNum);
                if (!validNum)
                {
                    Console.WriteLine("Incorrect value speciified");
                    return;
                }

                if (resultNum == 1)
                {
                    int portNum = GetPort();
                    if (portNum > 0)
                    {
                        Console.WriteLine("\nCreating server");
                        CreateServer(portNum);
                    }
                }
                else if (resultNum == 2)
                {
                    IPAddress address = IPAddress.Parse("127.0.0.1");
                    int portNum = GetPort();
                    if (portNum > 0)
                    {
                        Console.WriteLine("\nAttempting to connect to server");
                        ConnectToServer(address, portNum);
                    }
                }
                else if (resultNum > 3)
                {
                    Console.WriteLine("\nIncorrect value.\n\n");
                }
            }
            while (resultNum != 3);

        }

        static void CreateServer(int port)
        {
            TcpListener server = null;
            try
            {
                // Set up the server
                IPAddress ipAddress = IPAddress.Parse("127.0.0.1");
                server = new TcpListener(ipAddress, port);
                server.Start();

                // Specifcy the buffer for data reading
                byte[] buffer = new byte[512];
                string data = string.Empty;

                // Check for clients
                while (true)
                {
                    Console.WriteLine("Waiting for a connection");

                    using TcpClient client = server.AcceptTcpClient();
                    Console.WriteLine("Client connected\n");

                    data = string.Empty;
                    NetworkStream stream = client.GetStream(); // This is used for reading client data and sending client data

                    // Read the data from the client
                    int i = 0;
                    while ((i = stream.Read(buffer, 0, buffer.Length)) != 0)
                    {
                        data = ASCIIEncoding.ASCII.GetString(buffer, 0, i);
                        Console.WriteLine($"[CLIENT]: {data}");

                        // Send data back to the client
                        data = data.ToUpper();
                        byte[] msg = Encoding.ASCII.GetBytes(data);
                        Console.WriteLine($"[SERVER]: {data}");

                        stream.Write(msg, 0, msg.Length);
                    }
                }
            }
            catch (SocketException e)
            {
                Console.WriteLine($"SocketException: {e.Message}\n");
            }
            catch (IOException e)
            {
                Console.WriteLine($"IOException: {e.Message}\n");
            }
            finally
            {
                server.Stop();
            }
        }

        static void ConnectToServer(IPAddress ipAddress, int port)
        {
            try
            {
                using TcpClient client = new TcpClient(ipAddress.ToString(), port);
                Console.Write("Connected to server\n\n");


                while (true)
                {
                    // Get the data the client wants to send to the server
                    Console.Write("[CLIENT]: ");
                    string data = Console.ReadLine();
                    byte[] dataBytes = Encoding.ASCII.GetBytes(data);

                    // Use a NetworkStream to send the data to the server
                    NetworkStream stream = client.GetStream();
                    stream.Write(dataBytes, 0, dataBytes.Length);

                    // Set up a buffer for reading the server response
                    byte[] buffer = new byte[512];
                    int bytes = stream.Read(buffer, 0, buffer.Length);

                    string responseData = Encoding.ASCII.GetString(buffer, 0, bytes);
                    Console.WriteLine($"[SERVER]: {responseData}");
                }
            }
            catch (SocketException e)
            {
                Console.WriteLine($"SocketException: {e.Message}\n");
            }
        }

        static int GetPort()
        {
            Console.Write("\nWhat's the port you want to connect to?\n" +
                "Your choice: ");
            string port = Console.ReadLine();
            bool validPort = int.TryParse(port, out int portNum);
            if (!validPort)
            {
                Console.WriteLine("\nIncorrect port\n");
                return -1;
            }

            return portNum;
        }
    }
}
