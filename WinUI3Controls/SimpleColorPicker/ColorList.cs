using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;

namespace AssyntSoftware.WinUI3Controls;

public partial class ColorList : Grid
{
    public SimpleColorPicker? Owner { get; set; }

    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new ColorListAutomationPeer(this);
    }
}
