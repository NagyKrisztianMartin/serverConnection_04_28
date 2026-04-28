using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace serverConnection_04_28
{
    public class Fish
    {
        public int id { get; set; }
        public string name { get; set; }
        public double weight { get; set; }
        public int userId { get; set; }

        public override string ToString()
        {
            return $"id: {id}  |  name: {name}  |   weight: {weight}  |   userId: {userId}";
        }
    }
}
