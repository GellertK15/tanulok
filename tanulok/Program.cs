using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace tanulok
{
    class Database
    {
        public static void Kapcsolat()
        {
           string connectionString =
           "Server=localhost;" +
           "Database=tanulok;" +
           "Uid=root;" +
           "Pwd=;" +
           "Port=3307;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                Console.WriteLine("Sikeres kapcsolódás az adatbázishoz.");
                MySqlCommand cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT * FROM tanulok";
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["tanulo_neve"]}, {reader["osztalya"]}, {reader["eletkora"]}, {reader["feleves_atlag"]}, {reader["ev_vegi_atlag"]}");
                }
            }
        }
    }
    class Tanulo
    {
        public string Nev { get; set; }
        public string Osztaly { get; set; }
        public int Kor { get; set; }
        public double Feleves_atlag { get; set; }
        public double Evvegi_atlag { get; set; }
        public Tanulo(string nev, string osztaly, int kor, double feleves_atlag, double evvegi_atlag)
        {
            Nev = nev;
            Osztaly = osztaly;
            Kor = kor;
            Feleves_atlag = feleves_atlag;
            Evvegi_atlag = evvegi_atlag;
        }
        public override string ToString()
        {
            return $"{Nev}, {Osztaly}, {Kor}, {Feleves_atlag}, {Evvegi_atlag}";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string utvonal = "tanulok.csv";
            Beolvasas(utvonal);
            Database.Kapcsolat();
        }

        private static void Beolvasas(string utvonal)
        {
            using (var sr = new StreamReader(utvonal, Encoding.UTF8))
            {
                string header = sr.ReadLine();
                Console.WriteLine(header);
                string line;
                List<Tanulo> tanulok = new List<Tanulo>();
                while ((line = sr.ReadLine()) != null)
                {
                    var adatok = line.Split(',');
                    string nev = adatok[0];
                    string osztaly = adatok[1];
                    int kor = int.Parse(adatok[2]);
                    double feleves_atlag = double.Parse(adatok[3].Replace('.', ','));
                    double evvegi_atlag = double.Parse(adatok[4].Replace('.', ','));
                    Tanulo tanulo = new Tanulo(nev, osztaly, kor, feleves_atlag, evvegi_atlag);
                    tanulok.Add(tanulo);
                }
                for (int i = 0; i < tanulok.Count; i++)
                {
                    Console.WriteLine($"{tanulok[i].ToString()}\n");
                }
            }
        }
    }
}
