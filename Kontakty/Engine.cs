using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace Kontakty
{
    public class Engine
    {
        public void Do()
        {
            
            Console.WriteLine("Ahoj vítaj v aplikácii pre zhromážďovanie kontaktov");
            Console.WriteLine("Zadaj cestu kde chceš uložiť súbor");
            string Path = Console.ReadLine();
            void Contacts()
            {
                string input = "";
                while (input != "4")
                {
                    Console.WriteLine(@"
1. Pridať kontakt
2. Ukázať kontakty
3. Ukaž kontakt podľa mena
4. Koniec");


                    input = Console.ReadLine();
                    switch (input)
                    {
                        case "1":
                            AddContact();
                            break;
                        case "2":
                            Console.WriteLine(File.ReadAllText(Path)); 
                            break;
                        case "3":
                            SearchContact();
                            break;
                        case "4":
                            Environment.Exit(0);
                            break;

                            default : Console.WriteLine("Musiš niečo vybrať");
                            break;
                    }
                }
            }
            Contacts();

            void AddContact()
            {
                Console.Clear();
                Contact contact = new Contact();
                Console.WriteLine("Zadaj meno");
                contact.FirstName = Console.ReadLine();
                Console.WriteLine("Zadaj priezvisko");
                contact.LastName = Console.ReadLine();
                Console.WriteLine("Zadaj Adresu");
                contact.Adress = Console.ReadLine();

                PhoneNum phone = new PhoneNum();
                Console.WriteLine("Zadaj telefonné číslo");
                phone.phoneNum = int.Parse(Console.ReadLine());

                Email email = new Email();
                Console.WriteLine("Zadaj emailovú adresu");
                email.email = Console.ReadLine();

                DiscordName discord = new DiscordName();
                Console.WriteLine("Zadaj Discord Name");
                discord.Discord = Console.ReadLine();

                string data =
            $"Meno: {contact.FirstName}\n" +
            $"Priezvisko: {contact.LastName}\n" +
            $"Adresa: {contact.Adress}\n" +
            $"Telefonné číslo: {phone.phoneNum}\n" +
            $"Email: {email.email}\n" +
            $"Discord: {discord.Discord}";

                File.AppendAllText(Path, data + "\n\n");
            }
            AddContact();

            void SearchContact()
            {
                Console.Clear();
                Console.WriteLine("Zadaj meno, priezvisko, adresu pre kontakt, ktorý chceš vyhľadať");
                string search = Console.ReadLine();

                string Data = File.ReadAllText(Path);

                string[] contacts = Data.Split("\n\n");

                bool found = false;

                foreach (string contact in contacts)
                {
                    if (contact.Contains(search))
                    {
                        Console.WriteLine("Kontak úspešne nájdený");
                        Console.WriteLine(contact);
                        Console.WriteLine("--------------------------");
                        found = true;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("Nenašiel som žiadny kontakt.");
                }
            }
            SearchContact();

        }
    }
}
