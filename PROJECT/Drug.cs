using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    internal class Drug
    {
        public string DrugID { get; set; }
        public string Name { get; set; }
        public DateTime ExpiryDate { get; set; }
        public double RequiredTemperature { get; set; }
        public double RequiredHumidity { get; set; }
        public int Quantity { get; set; }

        public void displaydruginfo()
        {
            Console.WriteLine($"id: {DrugID}, name: {Name}, expiry: {ExpiryDate.ToShortDateString()}, temp: {RequiredTemperature}°c, humidity: {RequiredHumidity}%, quantity: {Quantity}");
        }
    }

