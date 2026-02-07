using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Cafesystem
{
    internal class CashierOrderFormProdData
    {
        public int ID { get; set; } //0
        public string ProductID { get; set; } //1
        public string ProductName { get; set; }//2
        public string Type { get; set; }//3
        public string Stock { get; set; }//4
        public string Price { get; set; }//5
        public string Status { get; set; }//6
    }
}
