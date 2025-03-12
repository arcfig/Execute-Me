using System;
using static System.Console;
using System.Threading;
using System.Timers;
using System.Media;
namespace Execute_Me
{
    internal class Program
    {
       // public static int secondsCount = 0;
       // public static System.Timers.Timer aTimer = new System.Timers.Timer(1000);
        static void Main(string[] args)
        {

            //aTimer.Elapsed += ATimer_Elapsed;
            Title = "world.execute(me)";

            //aTimer.Enabled = true;
            //aTimer.AutoReset = true;
           // aTimer.Start();

            Lyrics world = new Lyrics();

            world.worldExecuteMe();
            
        }

       // private static void ATimer_Elapsed(object? sender, ElapsedEventArgs e)
       //{
        //    secondsCount++;
           // throw new NotImplementedException();
       // }


    }
}
