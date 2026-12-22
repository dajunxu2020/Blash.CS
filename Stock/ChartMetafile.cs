using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Stock
{
    internal class ChartMetafile
    {
        // references
        // http://support.microsoft.com/kb/323530
        // http://www.java2s.com/Code/CSharp/2D-Graphics/CreateMetafileMemory.htm
        // http://www.dotnet247.com/247reference/msgs/23/118514.aspx

        [DllImport("user32.dll", EntryPoint = "OpenClipboard", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern bool OpenClipboard(IntPtr hWnd);
        [DllImport("user32.dll", EntryPoint = "EmptyClipboard", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern bool EmptyClipboard();
        [DllImport("user32.dll", EntryPoint = "SetClipboardData", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern IntPtr SetClipboardData(int uFormat, IntPtr hWnd);
        [DllImport("user32.dll", EntryPoint = "CloseClipboard", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern bool CloseClipboard();
        [DllImport("gdi32.dll", EntryPoint = "CopyEnhMetaFileA", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern IntPtr CopyEnhMetaFile(IntPtr hemfSrc, IntPtr hNULL);
        [DllImport("gdi32.dll", EntryPoint = "DeleteEnhMetaFile", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern bool DeleteEnhMetaFile(IntPtr hemfSrc);

        // Metafile mf is set to a state that is not valid inside this function.
        public static bool PutEnhMetafileOnClipboard(IntPtr hWnd, Metafile mf)
        {
            bool bResult = false;
            IntPtr hEMF = mf.GetHenhmetafile(); // invalidates mf
            if (hEMF != IntPtr.Zero)
            {
                IntPtr hEMF2 = CopyEnhMetaFile(hEMF, IntPtr.Zero);
                if (hEMF2 != IntPtr.Zero)
                {
                    if (OpenClipboard(hWnd))
                    {
                        if (EmptyClipboard())
                        {
                            IntPtr hRes = SetClipboardData(14, hEMF2);    // 14 == CF_ENHMETAFILE
                            bResult = hRes == hEMF2;
                            CloseClipboard();
                        }
                    }
                }
                DeleteEnhMetaFile(hEMF);
            }
            return bResult;
        }

        public Metafile Create(string FilePath, ChartGraphics FromCg, Rectangle BoundBox, bool SimpleChart, QuoteStyle style, TimeFrameValue tf, LevelLabel labeling, TimeMode tm)
        {
            var cg = new ChartGraphics();

            using var refBitmap = new Bitmap(1, 1);
            using var refG = Graphics.FromImage(refBitmap);
            var hdc = refG.GetHdc();
            var mf = new Metafile(FilePath, hdc, BoundBox, MetafileFrameUnit.Pixel);
            refG.ReleaseHdc(hdc);

            using var g = Graphics.FromImage(mf);
            g.PageUnit = GraphicsUnit.Pixel;
            g.Clear(Color.White);

            cg.PriceLevels = FromCg.PriceLevels;
            cg.SetSecurityInfo(FromCg.Security);
            cg.Shading = FromCg.Shading;
            cg.SetQuotes(FromCg.Quotes, true);
            cg.ResizeLayout(BoundBox, SimpleChart);
            cg.SetPriceRange(FromCg.MinPrice, FromCg.MaxPrice);
            cg.Paint(g, style, tf, labeling, tm);

            return mf;
        }
    }
}
