using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
using System.Threading;
using System.Timers;
using System.IO;
using System.Diagnostics;
using System.Security.Principal;

namespace Execute_Me
{
    internal class Lyrics
    {
        public void worldExecuteMe() {

            ForegroundColor = ConsoleColor.White;
            string terminalFile = @"C:\Users\Henry\source\repos\Execute Me\bin\Debug\terminal";
            string terminal= File.ReadAllText(terminalFile);
            Console.WriteLine(terminal);
            Console.Write("\n>");

            string confirmation = Console.ReadLine();
            if (confirmation == "world.execute(me)") {
                SoundPlayer playMusic = new SoundPlayer();
                playMusic.SoundLocation = "C:\\Users\\Henry\\source\\repos\\Execute Me\\executeme.wav";
                playMusic.Play();
            }
            ForegroundColor = ConsoleColor.Yellow;
            TextAnimationUtils.slowType("package goddrinksjava;", 10);
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Switch on the power line");
            TextAnimationUtils.slowType1("[Console] Remember to put on "); ForegroundColor = ConsoleColor.Yellow; TextAnimationUtils.slowType("(getProtection)");
            WriteLine("\npublic class GodDrinksJava {");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Lay down your pieces");
            TextAnimationUtils.slowType1("[Console] And let's begin "); ForegroundColor = ConsoleColor.Yellow; TextAnimationUtils.slowType("objectCreation();");
            WriteLine("\npublic static void main(String[] args) {");
            ForegroundColor = ConsoleColor.Green;

            Thread.Sleep(1000);
            ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Thing me = new Lovable(\"Me\", 0, true, -1, false);");
            WriteLine("Thing you = new Lovable(\"You\", 0, false, -1, false);");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType1("[Console] Fill in my data "); ForegroundColor = ConsoleColor.Yellow; TextAnimationUtils.slowType("Parameters...");
            TextAnimationUtils.Blink("\n\rINITIALIZATION", 2);
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Set up our new world");
            ForegroundColor = ConsoleColor.Yellow;
            WriteLine("World world = new World(5);");
            WriteLine("world.addThing(me);");
            WriteLine("world.addThing(you);");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] And let's begin the");
            Thread.Sleep(500);
            Clear();
            ForegroundColor = ConsoleColor.Yellow;

            string filepath3 = @"C:\Users\Henry\source\repos\Execute Me\bin\Debug\simulation";
            string simulation = File.ReadAllText(filepath3);
            TextAnimationUtils.Blink(simulation, 1);
            Clear();

            Console.WriteLine("world.activateSimulation();");
            ForegroundColor = ConsoleColor.White;
            string filepath1 = @"C:\Users\Henry\source\repos\Execute Me\bin\Debug\earth";
            string info = File.ReadAllText(filepath1);
            Console.WriteLine(info);

            string[] frames1 = { "Generating Universe    [----------------------------------------------------------------------]", "Error in movement       [#########-------------------------------------------------------------]", "Desertification         [###################---------------------------------------------------]", "Adding more grass       [#############################-----------------------------------------]", "Loading Map Data        [############################################--------------------------]", "Gravitating Sand         [#######################################################--------------]", "Seeding & Placing Loot  [#################################################################-----]", "World Finished         [#######################################################################]\r\n" };
            TextAnimationUtils.animateFrames(frames1, 1, 1800);
            WriteLine("");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] If I'm a set of points");
            ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("if(me instanceof PointSet){");

