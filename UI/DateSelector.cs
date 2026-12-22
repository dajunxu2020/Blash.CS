namespace UI
{
    public partial class DateSelector
    {

        private DateTime[] m_Dates = null;

        private bool m_Scrolling = false;

        private int m_Index = -1;
        private bool m_NumUpDownChanging = false;
        private bool m_DateTimePickerChanging = false;
        private bool m_ScrollChanging = false;
        private bool m_FirstEndScroll = false;

        private HScrollBar BudyScrollBar;
        private int m_SmallChange;
        private int m_LargeChange;

        public event ValueChangingEventHandler ValueChanging;

        public delegate void ValueChangingEventHandler(DateTime OldValue, DateTime NewValue, ref bool Cancel);
        public event ValueChangedEventHandler ValueChanged;

        public delegate void ValueChangedEventHandler(DateTime Value);

        public DateSelector()
        {
            // This call is required by the Windows Form Designer.
            InitializeComponent();
            dtpDate = _dtpDate;
            _dtpDate.Name = "dtpDate";
            //Value = _value;

            // Add any initialization after the InitializeComponent() call.
        }

        public void SetActiveDates(DateTime[] Dates, HScrollBar Scrollbar, int ScrollMinimum)
        {
            // m_Dates must be sorted priro to set to this function
            BudyScrollBar = Scrollbar;
            m_Dates = Dates;
            udDate.Minimum = 0m;
            udDate.Maximum = m_Dates.Length - 1;
            dtpDate.MaxDate = m_Dates[m_Dates.Length - 1];
            dtpDate.MinDate = m_Dates[0];
            if (ScrollMinimum < m_Dates.Length - 1)
            {
                m_SmallChange = Scrollbar.SmallChange;
                m_LargeChange = Scrollbar.LargeChange;
                BudyScrollBar.Scroll += BudyScrollBar_Scroll;
                BudyScrollBar.ValueChanged += BudyScrollBar_ValueChanged;
                Scrollbar.Minimum = ScrollMinimum;
                Scrollbar.Maximum = m_Dates.Length - 1;
                Scrollbar.Enabled = true;
            }
            else
            {
                Scrollbar.Enabled = false;
            }
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public DateTime Value
        {
            get
            {
                if (m_Index < 0)
                {
                    return default;
                }
                else
                {
                    return m_Dates[m_Index];
                }
            }
            set
            {
                _changeValue(value);
            }
        }

        private DateTime _getValue(int Index)
        {
            if (Index < 0 || Index >= m_Dates.Length)
            {
                return default;
            }
            else
            {
                return m_Dates[Index];
            }
        }

        private void _changeValue(DateTime value, bool mustSet = false)
        {
            if (m_Dates is null)
            {
                return;
            }
            int index = Array.BinarySearch(m_Dates, value);
            if (!mustSet)
            {
                if (index < 0 || index == m_Index)
                {
                    return;
                }
            }
            if (m_Index >= 0)
            {
                bool Cancel = false;
                ValueChanging?.Invoke(m_Dates[m_Index], m_Dates[index], ref Cancel);
                if (Cancel == true)
                {
                    return;
                }
            }
            m_Index = index;
            dtpDate.Value = value;
            udDate.Value = m_Index;
            BudyScrollBar.Value = m_Index;
            if (!m_Scrolling)
            {
                ValueChanged?.Invoke(m_Dates[m_Index]);
            }
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            if (m_DateTimePickerChanging || m_Scrolling || m_Dates is null)
            {
                m_DateTimePickerChanging = false;
                return;
            }
            m_NumUpDownChanging = true;
            _changeValue(dtpDate.Value);
        }

        private void udDate_ValueChanged(object sender, EventArgs e)
        {
            if (m_NumUpDownChanging || m_Scrolling || m_Dates is null)
            {
                m_NumUpDownChanging = false;
                return;
            }
            m_DateTimePickerChanging = true;
            _changeValue(m_Dates[(int)Math.Round(udDate.Value)]);
        }

        private void _resetChanges(int value)
        {
            int newChange;
            if (value + BudyScrollBar.SmallChange > BudyScrollBar.Maximum - 1)
            {
                newChange = (int)Math.Round(BudyScrollBar.SmallChange / 2d);
                if (newChange == 0)
                {
                    BudyScrollBar.SmallChange = 1;
                }
                else
                {
                    BudyScrollBar.SmallChange = newChange;
                }
            }
            else if (BudyScrollBar.SmallChange < m_SmallChange)
            {
                BudyScrollBar.SmallChange += 1;
            }
            if (value + BudyScrollBar.LargeChange > BudyScrollBar.Maximum - 1)
            {
                newChange = (int)Math.Round(BudyScrollBar.LargeChange / 2d);
                if (newChange == 0)
                {
                    BudyScrollBar.LargeChange = 1;
                }
                else
                {
                    BudyScrollBar.LargeChange = newChange;
                }
            }
            else if (BudyScrollBar.LargeChange < m_LargeChange)
            {
                BudyScrollBar.LargeChange += 1;
            }
        }

        private void BudyScrollBar_Scroll(object sender, ScrollEventArgs e)
        {
            switch (e.Type)
            {
                case ScrollEventType.EndScroll:
                    {
                        m_Scrolling = false;
                        if (m_FirstEndScroll)
                        {
                            m_FirstEndScroll = false;
                        }
                        else
                        {
                            m_FirstEndScroll = true;
                            _changeValue(m_Dates[e.NewValue], true);
                        }

                        break;
                    }

                default:
                    {
                        m_FirstEndScroll = false;
                        m_Scrolling = true;
                        _changeValue(m_Dates[e.NewValue]);
                        break;
                    }
            }
            _resetChanges(e.NewValue);
        }

        private void BudyScrollBar_ValueChanged(object sender, EventArgs e)
        {
            // _changeValue(m_Dates(BudyScrollBar.Value))
        }
    }
}