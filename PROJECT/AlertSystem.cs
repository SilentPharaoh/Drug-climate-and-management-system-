using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    internal class AlertSystem
    {

    public bool isalertactive { get; private set; }

    public bool checkcondits(double temp, double humidity, Drug drug)
    {
        if (temp > drug.RequiredTemperature || humidity > drug.RequiredHumidity)
        {
            SendAlert($"ALERT: condittione bad for  {drug.Name}");
            return true;
        }
        ClearAlert();
        return false;
    }

    public void SendAlert(string message)
    {
        isalertactive = true;
        Console.WriteLine(message);
    }

    public void ClearAlert()
    {
        isalertactive = false;
    }
}

