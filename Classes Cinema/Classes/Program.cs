using Classes.Models;
using System;
using System.Diagnostics;
using System.Xml.Linq;



public class HelloWorld
{
    public static void Main(string[] args)
    {
        People pessoa = new People("Carlinhos", "carlinhoscavalo@gmail.com", "123.456.789-10", "20/10/2009", "Sacolinha_De_Papel");
        Ticket ingresso = new Ticket("The Batman", "R$18,00", "Filme sobre o Cavaleiro das trevas", "17:30", "Suzano Shopping", 14);

        Console.WriteLine(pessoa.getName());
        Console.WriteLine(pessoa.getEmail());
        Console.WriteLine(pessoa.getDocument());
        Console.WriteLine(pessoa.getBirthday());
        Console.WriteLine(pessoa.getPassWord());

        Console.WriteLine(ingresso.getName());
        Console.WriteLine(ingresso.getPrice());
        Console.WriteLine(ingresso.getDescription());
        Console.WriteLine(ingresso.getTime());
        Console.WriteLine(ingresso.getLocation());
        Console.WriteLine(ingresso.getIndication());
    }
}