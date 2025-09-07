using System;
using System.Collections.Generic;
using System.Linq;

namespace medicaldrugcontrol
{
    

   

    

    

    class Program
    {
        static List<Drug> drugs = new List<Drug>();
        static Logger logger = new Logger();
        static temperaturesensor sensor = new temperaturesensor();
        static AlertSystem alertsystem = new AlertSystem();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n--- Medical Drug Climate Control System ---");
                Console.WriteLine("1. Add Drug");
                Console.WriteLine("2. Update Drug");
                Console.WriteLine("3. Remove Drug");
                Console.WriteLine("4. Search Drug");
                Console.WriteLine("5. View All Drugs");
                Console.WriteLine("6. Check Expiry Status");
                Console.WriteLine("7. Generate Report");
                Console.WriteLine("8. Check Climate Conditions");
                Console.WriteLine("9. View Logs");
                Console.WriteLine("10. Exit");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": adddrug();
                        break;
                    case "2": updatedrug();
                        break;
                    case "3": removedrug();
                        break;
                    case "4": searchdrug();
                        break;
                    case "5": viewdrugs();
                        break;
                    case "6": checkexpiry();
                        break;
                    case "7": generatereport();
                        break;
                    case "8": checkcondition();
                        break;
                    case "9": logger.displaylogs();
                        break;
                    case "10":
                        Console.WriteLine("exiting system now");
                        return;
                    default:
                        Console.WriteLine("Invalid option, try again.");
                        break;
                }
            }
        }

        static void adddrug()
        {
            Drug drug = new Drug();
            Console.Write("Enter Drug ID: ");
            drug.DrugID = Console.ReadLine();
            Console.Write("Enter Name: ");
            drug.Name = Console.ReadLine();
            Console.Write("Enter Expiry Date (yyyy-mm-dd): ");
            drug.ExpiryDate = DateTime.Parse(Console.ReadLine());
            Console.Write("Enter Required Temperature: ");
            drug.RequiredTemperature = double.Parse(Console.ReadLine());
            Console.Write("Enter Required Humidity: ");
            drug.RequiredHumidity = double.Parse(Console.ReadLine());
            Console.Write("Enter Quantity: ");
            drug.Quantity = int.Parse(Console.ReadLine());

            drugs.Add(drug);
            logger.AddLog($"drug added: {drug.Name}");
            Console.WriteLine("Drug adding success");
        }

        static void updatedrug()
        {
            Console.Write("enter drug iD please: ");
            string id = Console.ReadLine();
            var drug = drugs.Find(d => d.DrugID == id);

            if (drug != null)
            {
                Console.Write("Enter new Name (leave space to keep): ");
                string name = Console.ReadLine();
                if (!string.IsNullOrEmpty(name)) 
                    drug.Name = name;

                Console.Write("enter new expiry date (yyyy-mm-dd) or leave space: ");
                string expDate = Console.ReadLine();
                if (!string.IsNullOrEmpty(expDate))
                    drug.ExpiryDate = DateTime.Parse(expDate);

                Console.Write("enter new quantity or leave space: ");
                string qty = Console.ReadLine();
                if (!string.IsNullOrEmpty(qty))
                    drug.Quantity = int.Parse(qty);

                logger.AddLog($"Drug updated: {drug.Name}");
                Console.WriteLine("drug update success");
            }
            else
            {
                Console.WriteLine("Drug not found.");
            }
        }

        static void removedrug()
        {
            Console.Write("enter drug id : ");
            string id = Console.ReadLine();
            var drug = drugs.Find(d => d.DrugID == id);

            if (drug != null)
            {
                drugs.Remove(drug);
                logger.AddLog($"drug removed: {drug.Name}");
                Console.WriteLine("rrug remove success");
            }
            else
            {
                Console.WriteLine("no drug available");
            }
        }

        static void searchdrug()
        {
            Console.Write("enter Drug Name or ID to search: ");
            string keyword = Console.ReadLine();
            var results = drugs.FindAll(d => d.DrugID == keyword);

            if (results.Count > 0)
            {
                foreach (var d in results) 
                    d.displaydruginfo();
                logger.AddLog($"drug searchd: {keyword}");
            }
            else
            {
                Console.WriteLine("No drug found");
            }
        }

        static void viewdrugs()
        {
            Console.WriteLine("\n#######drug viewer#############");
            if (drugs.Count == 0)
                Console.WriteLine("no drugs in the system :( ");
            else
                foreach (var d in drugs) 
                    d.displaydruginfo();
        }

        static void checkexpiry()
        {
            Console.WriteLine("\n########expirity status######");
            DateTime now = DateTime.Now;
            foreach (var d in drugs)
            {
                if (d.ExpiryDate <= now)
                    Console.WriteLine($"EXPIRED: {d.Name}");
                else if ((d.ExpiryDate - now).TotalDays <= 30)
                    Console.WriteLine($"NEAR EXPIRY: {d.Name} (Expires in {(d.ExpiryDate - now).TotalDays:F0} days)");
            }
            logger.AddLog("expirity check done");
        }

        static void generatereport()
        {
            Console.WriteLine("\n--- Inventory Report ---");
            Console.WriteLine($"Total Drugs: {drugs.Count}");
            foreach (var d in drugs) d.displaydruginfo();
            logger.AddLog("Report generated.");
        }

        static void checkcondition()
        {
            sensor.readtemp();
            sensor.readhumid();
            sensor.displayreads();

            foreach (var d in drugs)
            {
                alertsystem.checkcondits(sensor.currtemp, sensor.currhumid, d);
            }
            logger.AddLog("climate checked");
        }
    }
}
