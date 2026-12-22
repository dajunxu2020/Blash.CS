using System.ComponentModel;

namespace UI
{

    public partial class InfoGrid
    {

        public enum ResizeMode
        {
            Auto = 0,
            Fixed = 1,
            Percent = 2
        }

        public struct Cell
        {
            public Panel Frame;
            public Control Label;
            public Control Text;
        }

        private Cell[] m_Cells;
        private FlowDirection m_FlowDirection = FlowDirection.LeftToRight;

        private ResizeMode m_CellTextMode;
        private float m_CellTextWidth;
        private HorizontalAlignment m_TextAlign = HorizontalAlignment.Right;
        private float m_LabelSpacing;
        private float m_Margin;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public short Rows
        {
            get
            {
                return (short)layoutTable.RowCount;
            }
            set
            {
                layoutTable.RowStyles.Clear();
                layoutTable.RowCount = value;
                for (int i = 1, loopTo = value; i <= loopTo; i++)
                    layoutTable.RowStyles.Add(new RowStyle(SizeType.Percent, (float)(100d / layoutTable.RowCount)));
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public short Columns
        {
            get
            {
                return (short)layoutTable.ColumnCount;
            }
            set
            {
                layoutTable.ColumnStyles.Clear();
                layoutTable.ColumnCount = value;
                for (int i = 1, loopTo = value; i <= loopTo; i++)
                    layoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, (float)(100d / layoutTable.ColumnCount)));
            }
        }

        [DefaultValue(FlowDirection.LeftToRight)]
        public FlowDirection Direction
        {
            get
            {
                return m_FlowDirection;
            }
            set
            {
                m_FlowDirection = value;
            }
        }

        [DefaultValue(HorizontalAlignment.Right)]
        public HorizontalAlignment TextAlign
        {
            get
            {
                return m_TextAlign;
            }
            set
            {
                m_TextAlign = value;
            }
        }

        [DefaultValue("")]
        public string Caption
        {
            get
            {
                return grpInfoTable.Text;
            }
            set
            {
                grpInfoTable.Text = value;
            }
        }

        [DefaultValue(0f)]
        public float LabelSpacing
        {
            get
            {
                return m_LabelSpacing;
            }
            set
            {
                m_LabelSpacing = value;
            }
        }

        public InfoGrid()
        {
            InitializeComponent();
        }

        public void SetCellTextWidth(ResizeMode Mode, float Width)
        {
            m_CellTextMode = Mode;
            m_CellTextWidth = Width;
        }

        private void _SetTextboxProps(TextBox TextObj)
        {
            TextObj.TextAlign = HorizontalAlignment.Right;
            TextObj.BorderStyle = BorderStyle.None;
        }

        private void _SetLabelProps(Label LabelObj)
        {
            var NewFont = new Font(LabelObj.Font, FontStyle.Bold);
            LabelObj.Font = NewFont;
            LabelObj.TextAlign = ContentAlignment.MiddleRight;
            LabelObj.BorderStyle = BorderStyle.None;
        }

        public void AddItem(string CellLabel, string CellText)
        {
            TextBox TextObj = null;
            Label LabelObj = null;
            if (!string.IsNullOrEmpty(CellLabel) & !string.IsNullOrEmpty(CellText))
            {
                TextObj = new TextBox();
                LabelObj = new Label();
                TextObj.Text = CellText;
                LabelObj.Text = CellLabel;
                _SetLabelProps(LabelObj);
                _SetTextboxProps(TextObj);
            }
            AddItem(LabelObj, TextObj);
        }

        public void AddItem(string CellLabel, Control TextObj)
        {
            var LabelObj = new Label();
            LabelObj.Text = CellLabel;
            _SetLabelProps(LabelObj);
            AddItem(LabelObj, TextObj);
        }

        public void AddItem(Control LabelObj, string Text)
        {
            var TextObj = new TextBox();
            TextObj.Text = Text;
            _SetTextboxProps(TextObj);
            AddItem(LabelObj, TextObj);
        }

        public void AddItem(Control LabelObj, Control TextObj)
        {
            if (m_Cells is not null && m_Cells.Length > 0)
            {
                Array.Resize(ref m_Cells, m_Cells.Length + 1);
            }
            else
            {
                m_Cells = new Cell[1];
            }
            int I = m_Cells.Length - 1;
            var Container = new Panel();
            m_Cells[I].Frame = Container;
            m_Cells[I].Text = TextObj;
            m_Cells[I].Label = LabelObj;
            if (TextObj is null & LabelObj is null)
            {
                return;
            }

            // flow direction only supports horizontal or vertical
            // layoutTable.GetCellPosition()

            int row;
            int col;
            if (m_FlowDirection == FlowDirection.LeftToRight | m_FlowDirection == FlowDirection.RightToLeft)
            {
                col = (m_Cells.Length - 1) / layoutTable.ColumnCount;
                row = (m_Cells.Length - 1) % layoutTable.ColumnCount;
            }
            else
            {
                row = (m_Cells.Length - 1) / layoutTable.RowCount;
                col = (m_Cells.Length - 1) % layoutTable.RowCount;
            }
            layoutTable.Controls.Add(Container, row, col);
            Container.Dock = DockStyle.Fill;
            Container.Controls.Add(LabelObj);
            Container.Controls.Add(TextObj);

            var rect = Container.ClientRectangle;

            if (m_CellTextMode == ResizeMode.Auto)
            {
                m_CellTextMode = ResizeMode.Percent;
                m_CellTextWidth = 60f;
            }

            LabelObj.Location = new Point(0, 0);
            if (m_CellTextMode == ResizeMode.Fixed)
            {
                TextObj.Size = new Size((int)Math.Round(m_CellTextWidth), rect.Height);
            }
            else if (m_CellTextMode == ResizeMode.Percent)
            {
                TextObj.Size = new Size((int)Math.Round(rect.Width * m_CellTextWidth / 100f), rect.Height);
            }
            LabelObj.Size = new Size((int)Math.Round(rect.Width - TextObj.Width - m_LabelSpacing), rect.Height);
            TextObj.Location = new Point((int)Math.Round(LabelObj.Width + m_LabelSpacing), (int)Math.Round((rect.Height - TextObj.Height) / 2d));

            LabelObj.BackColor = BackColor;
            LabelObj.ForeColor = ForeColor;

            TextObj.BackColor = BackColor;
            TextObj.ForeColor = ForeColor;

            Container.Visible = true;
            LabelObj.Visible = true;
            TextObj.Visible = true;

        }

        public void ClearItems()
        {
            if (m_Cells is not null && m_Cells.Length > 0)
            {
                for (int i = 0, loopTo = m_Cells.Length - 1; i <= loopTo; i++)
                {
                    m_Cells[i].Frame.Dispose();
                    m_Cells[i].Label.Dispose();
                    m_Cells[i].Text.Dispose();
                }
                m_Cells = null;
            }
            layoutTable.ColumnCount = 0;
            layoutTable.RowCount = 0;
            layoutTable.RowStyles.Clear();
            layoutTable.ColumnStyles.Clear();
        }

    }
}