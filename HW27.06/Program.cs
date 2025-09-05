using System;
using System.Runtime.InteropServices;
using System.Threading;

class Program
{
    //1
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    //3
    [DllImport("kernel32.dll")]
    public static extern bool Beep(int frequency, int duration);

    [DllImport("user32.dll")]
    public static extern bool MessageBeep(uint uType);

    static void Main()
    {
        //1
        ShowMessage("My name is VOLODYA YOO", "MY INFO");
        ShowMessage("I teach this C#. It's something with something", "C#");
        ShowMessage("Here is some intro to inherited code", "Topic");

        //3
        Console.WriteLine();
        Console.WriteLine("Generic volume signal...");
        MessageBeep(0x00000000);
        Thread.Sleep(500);

        Beep(800, 300);
        Thread.Sleep(300);

        Beep(1000, 300);
        Thread.Sleep(300);

        Beep(1200, 300);
        Thread.Sleep(300);

        Beep(1000, 500);

        Console.WriteLine("Signal pum-pum-pum...");
        Console.ReadKey();
    }

    static void ShowMessage(string text, string caption)
    {
        Console.WriteLine($"[{caption}] {text}");
        MessageBox(IntPtr.Zero, text, caption, 0);
    }
}

