using System.ComponentModel;
using System.Diagnostics;

namespace WPSNET.UI
{

    public class DataGridViewCalendarCell : DataGridViewTextBoxCell
    {

        internal const string DATAGRIDVIEWCALENDAR_defaultFormat = "yyyy-MM-dd HH:mm:ss";

        //private string format = string.Empty;

        private DateTime minimum;
        private DateTime? _defaultValue;

        public DataGridViewCalendarCell()
            : base()
        {
        }

        public override void InitializeEditingControl(int rowIndex, object
            initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
        {
            // Set the value of the editing control to the current cell value.
            base.InitializeEditingControl(rowIndex, initialFormattedValue,
                dataGridViewCellStyle);
            DataGridViewCalendarEditingControl ctl =
                DataGridView.EditingControl as DataGridViewCalendarEditingControl;
            // Use the default row value when Value property is null.
            if (this.Value == null)
            {
                ctl.Value = (DateTime)this.DefaultNewRowValue;
            }
            else
            {
                ctl.Value = (DateTime)this.Value;
            }
        }

        public override Type EditType
        {
            get
            {
                // Return the type of the editing control that CalendarCell uses.
                return typeof(DataGridViewCalendarEditingControl);
            }
        }

        public override Type ValueType
        {
            get
            {
                // Return the type of the value that CalendarCell contains.

                return typeof(DateTime);
            }
        }

        public override object DefaultNewRowValue
        {
            get
            {
                return _defaultValue ?? DateTime.Now;
            }
        }

        public DateTime? DefaultValue
        {
            get => _defaultValue;
            set => _defaultValue = value;
        }

        internal void UpdateDefaultValue(DateTime value)
        {
            _defaultValue = value;
        }

        private DataGridViewCalendarEditingControl EditingCalendar
        {
            get
            {
                return this.DataGridView.EditingControl as DataGridViewCalendarEditingControl;
            }
        }

        protected override object GetFormattedValue(object value,
                                                       int rowIndex,
                                                       ref DataGridViewCellStyle cellStyle,
                                                       TypeConverter valueTypeConverter,
                                                       TypeConverter formattedValueTypeConverter,
                                                       DataGridViewDataErrorContexts context)
        {
            string fmt = cellStyle.NullValue?.ToString() ?? DATAGRIDVIEWCALENDAR_defaultFormat;
            return ((DateTime)value).ToString(fmt);
        }

        private bool OwnsEditingCalendar(int rowIndex)
        {
            if (rowIndex == -1 || this.DataGridView == null)
            {
                return false;
            }
            DataGridViewCalendarEditingControl calendarEditingControl = this.DataGridView.EditingControl as DataGridViewCalendarEditingControl;
            return calendarEditingControl != null && rowIndex == ((IDataGridViewEditingControl)calendarEditingControl).EditingControlRowIndex;
        }

        public DateTime Minimum
        {

            get
            {
                return this.minimum;
            }

            set
            {
                if (this.minimum != value)
                {
                    SetMinimum(this.RowIndex, value);
                    OnCommonChange();
                }
            }
        }

        internal void SetMinimum(int rowIndex, DateTime value)
        {
            this.minimum = value;
#if false
            if (this.minimum > this.maximum)
            {
                this.maximum = value;
            }
#endif
            object cellValue = GetValue(rowIndex);
            if (cellValue != null)
            {
                DateTime currentValue = System.Convert.ToDateTime(cellValue);
                DateTime constrainedValue = Constrain(currentValue);
                if (constrainedValue != currentValue)
                {
                    SetValue(rowIndex, constrainedValue);
                }
            }
            Debug.Assert(this.minimum == value);
            if (OwnsEditingDateTimePicker(rowIndex))
            {
                this.EditingCalendar.MinDate = value;
            }
        }

        private DateTime Constrain(DateTime value)
        {
            //Debug.Assert(this.minimum <= this.maximum);
            if (value < this.minimum)
            {
                value = this.minimum;
            }
            //if (value > this.maximum)
            //{
            //    value = this.maximum;
            //}
            return value;
        }

        private bool OwnsEditingDateTimePicker(int rowIndex)
        {
            if (rowIndex == -1 || this.DataGridView == null)
            {
                return false;
            }
            DataGridViewCalendarEditingControl calendarEditingControl = this.DataGridView.EditingControl as DataGridViewCalendarEditingControl;
            return calendarEditingControl != null && rowIndex == ((IDataGridViewEditingControl)calendarEditingControl).EditingControlRowIndex;
        }

        internal void SetFormat(int rowIndex, string value)
        {
            this.Style.NullValue = value;
            if (OwnsEditingCalendar(rowIndex))
            {
                this.EditingCalendar.Format = DateTimePickerFormat.Custom;
                this.EditingCalendar.CustomFormat = value;
            }
        }

        public string Format
        {

            get
            {

                return this.Style.NullValue?.ToString() ?? DATAGRIDVIEWCALENDAR_defaultFormat;
            }

            set
            {
                if (this.Style.NullValue == null || (this.Style.NullValue != null && this.Style.NullValue.ToString() != value))
                {
                    SetFormat(this.RowIndex, value);
                    OnCommonChange();
                }
            }
        }

        private void OnCommonChange()
        {
            if (this.DataGridView != null && !this.DataGridView.IsDisposed && !this.DataGridView.Disposing)
            {
                if (this.RowIndex == -1)
                {
                    // Invalidate and autosize column
                    this.DataGridView.InvalidateColumn(this.ColumnIndex);

                    // TODO: Add code to autosize the cell's column, the rows, the column headers 
                    // and the row headers depending on their autosize settings.
                    // The DataGridView control does not expose a public method that takes care of this.
                }
                else
                {
                    // The DataGridView control exposes a public method called UpdateCellValue
                    // that invalidates the cell so that it gets repainted and also triggers all
                    // the necessary autosizing: the cell's column and/or row, the column headers
                    // and the row headers are autosized depending on their autosize settings.
                    this.DataGridView.UpdateCellValue(this.ColumnIndex, this.RowIndex);
                }
            }
        }

        /// <summary>
        /// DetachEditingControl gets called by the DataGridView control when the editing session is ending
        /// </summary>
        [
            EditorBrowsable(EditorBrowsableState.Advanced)
        ]
        public override void DetachEditingControl()
        {
            DataGridView dataGridView = this.DataGridView;
            if (dataGridView == null || dataGridView.EditingControl == null)
            {
                throw new InvalidOperationException("Cell is detached or its grid has no editing control.");
            }

            DateTimePicker calendar = dataGridView.EditingControl as DateTimePicker;
            if (calendar != null)
            {
                // Editing controls get recycled. Indeed, when a DataGridViewNumericUpDownCell cell gets edited
                // after another DataGridViewNumericUpDownCell cell, the same editing control gets reused for 
                // performance reasons (to avoid an unnecessary control destruction and creation). 
                // Here the undo buffer of the TextBox inside the NumericUpDown control gets cleared to avoid
                // interferences between the editing sessions.
                //TextBox textBox = numericUpDown.Controls[1] as TextBox;
                //if (textBox != null)
                //{
                //    textBox.ClearUndo();
                //}
            }
            base.DetachEditingControl();
        }

    }
}