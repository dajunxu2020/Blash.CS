using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using Microsoft.VisualBasic;

namespace Winsock
{

    /// <summary>
/// Winsock designer class provides designer time support for the Winsock component.
/// </summary>
    public class WinsockDesigner : ComponentDesigner
    {

        private DesignerActionListCollection lists;

        /// <summary>
    /// Creates a new instance of the WinsockDesigner class.
    /// </summary>
    /// <remarks></remarks>
        public WinsockDesigner()
        {
        }

        /// <summary>
    /// Initializes this instance of the WinsockDesigner class.
    /// </summary>
    /// <param name="component">The base component of the designer.</param>
        public override void Initialize(IComponent component)
        {
            base.Initialize(component);
        }

        /// <summary>
    /// Gets the Verb collection.
    /// </summary>
    /// <remarks>
    /// The Verb collection is used to display links at the
    /// bottom of the description in the Properties pane.
    /// </remarks>
        public override DesignerVerbCollection Verbs
        {
            get
            {
                return new DesignerVerbCollection();
            }
        }

        /// <summary>
    /// Gets the Action list collection.
    /// </summary>
    /// <remarks>
    /// The Action list collection is used for the Smart Tag
    /// popup to provide easy access to various properties/actions.
    /// </remarks>
        public override DesignerActionListCollection ActionLists
        {
            get
            {
                if (lists is null)
                {
                    lists = new DesignerActionListCollection();
                    lists.Add(new WinsockActionList(Component));
                }
                return lists;
            }
        }

    }

    /// <summary>
/// Provides the action list for the Winsock component during design time.
/// </summary>
    public class WinsockActionList : DesignerActionList
    {

        private Winsock _wsk;
        private DesignerActionUIService designerActionUISvc = null;

        /// <summary>
    /// Initializes a new instance of the WinsockActionList class.
    /// </summary>
    /// <param name="component">The component used in initialization.</param>
        public WinsockActionList(IComponent component) : base(component)
        {
            _wsk = (Winsock)component;

            designerActionUISvc = (DesignerActionUIService)GetService(typeof(DesignerActionUIService));
        }

        /// <summary>
    /// Gets or sets a value indicating if Legacy support should be used or not.
    /// </summary>
    /// <remarks>Legacy support is to support older winsock style connections.</remarks>
        public bool LegacySupport
        {
            get
            {
                return _wsk.LegacySupport;
            }
            set
            {
                GetPropertyByName("LegacySupport").SetValue(_wsk, value);
                designerActionUISvc.Refresh(Component);
            }
        }

        /// <summary>
    /// Gets or sets the winsock protocol to use when communicating with the remote computer.
    /// </summary>
        public WinsockProtocols Protocol
        {
            get
            {
                return _wsk.Protocol;
            }
            set
            {
                GetPropertyByName("Protocol").SetValue(_wsk, value);
                designerActionUISvc.Refresh(Component);
            }
        }

        /// <summary>
    /// Builds and retrieves the Action list itself.
    /// </summary>
        public override DesignerActionItemCollection GetSortedActionItems()
        {
            var items = new DesignerActionItemCollection();

            // create the headers
            items.Add(new DesignerActionHeaderItem("Appearance & Behavior"));
            // items.Add(New DesignerActionHeaderItem("Events"))
            items.Add(new DesignerActionHeaderItem("About"));

            // add the properties
            items.Add(new DesignerActionPropertyItem("LegacySupport", "Legacy Support", "Appearance & Behavior", "Enables legacy (VB6) send/receive support."));
            items.Add(new DesignerActionPropertyItem("Protocol", "Protocol", "Appearance & Behavior", "Specifies whether the component should use the TCP or UDP protocol."));

            // add the events
            // items.Add(New DesignerActionMethodItem(Me, "TriggerEvent", "Connected", "Events", "Takes you to the handler for the Connected event.", False))
            // items.Add(New DesignerActionMethodItem(Me, "TriggerEvent", "ConnectionRequest", "Events", "Takes you to the handler for the ConnectionRequest event.", False))
            // items.Add(New DesignerActionMethodItem(Me, "TriggerEvent", "DataArrival", "Events", "Takes you to the handler for the DataArrival event.", False))
            // items.Add(New DesignerActionMethodItem(Me, "TriggerEvent", "Disconnected", "Events", "Takes you to the handler for the Disconnected event.", False))
            // items.Add(New DesignerActionMethodItem(Me, "TriggerEvent", "ErrorReceived", "Events", "Takes you to the handler for the ErrorReceived event.", False))
            // items.Add(New DesignerActionMethodItem(Me, "TriggerEvent", "StateChanged", "Events", "Takes you to the handler for the StateChanged event.", False))

            // add support items
            items.Add(new DesignerActionMethodItem(this, "ShowAbout", "About Winsock 2007", "About", "Displays the about box.", false));
            items.Add(new DesignerActionMethodItem(this, "LaunchWebSite", "Kolkman Koding Website", "About", "Opens the author's website.", false));

            return items;
        }

        /// <summary>
    /// Gets the property information by the given name.
    /// </summary>
    /// <param name="propName">The name of the property to get.</param>
        private PropertyDescriptor GetPropertyByName(string propName)
        {
            PropertyDescriptor prop;
            prop = TypeDescriptor.GetProperties(_wsk)[propName];
            if (prop is null)
            {
                throw new ArgumentException("Invalid property.", propName);
            }
            else
            {
                return prop;
            }
        }

        /// <summary>
    /// Shows the about box.
    /// </summary>
        public void ShowAbout()
        {
            var f = new frmAbout();
            f.ShowDialog();
        }

        /// <summary>
    /// Launches the author's website.
    /// </summary>
        public void LaunchWebSite()
        {
            Process.Start("http://borvik.gotdns.com/kolkmankoding/");
        }

        /// <summary>
    /// Placeholder for subroutines to trigger going to the event code.
    /// </summary>
        public void TriggerEvent()
        {
            Interaction.MsgBox("Not implemented yet...");
        }

    }
}