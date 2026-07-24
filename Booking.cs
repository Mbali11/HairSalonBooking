using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace schoolEventPlanner
{
    public class Booking
    {
        //Boking table
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int UserId { get; set; }
        
        public string HairstyleName { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
    }  
}
