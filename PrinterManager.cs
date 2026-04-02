using System.Drawing;
using System.Drawing.Printing;

namespace AlabsiDicomPrinter
{
    public static class PrinterManager
    {
        public static string SelectedPrinter = "";

        public static void Print(Bitmap bitmap)
        {
            PrintDocument pd = new PrintDocument();

            if (!string.IsNullOrEmpty(SelectedPrinter))
                pd.PrinterSettings.PrinterName = SelectedPrinter;

            pd.PrintPage += (s, e) =>
            {
                e.Graphics.DrawImage(bitmap, 0, 0);
            };

            pd.Print();
        }
    }
}