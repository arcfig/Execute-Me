using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
using System.Threading;

namespace Execute_Me
{
    internal class TextAnimationUtils
    {
        public static void Blink(string text, int blinkCount = 5, int onTime = 500, int offTime = 200) {
            CursorVisible = false;
            for (int i = 0; i < blinkCount; i++)
            {
                WriteLine(text);
                Thread.Sleep(onTime);
                Clear();
                Thread.Sleep(offTime);
            }
            WriteLine(text);
            CursorVisible = true;
        }

        public static void Blink1(string text, int blinkCount = 5, int onTime = 500, int offTime = 200)
        {
            CursorVisible = false;
            for (int i = 0; i < blinkCount; i++)
            {
                WriteLine(text); ForegroundColor = ConsoleColor.Yellow;
                WriteLine("me.lookFor(you, world);"); ForegroundColor = ConsoleColor.Red;
                Thread.Sleep(onTime);
                Clear();
                Thread.Sleep(offTime);
            }
            WriteLine(text);
            CursorVisible = true;
        }

        public static void Blink2(string text, int blinkCount = 5, int onTime = 400, int offTime = 400)
        {
            CursorVisible = false;
            for (int i = 0; i < blinkCount; i++)
            {
                WriteLine(text); ForegroundColor = ConsoleColor.Yellow;
                WriteLine("world.runExecution();"); ForegroundColor = ConsoleColor.Red;
                Thread.Sleep(onTime);
                Clear();
                Thread.Sleep(offTime);
            }
            WriteLine(text);
            CursorVisible = true;
        }

        public static void slowType(string text, int sleepTimer = 37)
        {

            for (int i = 0; i < text.Length; i++)
            {
                Write(text[i]);
                Thread.Sleep(sleepTimer);
            }
            WriteLine("");

        }
        public static void slowType1(string text, int sleepTimer = 37)
        {

            for (int i = 0; i < text.Length; i++)
            {
                Write(text[i]);
                Thread.Sleep(sleepTimer);
            }
            Write("");

        }

        public static void currentLineCount(string text) {
            for (int i = 0; i< 100; ++i)
            {
                Console.Write("\r" + text, i);
            }
        }

        public static void animateFrames(string[] frames, int repetitions = 1, int delay = 1000) {
            for (int i = 0; i < repetitions; i++)
            {
                foreach (string frame in frames)
                {
                    Console.Write("\r" + frame + "\r");
                    Thread.Sleep(delay);
                }
            }
        }

    }
}
