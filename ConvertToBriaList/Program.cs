using System.Xml;

namespace ConvertToBriaList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"C:\Users\matsan\Downloads\Contatos do MicroSIP 2025-08-04.csv";
            string destiny = @"C:\Users\matsan\Downloads\Contatos do BRIA 2025-08-04.csv";

            List<Contact> contacts = new List<Contact>();

            try
            {

                using (StreamReader sr = File.OpenText(path))
                {
                    sr.ReadLine();
                    while (!sr.EndOfStream)
                    {
                        string[] line = sr.ReadLine().Split(",");
                        string name = line[0].Split("||")[1].Trim();
                        string? lastname = name.Split(" ").Length > 1 ? name.Split(" ")[name.Split(" ").Length-1] : null;
                        string group = line[0].Split("||")[0].Trim();
                        string ramal = line[1];

                        contacts.Add(new Contact(name, lastname, ramal, group));
                    }
                }


                using (StreamWriter sw = File.CreateText(destiny))
                {
                    sw.WriteLine("business_number,business_number2,business_number3,business_number4,business_number5,business_number6,categories,collab_url,default_address,default_address_comm,default_address_type,display-name,email_address,email_address2,email_address3,email_address4,email_address5,email_address6,fax_number,fax_number2,fax_number3,fax_number4,fax_number5,fax_number6,given_name,guid,home_number,home_number2,home_number3,home_number4,home_number5,home_number6,is_favorite,mobile_number,mobile_number2,mobile_number3,mobile_number4,mobile_number5,mobile_number6,other_address,other_address2,other_address3,other_address4,other_address5,other_address6,pres_subscription,sip_address,sip_address2,sip_address3,sip_address4,sip_address5,sip_address6,surname,web_page,web_page2,web_page3,xmpp_address,xmpp_address2,xmpp_address3,xmpp_address4,xmpp_address5,xmpp_address6");

                    foreach (Contact contact in contacts)
                    {
                        sw.WriteLine($",,,,,,\"{contact.Group}\",,\"sip:{contact.Ramal}@192.168.110.28\",\"im\",\"sip\",\"{contact.Name}\",,,,,,,,,,,,,\"{contact.Name.Split(" ")[0]}\",,,,,,,,\"FALSE\",,,,,,,,,,,,,\"TRUE\",\"sip:{contact.Ramal}@192.168.110.28\",,,,,,\"{contact.LastName}\",,,,,,,,,");
                    }

                }

            } catch (IOException error) 
   
            { 
                Console.WriteLine(error.ToString());
            }
        }
    }
}
