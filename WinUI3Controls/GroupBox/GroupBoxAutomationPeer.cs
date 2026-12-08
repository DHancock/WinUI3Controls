using Microsoft.UI.Xaml.Automation.Peers;

namespace AssyntSoftware.WinUI3Controls;

public partial class GroupBoxAutomationPeer : FrameworkElementAutomationPeer
{
    public GroupBoxAutomationPeer(GroupBox control) : base(control)
    {
    }

    protected override string GetClassNameCore()
    {
        return nameof(GroupBox);
    }

    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.Group;
    }

    protected override string GetNameCore()
    {
        string name = base.GetNameCore(); // the attached property, or empty if not present

        if (string.IsNullOrEmpty(name) && ((GroupBox)Owner).Heading is string str)
        {
            return str;
        }

        return name;
    }
}
