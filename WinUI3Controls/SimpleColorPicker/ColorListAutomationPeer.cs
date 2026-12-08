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
        return nameof(ColorList);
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
        foreach (UIElement? element in ((ColorList)Owner).Children)
        {
            if ((element is ColorListItem item) && item.IsSelected)
            {
                return new IRawElementProviderSimple[1] { ProviderFromPeer(new ColorListItemAutomationPeer(item)) };
            }
        }
        
        return [];
    }

    public bool CanSelectMultiple => false;
    public bool IsSelectionRequired => false;
}
