using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Models
{
    public class Person
    {
        public int id { get; set; }
        public required string name { get; set; }
        public required int age { get; set; }
        public DateTime recordtime { get; set; }
        public long recordtimetomilliseconds { get; set; }
    }
}