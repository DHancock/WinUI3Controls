using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

using System;
using System.Numerics;

using Windows.UI;

namespace AssyntSoftware.WinUI3Controls;

public sealed partial class ColorListItem : UserControl
{
    private readonly float zoomFactor;

    private ColorListItem()
    {
        InitializeComponent();
    }

    public ColorListItem(int x, int y, double zoomFactor, Style? style, Color color) : this()
    {
        X = x;
        Y = y;

        this.zoomFactor = (float)zoomFactor;

        if (style is not null)
        {
            border.Style = style;
        }

        border.Background = new SolidColorBrush(color);

        ScaleTransition = new Vector3Transition() { Duration = TimeSpan.FromMilliseconds(200) };

        Grid.SetRow(this, y);
        Grid.SetColumn(this, x);
    }

    protected override void OnTapped(TappedRoutedEventArgs e) => Invoke();

    public void ResetZoom()
    {
        Canvas.SetZIndex(this, 0);
        Scale = Vector3.One;
    }

    public void ZoomOut()
    {
        CenterPoint = new Vector3((float)(ActualWidth / 2.0), (float)(ActualHeight / 2.0), 1.0f);
        Canvas.SetZIndex(this, 1);
        Scale = new Vector3(zoomFactor, zoomFactor, 1.0f);
    }

    public bool IsSelected
    {
        get => Scale != Vector3.One;
        set => ResetZoom();
    }

    public void Invoke()
    {
        ResetZoom();  

        ColorList? parent = Parent as ColorList;
        SimpleColorPicker? owner = parent?.Owner;

        if (owner is not null)
        {
            owner.IsFlyoutOpen = false;
            owner.SetPickedColor(this);
        }
    }
               
    public int X { get; private set; }
    public int Y { get; private set; }
    public Color Color => ((SolidColorBrush)border.Background).Color;

    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new ColorListItemAutomationPeer(this);
    }
}

