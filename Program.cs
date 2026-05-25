// Name: Luciano Lucatorto
// Activity: Using Visual Studio and GitHub
// Date: 5/23/2026
// Course: CSC 130
using System;
using System.Windows.Forms;

namespace Activity1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}