using System;
using System.Diagnostics;
using DBExt;
using Stock;
using UI;
using Winsock;

namespace Blash
{
    public class Spider
    {

        private int _assignIndex = 0;
        private decimal _lowestPrice = decimal.MaxValue;

        public string Symbol { get; private set; }

        public int BuyingPercentThreashold { get; private set; } = 2;
        public decimal MinimumUnit { get; private set; } = 0.5m;

        public decimal InvestmentAvailable { get; set; } = 30000m;

        private int _accumlativeUnits = 0;
        public decimal AccumlativeUnits
        {
            get
            {
                return _accumlativeUnits;
            }
        }

        private decimal _shares;
        public decimal Shares
        {
            get
            {
                return _shares;
            }
        }

        private decimal _investedAmount = 0m;
        public decimal InvestedAmount
        {
            get
            {
                return _investedAmount;
            }
        }


        public Spider(string ticker)
        {
            Symbol = ticker;
        }

        public Spider(string ticker, int buyingThreadold, decimal percentUnit)
        {
            Symbol = ticker;
            BuyingPercentThreashold = buyingThreadold;
            MinimumUnit = percentUnit;
        }

        private int _calcUnits(decimal percent)
        {
            return (int)Math.Round(Math.Floor(percent * 100m / MinimumUnit));
        }

        private decimal _calcShares(decimal price, int units)
        {
            return InvestmentAvailable * units / 100m / price;
        }

        private void _printInfo(int Days, decimal percent, DateTime T, decimal price, int units)
        {
            // Dim newLowest As String = IIf(_lowestPrice = price, "***New Low***", String.Empty)

            Debug.Print($"({_assignIndex}) {Days} days down {percent * 100m:0.00}% - {T:yyyy-MM-dd}: {units} units asssigned, price = {price:0.00}, shares = {_calcShares(price, units):0.000}, total units = {_accumlativeUnits}, lowest = ${_lowestPrice:0.00}");
        }

        private bool _assignLowestPrice(decimal price, bool downSideOnly)
        {

            if (downSideOnly && _lowestPrice == decimal.MaxValue)
            {
                return false;
            }
            bool retVal = false;
            if (price < _lowestPrice)
            {
                _lowestPrice = price;
                retVal = true;
            }
            // Debug.Print($"***DOWN***")
            else if ((double)price > (double)_lowestPrice * (1d + BuyingPercentThreashold / 100d))
            {
                if (!downSideOnly)
                {
                    _lowestPrice = price;
                    retVal = true;
                    Debug.Print($"***UP***");
                }
            }
            return retVal;
        }

        private int _assignUnits(QuoteSeries quotes, int Index, int Days)
        {

            decimal price = (decimal)quotes[Index].C;


            decimal percent = 1 - (decimal)quotes[Index].C / (decimal)quotes[Index - 1].C;
            int intPercent = (int)Math.Round(100m * percent);
            int units = 0;
            if (Days == 1)
            {
                if (intPercent >= BuyingPercentThreashold)
                {
                    units = _calcUnits(percent);
                }
                else if (_assignLowestPrice(price, true))
                {
                    units = 2;
                }
            }
            else if (Days == 2)
            {
                decimal prevPercent = 1 - (decimal)quotes[Index - 1].C / (decimal)quotes[Index - 2].C;
                int prevIntPercent = (int)Math.Round(100m * prevPercent);
                if (prevIntPercent >= BuyingPercentThreashold)
                {
                    units = _calcUnits(percent);
                    if (units == 0)
                    {
                        units = 1;
                    }
                }
                else
                {
                    percent = 1 - (decimal)quotes[Index].C / (decimal)quotes[Index - 2].C;
                    intPercent = (int)Math.Round(100m * percent);
                    if (intPercent >= BuyingPercentThreashold)
                    {
                        units = _calcUnits(percent);
                    }
                    else if (_assignLowestPrice(price, true))
                    {
                        units = 2;
                    }
                }
                if (units == 1)
                {
                    units = 2;
                }
            }
            else
            {
                units = _calcUnits(percent);
                if (units < 2)
                {
                    units = 2;
                }
            }

            if (units > 0)
            {
                if (_lowestPrice == decimal.MaxValue)
                {
                    _lowestPrice = price;
                }
                else if (_lowestPrice != price)
                {
                    _assignLowestPrice(price, false);
                }
                _assignIndex += 1;
                _accumlativeUnits += units;
                _shares += _calcShares(price, units);
                _investedAmount += InvestmentAvailable * units / 100m;
                _printInfo(Days, percent, quotes[Index].T, price, units);
            }
            return units;
        }

