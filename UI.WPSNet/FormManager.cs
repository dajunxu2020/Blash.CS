using System.Diagnostics;

namespace WPSNET.UI
{

    public interface IManagedForm;// {}

    public interface IProgressiveLoading
    {
        Task LoadDataAsync(StepProgress sp);
        //Task BindUIAsync(StepProgress sp);
    }

    //single instance interface
    public interface ISingleInstanceForm : IManagedForm
    {
        internal void SetFormData(params object[] args);
        public static virtual Form Open(IWin32Window owner, params object[] args) { throw new NotImplementedException("This is the single instance implementation"); }
    }

    //multi-instance interface
    public interface IMultiInstanceForm<TKey> : IManagedForm
    {
        public static virtual Form Open(TKey key, IWin32Window owner, params object[] args) { throw new NotImplementedException("This is the multi-instance implementation"); }
    }

    //don't use FormManager if the window is intend to use as a modal dialog; the FormManager is only used for managing modeless windows/dialog
    public class FormManager<TForm, TKey>
        where TForm : Form, IManagedForm
        where TKey : notnull
    {
        private readonly Dictionary<TKey, (TForm form, int order)> _instances;
        private readonly object _lock = new object();
        private int _insertionOrder = 0;

        public bool OnTop { get; set; } = true;

        public int MaxInstances { get; set; } = 99;

        public FormManager()
        {
            _instances = new Dictionary<TKey, (TForm, int)>();
        }

        protected virtual void handleMaxInstances()
        {
            //throw new InvalidOperationException($"Maximum limit of {MaxInstances} windows reached.");
            //In .NET 7+, Dictionary maintains insertion order as an implementation detail.
            var oldest = _instances.Values.OrderBy(v => v.order).FirstOrDefault();
            if (oldest.form != null)
                oldest.form.Close();
        }

        public TForm Show(TKey key, IWin32Window owner, params object[] args)
        {
            if (_instances.Count >= MaxInstances)
            {
                handleMaxInstances();
            }

            lock (_lock)
            {

                if (_instances.TryGetValue(key, out var existing) && !existing.form.IsDisposed)
                {
                    Debug.Assert(!existing.form.Modal);
                    if (existing.form.WindowState == FormWindowState.Minimized)
                        existing.form.WindowState = FormWindowState.Normal;
                    ISingleInstanceForm? singleForm = existing.form as ISingleInstanceForm;
                    if (singleForm != null)
                        singleForm.SetFormData(args);
                    existing.form.Activate();
                    if (this.OnTop)
                        existing.form.BringToFront();
                    return existing.form;
                }

                TForm newForm = (TForm?)Activator.CreateInstance(typeof(TForm), args)!;
                newForm.FormClosed += (s, e) => _instances.Remove(key);
                _instances[key] = (newForm, _insertionOrder++);
                var actualOwner = owner ?? Form.ActiveForm;
                if (actualOwner != null && actualOwner != newForm)
                    newForm.Show(actualOwner);
                else
                    newForm.Show();
                return newForm;
            }

        }

        public async Task<TForm> ShowAsync(TKey key, IWin32Window owner, string progressTitle, int steps, params object[] args)
        {
            lock (_lock)
            {
                if (_instances.TryGetValue(key, out var existing) && !existing.form.IsDisposed)
                {
                    if (existing.form.WindowState == FormWindowState.Minimized)
                        existing.form.WindowState = FormWindowState.Normal;
                    ISingleInstanceForm? singleForm = existing.form as ISingleInstanceForm;
                    if (singleForm != null)
                        singleForm.SetFormData(args);
                    existing.form.Activate();
                    if (this.OnTop)
                        existing.form.BringToFront();
                    return existing.form;
                }
            }

            if (_instances.Count >= MaxInstances)
                handleMaxInstances();

            TForm newForm = (TForm?)Activator.CreateInstance(typeof(TForm), args)!;

            if (newForm is IProgressiveLoading bindable)
            {
                var progressor = new InfoProgressor2(progressTitle, false, owner);
                StepProgress sp = new StepProgress(steps, progressor);
                await bindable.LoadDataAsync(sp);
                //await bindable.BindUIAsync(sp);
                sp.Report(string.Empty);
            }

            lock (_lock)
            {
                newForm.FormClosed += (s, e) => _instances.Remove(key);
                _instances[key] = (newForm, _insertionOrder++);
                var actualOwner = owner ?? Form.ActiveForm;
                if (actualOwner != null && actualOwner != newForm)
                    newForm.Show(actualOwner);
                else
                    newForm.Show();
                return newForm;
            }
        }

        public void Clear()
        {
            lock (_lock)
            {
                foreach (var instance in _instances.Values)
                {
                    if (!instance.form.IsDisposed)
                        instance.form.Dispose();
                }
                _instances.Clear();
            }
        }
    }

    public class SingleFormManager<TForm> : FormManager<TForm, Type>
       where TForm : Form, ISingleInstanceForm
    {
        public TForm Show(IWin32Window owner, params object[] args)
        {
            return this.Show(typeof(TForm), owner, args);
        }
    }

}
