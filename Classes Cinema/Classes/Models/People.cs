using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes.Models
{
    public class People
    {
        //Método Construtor
        public People(string name, string email, string document, string birthday, string passWord)
        {
            setName(name);
            setEmail(email);
            setDocument(document);
            setBirthday(birthday);
            setPassWord(passWord);
        }
        
        //Atributos
        private string name;
        private string email;
        private string document;
        private string birthday;
        private string passWord;

        //Métodos
        public string getName()
            {
                return name;
            }
        public void setName(string name)
            { 
                this.name = name;
            }


        public string getEmail()
            {
                return email;
            }
         public void setEmail(string email)
            {
                this.email = email;
            }


         public string getDocument()
            {
                return document;
            }
         public void setDocument(string document)
            {
                this.document = document;
            }


         public string getBirthday()
            {
                return birthday;
            }
         public void setBirthday(string birthday)
            {
                this.birthday = birthday;
            }


         public string getPassWord()
            {
                return passWord;
            }
         public void setPassWord(string passWord)
            {
                this.passWord = passWord;
            }
    }
}
