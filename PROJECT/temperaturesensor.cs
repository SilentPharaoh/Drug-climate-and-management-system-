using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    internal class temperaturesensor
    {
    public double currtemp { get; private set; }
    public double currhumid { get; private set; }
    private Random random = new Random();

    public double readtemp()
    {
        currtemp = random.Next(15, 35);
        return currtemp;
    }

    public double readhumid()
    {
        currhumid = random.Next(30, 80);
        return currhumid;
    }

    public void displayreads()
    {
        Console.WriteLine($"Current Temp: {currtemp}°C | Current Humidity: {currhumid}%");
    }
}

