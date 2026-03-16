using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;

class ServidorDB
{
    static string conexion = "Server=localhost;Database=SocketsBD;Integrated Security=True;TrustServerCertificate=True;";

    static void Main()
    {
        TcpListener servidor = new TcpListener(IPAddress.Any, 5005);

        servidor.Start();

        Console.WriteLine("Servidor iniciado...");

        while (true)
        {
            TcpClient cliente = servidor.AcceptTcpClient();
            NetworkStream stream = cliente.GetStream();

            byte[] buffer = new byte[1024];
            int bytesLeidos = stream.Read(buffer, 0, buffer.Length);

            string json = Encoding.UTF8.GetString(buffer, 0, bytesLeidos);

            Console.WriteLine("JSON recibido:");
            Console.WriteLine(json);

            Usuario usuario = JsonSerializer.Deserialize<Usuario>(json);

            if (ValidarUsuario(usuario))
            {
                InsertarUsuario(usuario);
                MostrarUsuarios();
            }
            else
            {
                Console.WriteLine("Datos inválidos");
            }

            cliente.Close();
        }
    }

    static bool ValidarUsuario(Usuario u)
    {
        if (string.IsNullOrWhiteSpace(u.Nombre))
            return false;

        if (u.Edad <= 0 || u.Edad > 120)
            return false;

        if (!u.Correo.Contains("@"))
            return false;

        return true;
    }

    static void InsertarUsuario(Usuario u)
    {
        using (SqlConnection conn = new SqlConnection(conexion))
        {
            conn.Open();

            string query = "INSERT INTO Usuarios (Nombre, Edad, Correo) VALUES (@Nombre,@Edad,@Correo)";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Nombre", u.Nombre);
            cmd.Parameters.AddWithValue("@Edad", u.Edad);
            cmd.Parameters.AddWithValue("@Correo", u.Correo);

            cmd.ExecuteNonQuery();

            Console.WriteLine("Usuario insertado en la base de datos");
        }
    }

    static void MostrarUsuarios()
    {
        using (SqlConnection conn = new SqlConnection(conexion))
        {
            conn.Open();

            string query = "SELECT * FROM Usuarios";

            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader reader = cmd.ExecuteReader();

            Console.WriteLine("\nUsuarios almacenados:");

            while (reader.Read())
            {
                Console.WriteLine(
                    reader["Id"] + " | " +
                    reader["Nombre"] + " | " +
                    reader["Edad"] + " | " +
                    reader["Correo"]);
            }

            Console.WriteLine();
        }
    }
}

public class Usuario
{
    public string? Nombre { get; set; }
    public int Edad { get; set; }
    public string? Correo { get; set; }
}