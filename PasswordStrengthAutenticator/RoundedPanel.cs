/*
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordStrengthAutenticator
{
    internal class RoundedPanel
    {

    }
}
*/
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundedPanel : Panel
{
    public int CornerRadius { get; set; } = 20;

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        SetRoundedRegion();
    }

    private void SetRoundedRegion()
    {
        GraphicsPath path = new GraphicsPath();

        path.StartFigure();
        path.AddArc(0, 0, CornerRadius, CornerRadius, 180, 90);
        path.AddArc(Width - CornerRadius, 0, CornerRadius, CornerRadius, 270, 90);
        path.AddArc(Width - CornerRadius, Height - CornerRadius, CornerRadius, CornerRadius, 0, 90);
        path.AddArc(0, Height - CornerRadius, CornerRadius, CornerRadius, 90, 90);
        path.CloseFigure();

        this.Region = new Region(path);
    }
}