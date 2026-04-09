using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes.Models
{
    public class Ticket
    {
        //Método Construtor
        public Ticket(string name, string price, string description, string time, string location, int indication)
        {
            setName(name);
            setPrice(price);
            setDescription(description);
            setTime(time);  
            setLocation(location);  
            setIndication(indication);
        }
        //Atributos
        private string name;
        private string price;
        private string description;
        private string time;
        private string location;
        private int indication;

        //Métodos
        public string getName()
        {
            return name;
        }
        public void setName(string name)
        {
            this.name = name;
        }

        public string getPrice()
        {
            return price;
        }
        public void setPrice(string price)
        {
            this.price = price;
        }

        public string getDescription()
        {
            return description;
        }
        public void setDescription(string description)
        { 
            this.description = description;
        }

        public string getTime()
        {
            return time;
        }
        public void setTime(string time)
        {
            this.time = time;
        }

        public string getLocation()
        {
            return location;
        }
        public void setLocation(string location)
        {
            this.location = location;
        }

        public int getIndication()
        {
            return indication;
        }
        public void setIndication(int indication)
        {
            this.indication = indication;
        }
    }
}