            Console.ResetColor();
            string pointsFile = @"C:\Users\Henry\source\repos\Execute Me\bin\Debug\setPoints";
            string setPoints = File.ReadAllText(pointsFile);
            Console.WriteLine(setPoints);
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Then I will give you my dimension");
            ForegroundColor = ConsoleColor.Yellow;
            WriteLine("you.addAttribute(me.getDimensions().toAttribute());");
            WriteLine("}");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] If I'm a circle");
            WriteLine("if(me instanceof Circle){");
            ForegroundColor = ConsoleColor.Yellow;
            WriteLine("you.addAttribute(me.getCircumference().toAttribute());");
            WriteLine("}");
            Console.ResetColor();

            string circleFile = @"C:\Users\Henry\source\repos\Execute Me\bin\Debug\circle";
            string circle = File.ReadAllText(circleFile);
            Console.WriteLine(circle);
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Then I will give you my circumference");

            TextAnimationUtils.slowType("[Console] If I'm a sine wave");
            ForegroundColor = ConsoleColor.Yellow;
            WriteLine("if(me instanceof SineWave){");
            Console.ResetColor();

            string sinewaveFile = @"C:\Users\Henry\source\repos\Execute Me\bin\Debug\sinewave";
            string sinewave = File.ReadAllText(sinewaveFile);
            Console.WriteLine(sinewave);
            ForegroundColor = ConsoleColor.Green;

            TextAnimationUtils.slowType("[Console] Then you can sit on all my Tangents");
            ForegroundColor = ConsoleColor.Yellow;
            WriteLine("you.addAction(\"sit\", me.getTangent(you.getXPosition()));");
            WriteLine("}");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] If I approach infinity");
            ForegroundColor = ConsoleColor.Yellow;
            WriteLine("if(me instanceof Sequence){");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Then you can be my limitations");
            ForegroundColor = ConsoleColor.Yellow;
            WriteLine("me.setLimit(you.toLimit());");
            WriteLine("}");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Switch my current");

            Console.ResetColor();
            string acdcFile = @"C:\Users\Henry\source\repos\Execute Me\bin\Debug\acToDc";
            string acdc = File.ReadAllText(acdcFile);
            Console.WriteLine(acdc);
            Thread.Sleep(500);
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] To AC");
            ForegroundColor = ConsoleColor.Yellow;
            WriteLine("me.toggleCurrent();");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] To DC");
            Thread.Sleep(500);

            TextAnimationUtils.slowType("[Console] And then blind my vision"); ForegroundColor = ConsoleColor.Yellow;
            WriteLine("me.canSee(false);"); ForegroundColor = ConsoleColor.Green;

            TextAnimationUtils.slowType("[Console] So dizzy, so dizzy"); ForegroundColor = ConsoleColor.Yellow;
            WriteLine("me.addFeeling(\"dizzy\");"); ForegroundColor = ConsoleColor.Green;
            Thread.Sleep(1500);
            TextAnimationUtils.slowType("[Console] Oh, we can travel"); ForegroundColor = ConsoleColor.Yellow;
            WriteLine("world.timeTravelForTwo(\"AD\", 617, me, you);"); ForegroundColor = ConsoleColor.Green;

            TextAnimationUtils.slowType("[Console] To AD");
            ForegroundColor = ConsoleColor.Yellow;
            WriteLine("world.timeTravelForTwo(\"BC\", 3691, me, you);");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] To BC");
            Thread.Sleep(1300);
            TextAnimationUtils.slowType("[Console] And we can unite");
            ForegroundColor = ConsoleColor.Yellow;
            WriteLine("world.unite(me, you);");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] So deeply");
            TextAnimationUtils.slowType("[Console] So deeply");
            Thread.Sleep(500);
            TextAnimationUtils.slowType("[Console] If I can");
            TextAnimationUtils.slowType("[Console] If I can");
            TextAnimationUtils.slowType1("[Console] Give you all the "); ForegroundColor = ConsoleColor.Yellow; TextAnimationUtils.slowType("getSimulations()");
            WriteLine("\nif(me.getNumSimulationsAvailable() >=");
            WriteLine("you.getNumSimulationsNeeded()){");
            ForegroundColor = ConsoleColor.Green;
            Thread.Sleep(500);
            TextAnimationUtils.slowType("[Console] Then I can");
            TextAnimationUtils.slowType("[Console] Then I can");
            TextAnimationUtils.slowType("[Console] Be your only satisfaction");
            ForegroundColor = ConsoleColor.Yellow;
            WriteLine("you.setSatisfaction(me.toSatisfaction());");
            WriteLine("}");
            ForegroundColor = ConsoleColor.Green;
            Thread.Sleep(500);
            TextAnimationUtils.slowType("[Console] If I can make you happy"); ForegroundColor = ConsoleColor.Yellow;
            WriteLine("if(you.getFeelingIndex(\"happy\") != -1){"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType1("[Console] I will run the "); ForegroundColor = ConsoleColor.Red; TextAnimationUtils.slowType("EXECUTION"); ForegroundColor = ConsoleColor.Yellow;
            WriteLine("me.requestExecution(world);");
            WriteLine("}"); ForegroundColor = ConsoleColor.Green;
            Thread.Sleep(200);
            TextAnimationUtils.slowType("[Console] Though we are trapped");
            TextAnimationUtils.slowType("[Console] In this Strange", 20);
            TextAnimationUtils.slowType("[Console] Strange" , 20);
            ForegroundColor = ConsoleColor.Yellow; TextAnimationUtils.slowType("\ngetSimulation()");
            ForegroundColor = ConsoleColor.Yellow;
            WriteLine("world.lockThing(me);");
            WriteLine("world.lockThing(you);");
            ForegroundColor = ConsoleColor.Green;
            Thread.Sleep(300);
            TextAnimationUtils.slowType("[Console] If I'm an eggplant"); ForegroundColor = ConsoleColor.Yellow; WriteLine("if(me instanceof Eggplant){"); ForegroundColor = ConsoleColor.Green;


            Console.ResetColor();
            string eggplantFile = @"C:\Users\Henry\source\repos\Execute Me\bin\Debug\eggplant";
            string eggplant = File.ReadAllText(eggplantFile);
            Console.WriteLine(eggplant);

            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType1("[Console] Then I will give u my "); ForegroundColor = ConsoleColor.Yellow; TextAnimationUtils.slowType("getNutrients()");
            WriteLine("you.addAttribute(me.getNutrients().toAttribute());");
            WriteLine("me.resetNutrients();");
            WriteLine("}"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] If I'm a tomato"); ForegroundColor = ConsoleColor.Yellow;
            WriteLine("\nif(me instanceof Tomato){"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Then I will give you ANTIOXIDANTS"); ForegroundColor = ConsoleColor.Yellow;
            WriteLine("you.addAttribute(me.getAntioxidants().toAttribute());");
            WriteLine("me.resetAntioxidants();");
            WriteLine("}"); ForegroundColor = ConsoleColor.Green;
            Thread.Sleep(200);
            TextAnimationUtils.slowType("[Console] If I'm a tabby cat"); ForegroundColor = ConsoleColor.Yellow;
            WriteLine("if(me instanceof TabbyCat){"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Then I will purr for your enjoyment"); ForegroundColor = ConsoleColor.Yellow; WriteLine("me.purr();");
            WriteLine("}"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] If I'm the only God"); ForegroundColor = ConsoleColor.Yellow; WriteLine("if(world.getGod().equals(me)){");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType1("[Console] Then you're the proof of my "); ForegroundColor = ConsoleColor.Yellow; TextAnimationUtils.slowType("getExistence()");
            WriteLine("me.setProof(you.toProof());"); WriteLine("}"); ForegroundColor = ConsoleColor.Green;
            Thread.Sleep(500);
            TextAnimationUtils.slowType("[Console] Switch my gender");
            TextAnimationUtils.slowType("[Console] To F"); ForegroundColor = ConsoleColor.Yellow; WriteLine("me.toggleGender();"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] To M"); Thread.Sleep(300);
            TextAnimationUtils.slowType("[Console] And then do whatever");
            TextAnimationUtils.slowType("[Console] From AM"); ForegroundColor = ConsoleColor.Yellow; WriteLine("world.procreate(me, you);"); ForegroundColor = ConsoleColor.Green;

            TextAnimationUtils.slowType("[Console] To PM"); Thread.Sleep(700);
            TextAnimationUtils.slowType("[Console] Oh, switch my role"); Thread.Sleep(700);
            TextAnimationUtils.slowType("[Console] To S"); ForegroundColor = ConsoleColor.Yellow; WriteLine("me.toggleRoleBDSM();"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] To M"); Thread.Sleep(1000);
            TextAnimationUtils.slowType("[Console] So we can enter");
            TextAnimationUtils.slowType("[Console] The Trance"); TextAnimationUtils.slowType("[Console] The Trance"); ForegroundColor = ConsoleColor.Yellow; WriteLine("world.makeHigh(me);");
            WriteLine("world.makeHigh(you);"); ForegroundColor = ConsoleColor.Green;
            Thread.Sleep(500);
            TextAnimationUtils.slowType("[Console] If I can");
            TextAnimationUtils.slowType("[Console] If I can");
            TextAnimationUtils.slowType("[Console] Feel your Vibrations"); ForegroundColor = ConsoleColor.Yellow; WriteLine("if(me.getSenseIndex(\"vibration\")){");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Then I can");
            TextAnimationUtils.slowType("[Console] Then I can");
            TextAnimationUtils.slowType("[Console] Finally be"); Thread.Sleep(200);
            TextAnimationUtils.slowType("[Console] COMPLETION"); ForegroundColor = ConsoleColor.Yellow; WriteLine("me.addFeeling(\"complete\");");
            WriteLine("}");
            WriteLine("world.unlock(you);");
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Though you have left\r\n"); ForegroundColor = ConsoleColor.Yellow;
            WriteLine("world.removeThing(you);"); 
            Thread.Sleep(400);
            ForegroundColor = ConsoleColor.Red;
            TextAnimationUtils.Blink1("[Console] YOU HAVE LEFT", 5, 400, 400);
            Thread.Sleep(400);
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] You have left me in"); ForegroundColor = ConsoleColor.Red;
            TextAnimationUtils.slowType("[Console] ISOLATION", 25); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] If I can");
            TextAnimationUtils.slowType("[Console] If I can");
            TextAnimationUtils.slowType("[Console] Erase all"); 
            TextAnimationUtils.slowType("[Console] The pointless", 20); 
            TextAnimationUtils.slowType("[Console] FRAGMENTS", 20); ForegroundColor = ConsoleColor.Yellow; WriteLine(" if(me.getMemory().isErasable()){"); ForegroundColor = ConsoleColor.Green;

            TextAnimationUtils.slowType("[Console] Then maybe", 30);
            TextAnimationUtils.slowType("[Console] Then maybe", 30);

            TextAnimationUtils.slowType("[Console] You won't leave me so"); 
            TextAnimationUtils.slowType("[Console] DISHEARTENED"); ForegroundColor = ConsoleColor.Yellow; WriteLine(" me.removeFeeling(\"disheartened\");");
            WriteLine("}");
            Thread.Sleep(400);
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Challenging your God\r\n"); ForegroundColor = ConsoleColor.Yellow;
            WriteLine("try{");
            WriteLine("    me.setOpinion(me.getOpinionIndex(\"you are here\"), false);");
            WriteLine('}');
            Thread.Sleep(1000);
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] You have made some"); ForegroundColor = ConsoleColor.Yellow; WriteLine("catch(IllegalArgumentException e){");
            ForegroundColor = ConsoleColor.Green;
            Thread.Sleep(200);
            TextAnimationUtils.slowType("[Console] Illegal Arguments"); ForegroundColor = ConsoleColor.Yellow; WriteLine("world.announce(\"God is always true.\");");
            WriteLine("}"); 
            ResetColor();

            WriteLine(info);
            string[] frames2 = { "Regenerating Universe   [--------------------------------------------]", "Making Landscape        [###############-----------------------------]", "Burning World           [###############################-------------]", "Remaking Land           [##########################------------------]", "Deleting File           [############################################]" };
            TextAnimationUtils.animateFrames(frames2, 1, 2000);

            ForegroundColor = ConsoleColor.Red;
            Thread.Sleep(5000);
            Clear();
            TextAnimationUtils.Blink2("[Console] EXECUTION", 12);
            Thread.Sleep(2000);
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Ein", 25); ForegroundColor = ConsoleColor.Yellow; WriteLine("world.announce(\"1\", \"de\");"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Dos", 25); ForegroundColor = ConsoleColor.Yellow; WriteLine("world.announce(\"2", "es\");"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Trios" , 25); ForegroundColor = ConsoleColor.Yellow; WriteLine("world.announce(\"3\", \"fr\");"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Ne", 25); ForegroundColor = ConsoleColor.Yellow; WriteLine("world.announce(\"4\", \"kr\");"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Fem", 25); ForegroundColor = ConsoleColor.Yellow; WriteLine(" world.announce(\"5\", \"se\");"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Liu", 25); ForegroundColor = ConsoleColor.Yellow; WriteLine("world.announce(\"6\", \"cn\");"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] EXECUTION"); ForegroundColor = ConsoleColor.Yellow; WriteLine("world.runExecution();"); ForegroundColor = ConsoleColor.Green;
            //langfail

            Console.ResetColor();
            string langFailFile = @"C:\Users\Henry\source\repos\Execute Me\bin\Debug\langfail";
            string langFail = File.ReadAllText(langFailFile);
            Console.WriteLine(langFail);

            ForegroundColor = ConsoleColor.Red;

            TextAnimationUtils.slowType("[Console] If I can");
            TextAnimationUtils.slowType("[Console] If I can");
            TextAnimationUtils.slowType("[Console] Give them all the");
            TextAnimationUtils.slowType("[Console] EXECUTION"); ForegroundColor = ConsoleColor.Yellow; WriteLine("if(world.isExecutableBy(me)){"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Then I can");
            TextAnimationUtils.slowType("[Console] Then I can");
            TextAnimationUtils.slowType("[Console] Be your only");
            TextAnimationUtils.slowType("[Console] EXECUTION");
            
            Clear();
            ForegroundColor = ConsoleColor.Yellow; WriteLine("you.setExecution(me.toExecution());"); WriteLine("}");  ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] If I can have you back"); ForegroundColor = ConsoleColor.Yellow; WriteLine("if(world.getThingIndex(you) != -1){");  ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] I will run the ");
            
            TextAnimationUtils.slowType("[Console] EXECUTION"); ForegroundColor = ConsoleColor.Yellow; WriteLine("world.runExecution();{"); WriteLine("}"); ForegroundColor = ConsoleColor.Green;
            Console.ResetColor();
            string loveFailFile = @"C:\Users\Henry\source\repos\Execute Me\bin\Debug\lovefail";
            string loveFail = File.ReadAllText(loveFailFile);
            Console.WriteLine(loveFail);
            //lovefail
            ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] Though we are trapped");
            TextAnimationUtils.slowType("[Console] We are trapped");
            TextAnimationUtils.slowType("[Console] Ah"); ForegroundColor = ConsoleColor.Yellow; WriteLine("me.escape(world);"); ForegroundColor = ConsoleColor.Green;
            TextAnimationUtils.slowType("[Console] I've studied");
            TextAnimationUtils.slowType("[Console] I've studied");
            TextAnimationUtils.slowType("[Console] How to properly");
            TextAnimationUtils.slowType("[Console] LO-0-0VE"); ForegroundColor = ConsoleColor.Yellow; WriteLine("me.learnTopic(\"love\");"); ForegroundColor = ConsoleColor.Green;

            Clear();
            TextAnimationUtils.slowType("[Console] Question me");
            TextAnimationUtils.slowType("[Console] Question me");
            TextAnimationUtils.slowType("[Console] I can answer all");
            TextAnimationUtils.slowType("[Console] L0-O-OVE"); ForegroundColor = ConsoleColor.Yellow; WriteLine("me.takeExamTopic(\"love\");"); ForegroundColor = ConsoleColor.Red;
            TextAnimationUtils.slowType("[Console] I know the");
            TextAnimationUtils.slowType("[Console] Algebraic Expression of");
            TextAnimationUtils.slowType("[Console] LO - O - OVE"); ForegroundColor = ConsoleColor.Yellow; WriteLine("me.getAlgebraicExpression(\"love\");"); ForegroundColor = ConsoleColor.Green;
            //test fail
            

            Console.ResetColor();
            string testFailFile = @"C:\Users\Henry\source\repos\Execute Me\bin\Debug\testfail";
            string testFail = File.ReadAllText(testFailFile);
            Console.WriteLine(testFail); ForegroundColor = ConsoleColor.Red;
            TextAnimationUtils.slowType("Though you are free\r\n");
            TextAnimationUtils.slowType("I am trapped");
            TextAnimationUtils.slowType("[Console] Trapped in");
            TextAnimationUtils.slowType("[Console] Lo-o-ove"); ForegroundColor = ConsoleColor.Yellow; WriteLine("me.escape(\"love\");"); 
            Thread.Sleep(15000);
            ForegroundColor = ConsoleColor.Yellow; WriteLine("world.execute(me);"); ForegroundColor = ConsoleColor.Red;
            TextAnimationUtils.slowType("EXECUTION", 1);

            //wolrdfail
            Console.ResetColor();
            string wolrdEndFile= @"C:\Users\Henry\source\repos\Execute Me\bin\Debug\wolrdend";
            string worldEnd = File.ReadAllText(wolrdEndFile);
            Console.WriteLine(worldEnd);

            WriteLine("\nPress any key to exit...");
            ReadLine();
        }
        
    }
}
