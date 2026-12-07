using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;

using System.Linq;

namespace AssyntSoftware.WinUI3Controls;

public partial class ColorListAutomationPeer : FrameworkElementAutomationPeer, ISelectionProvider
{
    public ColorListAutomationPeer(ColorList control) : base(control)
    {
    }

    protected override string GetClassNameCore()
    {
        return "ColorList";
    }

    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.List;
    }

    protected override object GetPatternCore(PatternInterface patternInterface)
    {
        if (patternInterface == PatternInterface.Selection)
        {
            return this;
        }

        return base.GetPatternCore(patternInterface);
    }


    public IRawElementProviderSimple[] GetSelection()
    {
        ColorList? list = (ColorList)Owner;

        if (list is not null)
        {
            ColorListItem? item = list.Children.FirstOrDefault(x => ((ColorListItem)x)?.IsSelected == true) as ColorListItem;

            if (item is not null)
            {
                IRawElementProviderSimple[] array = new IRawElementProviderSimple[1];
                array[0] = ProviderFromPeer(new ColorListItemAutomationPeer(item));

            }
        }

        return [];
    }

    public bool CanSelectMultiple => false;
    public bool IsSelectionRequired => false;
}
