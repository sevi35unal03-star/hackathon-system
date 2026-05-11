using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace hackathonveinovasyongrup20
{
    public class baglanti
    {
        private static string connectionString = "Server=localhost;Database=hackathon;Uid=root;Pwd=;";

        //sayfa baglantilari burdan
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
