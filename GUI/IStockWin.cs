using System.Windows.Forms;
using DBExt;
using Stock;
using UI;
using Winsock;

namespace Blash
{
    public interface IStockWin
    {
        string StockName { get; set; }
        Form WinForm { get; }
    }
}