        public void Backtest(QuoteSeries quotes, int intYear)
        {
            _assignIndex = 0;
            _accumlativeUnits = 0;
            _shares = 0m;
            _investedAmount = 0m;
            _lowestPrice = decimal.MaxValue;

            var BegDate = new DateTime(intYear, 1, 1);
            var EndDate = new DateTime(intYear, 12, 31);
            var negs = new int[11];
            var p1 = new int[16];
            var p2 = new int[16];
            int totalUnits = 0;
            const int LeadingDays = 10;

            Debug.Assert(quotes.Count > LeadingDays && quotes[LeadingDays].T < BegDate); // otherwise load more leading data

            for (int i = 0, loopTo = quotes.Count - 1; i <= loopTo; i++)
            {
                if (quotes[i].T < BegDate || quotes[i].T > EndDate)
                {
                    continue;
                }
                if (quotes[i].C <= quotes[i - 1].C)
                {
                    negs[0] += 1;
                    if (quotes[i - 1].C <= quotes[i - 2].C)
                    {
                        negs[1] += 1;
                        if (quotes[i - 2].C <= quotes[i - 3].C)
                        {
                            negs[2] += 1;
                            if (quotes[i - 3].C <= quotes[i - 4].C)
                            {
                                negs[3] += 1;
                                if (quotes[i - 4].C <= quotes[i - 5].C)
                                {
                                    negs[4] += 1;
                                    if (i > 5)
                                    {
                                        if (quotes[i - 5].C <= quotes[i - 6].C)
                                        {
                                            negs[5] += 1;
                                            if (quotes[i - 6].C <= quotes[i - 7].C)
                                            {
                                                negs[6] += 1;
                                                if (quotes[i - 7].C <= quotes[i - 8].C)
                                                {
                                                    negs[7] += 1;
                                                    if (i > 8)
                                                    {
                                                        if (quotes[i - 8].C <= quotes[i - 9].C)
                                                        {
                                                            negs[8] += 1;
                                                            totalUnits += _assignUnits(quotes, i, 9);
                                                        }
                                                        else
                                                        {
                                                            totalUnits += _assignUnits(quotes, i, 8);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    totalUnits += _assignUnits(quotes, i, 7);
                                                }
                                            }
                                            else
                                            {
                                                totalUnits += _assignUnits(quotes, i, 6);
                                            }
                                        }
                                        else
                                        {
                                            totalUnits += _assignUnits(quotes, i, 5);
                                        }
                                    }
                                }
                                else
                                {
                                    totalUnits += _assignUnits(quotes, i, 4);
                                }
                            }
                            else
                            {
                                totalUnits += _assignUnits(quotes, i, 3);
                            }
                        }
                        else
                        {
                            int downPercent = (int)(100 - 100 * quotes[i].C / quotes[i - 2].C);
                            p2[downPercent] += 1;
                            totalUnits += _assignUnits(quotes, i, 2);
                        }
                    }
                    else
                    {
                        int downPercent = (int)(100 - 100 * quotes[i].C / quotes[i - 1].C);
                        p1[downPercent] += 1;
                        totalUnits += _assignUnits(quotes, i, 1);
                    }
                }
            }

            Debug.Print($"Total units assigned = {totalUnits}");
            Debug.Print($"Total shares purchased = {_shares:0.000}");
            Debug.Print($"Amount invested = ${_investedAmount:0}");
            Debug.Print($"Average Purchase Price = ${_investedAmount / _shares:0.00}");

            Debug.Print($"Total number of Quotes = {quotes.Count}");
            for (int i = 0; i <= 9; i++)
                Debug.Print($"Down consecutive days, {i + 1} , {negs[i]}");

            for (int i = 0; i <= 15; i++)
                Debug.Print($"1 Day Percentage Down, [{i}], {p1[i]}");

            for (int i = 0; i <= 15; i++)
                Debug.Print($"2 Day Percentage Down, [{i}], {p2[i]}");

        }


    }
}