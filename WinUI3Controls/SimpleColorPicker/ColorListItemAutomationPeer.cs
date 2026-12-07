using Microsoft.UI;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;

namespace AssyntSoftware.WinUI3Controls;

public partial class ColorListItemAutomationPeer : FrameworkElementAutomationPeer, ISelectionItemProvider, IInvokeProvider
{
    public ColorListItemAutomationPeer(ColorListItem control) : base(control)
    {
    }

    protected override string GetClassNameCore()
    {
        return "ColorListItem";
    }

    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.ListItem;
    }

    protected override object GetPatternCore(PatternInterface patternInterface)
    {
        if (patternInterface == PatternInterface.Invoke)
        {
            return this;
        }

        if (patternInterface == PatternInterface.SelectionItem)
        {
            return this;
        }

        return base.GetPatternCore(patternInterface);
    }

    protected override string GetNameCore()
    {
        //string name = base.GetNameCore(); // the attached property, or empty if not present

        // the narator will ready all items in the grid one by one when it's opened
        // that's 190 of them for the default large palette, which is completely impractical
        // 
        // https://github.com/microsoft/microsoft-ui-xaml/issues/10303

        // closest match so may not differentiate between similar colors 
        return ColorHelper.ToDisplayName(((ColorListItem)Owner).Color);
    }
    
    protected override int GetSizeOfSetCore()
    {
        ColorList? parent = ((ColorListItem)Owner).Parent as ColorList;

        if (parent is not null)
        {
            return parent.Children.Count;
        }

        return base.GetSizeOfSetCore();
    }

    protected override int GetPositionInSetCore()
    {
        ColorList? parent = ((ColorListItem)Owner).Parent as ColorList;

        if (parent is not null)
        {
            return parent.Children.IndexOf(Owner) + 1;   // use row definitions etc
        }

        return base.GetPositionInSetCore();
    }


    public void Invoke() => ((ColorListItem)Owner).Invoke();

    public void AddToSelection()
    {
        throw new System.NotImplementedException();
    }

    public void RemoveFromSelection()
    {
        throw new System.NotImplementedException();
    }

    public void Select() => Invoke();

    public bool IsSelected => ((ColorListItem)Owner).IsSelected;

    public IRawElementProviderSimple SelectionContainer => ProviderFromPeer(FrameworkElementAutomationPeer.CreatePeerForElement(Owner));
}
