using System;
using System.Windows.Forms;
using WPSNET.Common;

namespace Blash
{
    public partial class CalculatorControl
    {
        public CalculatorControl()
        {
            InitializeComponent();
        }

        public void SetTargetPrice(float price)
        {
            nudTargetPrice.Value = (decimal)price;
        }

        public void SetBase(float price, int shares)
        {
            nudBasePrice.Value = (decimal)price;
            nudBaseShares.Value = shares;
        }

        private void _setupUpDownControls(float price)
        {
            int shareMax, shareInc;
            float priceInc;

            if (price < 5f)        { shareMax = 5000; shareInc = 200; priceInc = 0.01f; }
            else if (price < 10f)  { shareMax = 3000; shareInc = 100; priceInc = 0.02f; }
            else if (price < 20f)  { shareMax = 1500; shareInc = 50;  priceInc = 0.05f; }
            else if (price < 40f)  { shareMax = 800;  shareInc = 25;  priceInc = 0.05f; }
            else if (price < 100f) { shareMax = 400;  shareInc = 10;  priceInc = 0.1f;  }
            else if (price < 200f) { shareMax = 200;  shareInc = 5;   priceInc = 0.2f;  }
            else if (price < 500f) { shareMax = 100;  shareInc = 2;   priceInc = 0.5f;  }
            else                   { shareMax = 50;   shareInc = 1;   priceInc = 1f;    }

            nudBaseShares.Increment = shareInc;
            nudBaseShares.Maximum   = shareMax;
            nudBasePrice.Increment  = (decimal)priceInc;
            nudTargetPrice.Increment = (decimal)priceInc;
            nudShares.Increment     = shareInc;
            nudShares.Maximum       = shareMax;
            nudPrice.Increment      = (decimal)priceInc;
        }

        private int   _getBaseShares() => (int)Math.Round(nudBaseShares.Value);
        private float _getBaseCost()   => (float)(nudBasePrice.Value * _getBaseShares());
        private float _getTargetPrice() => (float)nudTargetPrice.Value;
        private float _getPrice()      => (float)nudPrice.Value;
        private int   _getShares()     => (int)Math.Round(nudShares.Value);

        private void _updateAll()
        {
            _updatePrice();
            _updateShares();
        }

        private void _calcAvgPrice()
        {
            float price = _getPrice();
            if (price == 0f) return;

            int shares   = _getBaseShares() + _getShares();
            float cost   = _getBaseCost() + price * _getShares();

            txtPrice.Text     = $"{cost / shares:0.00}";
            txtShares.Text    = $"{shares:0.00}";
            txtPriceCost.Text = $"{_getPrice() * _getShares():0.00}";
            txtShareCost.Text = $"{price * shares:0.00}";
        }

        private void _updatePrice()
        {
            float target = _getTargetPrice();
            if (target == 0f) { _calcAvgPrice(); return; }

            float cost   = _getBaseCost();
            int shares   = _getShares();

            if (cost == 0f || shares == 0) { txtPrice.Text = ""; return; }

            float price = (target * (_getBaseShares() + shares) - cost) / shares;
            if (price > 0f)
            {
                txtPrice.Text     = $"{price:0.00}";
                txtPriceCost.Text = $"{price * shares:0.00}";
            }
            else
            {
                txtPrice.Text = "AVG UP";
            }
        }

        private void _updateShares()
        {
            float target = _getTargetPrice();
            if (target == 0f) { _calcAvgPrice(); return; }

            float cost  = _getBaseCost();
            float price = _getPrice();

            if (cost == 0f || price == 0f) { txtShares.Text = ""; return; }

            if (target == price) { txtShares.Text = "INV"; return; }

            int shares = (int)Math.Round((target * _getBaseShares() - cost) / (price - target));

            if (shares > 0)
            {
                txtShares.Text    = $"{shares}";
                txtShareCost.Text = $"{price * shares:0.00}";
            }
            else if (shares < 0)
            {
                txtShares.Text = "AVG UP";
            }
            else
            {
                txtShares.Text = "INV";
            }
        }

        private void nupBaseShares_ValueChanged(object sender, EventArgs e)   => _updateAll();
        private void nudBasePrice_ValueChanged(object sender, EventArgs e)
        {
            _setupUpDownControls((float)nudBasePrice.Value);
            _updateAll();
        }
        private void nudTargetPrice_ValueChanged(object sender, EventArgs e)
        {
            _setupUpDownControls((float)nudTargetPrice.Value);
            _updateAll();
        }
        private void updShares_ValueChanged(object sender, EventArgs e)        => _updatePrice();
        private void nudPrice_ValueChanged(object sender, EventArgs e)
        {
            _setupUpDownControls((float)nudPrice.Value);
            _updateShares();
        }

        private void CalculatorControl_Resize(object sender, EventArgs e)
        {
        }
    }
}
