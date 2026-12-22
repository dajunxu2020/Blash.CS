using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace WPSNET.Common
{
    public static class ListViewExtensions
    {
        public static void Populate(this ListView listView, IEnumerable<object> data, string[]? members = null)
        {
            string[] formats = new string[members?.Length ?? 0];
            Func<object, object?>[] extractors = new Func<object, object?>[members?.Length ?? 0];

            if (members != null)
            {
                for (int i = 0; i < members.Length; i++)
                {
                    string[] elements = members[i].Split(':');
                    string name = elements.Length == 2 ? elements[0] : members[i];
                    formats[i] = elements.Length == 2 ? elements[1] : string.Empty;

                    string capturedName = name;
                    extractors[i] = obj => GetMemberValue(obj, capturedName);
                }
            }

            List<ListViewItem> items = new List<ListViewItem>();
            foreach (object dataItem in data)
            {
                ListViewItem item = new ListViewItem();
                if (members == null)
                {
                    item.Text = dataItem?.ToString() ?? string.Empty;
                }
                else
                {
                    for (int i = 0; i < members.Length; i++)
                    {
                        object? val = extractors[i](dataItem);
                        string s = GetFormattedValue(val, formats[i]);
                        if (item.SubItems.Count < i + 1)
                            item.SubItems.Add(s);
                        else
                            item.SubItems[i].Text = s;
                    }
                }
                item.Tag = dataItem;
                items.Add(item);
            }
            ListViewItem[] itemArray = items.ToArray();
            listView.BeginUpdate();
            listView.Items.AddRange(itemArray);
            listView.EndUpdate();
        }

        private static readonly Type[] _extensionTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => { try { return a.GetTypes(); } catch { return Type.EmptyTypes; } })
            .Where(t => t.IsSealed && !t.IsGenericType && !t.IsNested &&
                        t.IsDefined(typeof(System.Runtime.CompilerServices.ExtensionAttribute), false))
            .ToArray();

        private static object? GetMemberValue(object obj, string path)
        {
            object? current = obj;
            foreach (string part in path.Split('.'))
            {
                if (current == null) return null;

                if (part.EndsWith("()"))
                {
                    string methodName = part.Substring(0, part.Length - 2);
                    var method = current.GetType().GetMethod(methodName);
                    if (method != null)
                    {
                        current = method.Invoke(current, null);
                    }
                    else
                    {
                        current = InvokeExtensionMethod(current, methodName);
                    }
                }
                else
                {
                    current = current.GetType().GetProperty(part)?.GetValue(current);
                }
            }
            return current;
        }

        private static object? InvokeExtensionMethod(object obj, string methodName)
        {
            foreach (var type in _extensionTypes)
            {
                var method = type.GetMethod(methodName,
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                if (method != null && method.GetParameters().Length == 1 &&
                    method.GetParameters()[0].ParameterType.IsAssignableFrom(obj.GetType()))
                {
                    return method.Invoke(null, new[] { obj });
                }
            }
            return null;
        }

        private static object? GetPropertyValue(object obj, string propertyName)
        {
            return obj.GetType().GetProperty(propertyName)?.GetValue(obj);
        }

        private static string GetFormattedValue(object? val, string format)
        {
            if (val == null) return string.Empty;
            if (string.IsNullOrEmpty(format)) return val.ToString() ?? string.Empty;

            if (val is IFormattable formattable)
                return formattable.ToString(format, null);

            return val.ToString() ?? string.Empty;
        }

        public static ListViewItem? SelectedItem(this ListView listView)
        {
            if (listView.SelectedItems.Count > 0)
                return listView.SelectedItems[0];
            //return listView.FocusedItem;
            return null;
        }

        public static string SelectedText(this ListView listView, int index)
        {
            if (listView.SelectedItems.Count == 0)
                return string.Empty;

            ListViewItem item = listView.SelectedItems[0];
            if (item.SubItems.Count < index + 1)
            {
                return string.Empty;
            }
            return item.SubItems[index].Text ?? string.Empty;
        }

        public static void AddSubitem(this ListView listView, ListViewItem item, int index, string value)
        {
            if (item.SubItems.Count - 1 < index)
            {
                for (int i = item.SubItems.Count; i <= index; i++)
                    item.SubItems.Add("");
            }
            item.SubItems[index].Text = value;
        }

        public static void SetItemTotal(this ListView listView, string title, int index)
        {
            if (listView.Items.Count > 0)
                title = $"{title} [{listView.Items.Count}]";
            listView.Columns[index].Text = title;
        }

        public static void SetItemTotal(this ListView listView, string title, Control titleControl)
        {
            if (listView.Items.Count > 0)
                title = $"{title} [{listView.Items.Count}]";
            titleControl.Text = title;
        }

        public static int CheckCount(this ListView lv)
        {
            int count = 0;
            foreach (ListViewItem item in lv.Items)
            {
                if (item != null && item.Checked)
                    count++;
            }
            return count;
        }

        public static void ClearAll(this ListView lv)
        {
            foreach (ListViewItem Item in lv.Items)
            {
                Item.Checked = false;
            }
        }

        public static void CheckAll(this ListView lv)
        {
            foreach (ListViewItem Item in lv.Items)
            {
                Item.Checked = true;
            }
        }

        public static void HighlightColumn(this ListView listView, int columnIndex, Color? color = null)
        {
            //listView.OwnerDraw = true;
            var highlightColor = color ?? Color.Yellow;

            //listView.DrawColumnHeader += (s, e) => e.DrawDefault = true;
            listView.DrawItem += (s, e) => e.DrawDefault = false;

            listView.DrawSubItem += (s, e) =>
            {
                if (e.ColumnIndex == columnIndex)
                {
                    e.Graphics.FillRectangle(new SolidBrush(highlightColor), e.Bounds);
                    TextRenderer.DrawText(e.Graphics, e.SubItem?.Text, e.Item?.Font, e.Bounds, e.Item?.ForeColor ?? Color.Black, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                }
                else
                {
                    e.DrawDefault = true;
                }
            };
        }

        public static void SetItem(this ListView lv, int ID)
        {
            foreach (ListViewItem item in lv.Items)
            {
#if false
                BaseObject? obj = item.Tag as BaseObject;
                Debug.Assert(obj != null);
                if (obj.ID == ID)
                {
                    item.EnsureVisible();
                    return;
                }
#endif
            }
        }

        public static void UpdateFromObject(this ListViewItem item, object data, params string[] properties)
        {
            if (item == null || data == null || properties == null) return;

            if (item.ListView != null && item.ListView.InvokeRequired)
            {
                item.ListView.Invoke(new Action(() => item.UpdateFromObject(data, properties)));
                return;
            }

            for (int i = 0; i < properties.Length; i++)
            {
                string value = GetValueComplex(data, properties[i]);

                if (i == 0) item.Text = value;
                else
                {
                    while (item.SubItems.Count <= i) item.SubItems.Add(string.Empty);
                    item.SubItems[i].Text = value;
                }
            }
        }

        private static string GetValueComplex(object obj, string expression)
        {
            if (obj == null) return string.Empty;

            string[] expParts = expression.Split(new[] { ':' }, 2);
            string path = expParts[0];
            string format = expParts.Length > 1 ? expParts[1] : string.Empty;

            string[] parts = path.Split('.');
            object? current = obj;

            foreach (string part in parts)
            {
                if (current == null) return string.Empty;

                if (part.EndsWith("()"))
                {
                    string methodName = part.Substring(0, part.Length - 2);
                    current = InvokeMethodOrExtension(current, methodName);
                }
                else
                {
                    PropertyInfo? prop = current.GetType().GetProperty(part);
                    if (prop == null) return $"[Prop {part} nan]";
                    current = prop.GetValue(current, null);
                }
            }

            if (current == null) return string.Empty;

            return !string.IsNullOrEmpty(format) ? string.Format("{0:" + format + "}", current) : current.ToString() ?? string.Empty;
        }

        private static object? InvokeMethodOrExtension(object target, string methodName)
        {
            Type type = target.GetType();

            // 1. Try Instance Method
            MethodInfo? method = type.GetMethod(methodName, Type.EmptyTypes);
            if (method != null) return method.Invoke(target, null);

            // 2. Try Extension Method
            // We look through all loaded assemblies for a static method 
            // marked with [ExtensionAttribute] that matches our name and target type.
            var extensionMethod = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t => t.IsSealed && !t.IsGenericType && !t.IsNested)
                .SelectMany(t => t.GetMethods(BindingFlags.Static | BindingFlags.Public))
                .Where(m => m.IsDefined(typeof(ExtensionAttribute), false))
                .FirstOrDefault(m => m.Name == methodName && m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType.IsAssignableFrom(type));

            if (extensionMethod != null)
            {
                return extensionMethod.Invoke(null, new[] { target });
            }

            return $"[Method {methodName} nan]";
        }

        public static void Populate2(this ListView listView, IEnumerable<object> data, params string[] properties)
        {
            if (listView == null || data == null || properties == null) return;

            // Thread-safety: Ensure we are on the UI thread
            if (listView.InvokeRequired)
            {
                listView.Invoke(new Action(() => listView.Populate(data, properties)));
                return;
            }

            try
            {
                List<ListViewItem> items = new List<ListViewItem>();
                foreach (object obj in data)
                {
                    if (obj == null) continue;

                    // Create a new item (the first property will be the main text)
                    ListViewItem item = new ListViewItem();

                    // Use our previously created extension to fill the item
                    item.UpdateFromObject(obj, properties);
                    item.Tag = obj;
                    items.Add(item);

                }
                listView.BeginUpdate();
                listView.Items.Clear();
                listView.Items.AddRange(items.ToArray());
            }
            finally
            {
                listView.EndUpdate();
            }
        }

        public static void Populate(this ListView listView, IEnumerable<object> data, Action<ListViewItem, object> updateAction)
        {
            if (listView == null || data == null || updateAction == null) return;

            // Thread-safety: Ensure we are on the UI thread
            if (listView.InvokeRequired)
            {
                listView.Invoke(new Action(() => listView.Populate(data, updateAction)));
                return;
            }

            try
            {
                List<ListViewItem> items = new List<ListViewItem>();
                foreach (object obj in data)
                {
                    if (obj == null) continue;

                    // Create a new item (the first property will be the main text)
                    ListViewItem item = new ListViewItem();

                    // Use our previously created extension to fill the item
                    //item.UpdateFromObject(obj, properties);
                    item.Tag = obj;
                    updateAction(item, obj);
                    items.Add(item);

                }
                listView.BeginUpdate();
                listView.Items.Clear();
                listView.Items.AddRange(items.ToArray());
            }
            finally
            {
                listView.EndUpdate();
            }
        }

    }

    public static class ListViewItemExtensions
    {
        private static readonly ConditionalWeakTable<ListViewItem, object> _disabled = new();

        public static void Disable(this ListViewItem item)
        {
            _disabled.AddOrUpdate(item, true);
            item.ForeColor = Color.Gray;
        }

        public static void Enable(this ListViewItem item)
        {
            _disabled.Remove(item);
            item.ForeColor = SystemColors.WindowText;
        }

        public static bool IsEnabled(this ListViewItem item) => !_disabled.TryGetValue(item, out _);

        public static void PreventDisabledSelection(this ListView listView)
        {
            listView.ItemSelectionChanged += (s, e) =>
            {
                if (!e.Item.IsEnabled() && e.IsSelected)
                    e.Item.Selected = false;
            };

            listView.ItemCheck += (s, e) =>
            {
                if (!listView.Items[e.Index].IsEnabled())
                    e.NewValue = e.CurrentValue;
            };
        }


    }


}
