using System;

namespace ConsoleApp3_1
{
    // Clasa principala care porneste aplicatia
    internal static class Program
    {
        [STAThread]
        // Punctul de intrare in aplicatie
        private static void Main()
        {
            using (var win = new Window3D())
            {
                // Ruleaza fereastra la aproximativ 60 FPS
                win.Run(60.0);
            }
        }
    }
}
