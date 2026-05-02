using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

public class StackPanel : System.Windows.Controls.Panel, System.Windows.Controls.Primitives.IScrollInfo
{
    public StackPanel()
    {
        this.Orientation = System.Windows.Controls.Orientation.Vertical;
    } 
}