using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConvertToBriaList
{
    internal class Contact
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Ramal { get; set; }
        public string Group { get; set; }

        public Contact(string name, string lastName, string ramal, string group)
        {
            Name = name;
            LastName = lastName;
            Ramal = ramal;
            Group = group;
        }
    }
}
