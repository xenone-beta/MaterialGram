using System;
using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

[assembly: System.Reflection.AssemblyTitle("MaterialGram")]
[assembly: System.Reflection.AssemblyProduct("MaterialGram")]

internal sealed class Launcher : Form
{
    static string protocol;
    static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MaterialGram.Windows");
    static readonly string Settings = Path.Combine(Folder, "api.bin");
    readonly TextBox id = new TextBox();
    readonly TextBox hash = new TextBox { UseSystemPasswordChar = true };
    readonly CheckBox remember = new CheckBox { Text = "Запомнить на этом ПК", Checked = true };
    readonly Button next = new Button { Text = "Открыть MaterialGram", BackColor = Color.FromArgb(103,80,164), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
    readonly LinkLabel keys = new LinkLabel { Text = "Получить ключи на my.telegram.org" };

    Launcher()
    {
        Text = "MaterialGram";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Font = new Font("Segoe UI", 11);
        BackColor = Color.FromArgb(248,246,255);
        ForeColor = Color.FromArgb(30,26,44);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(464,528);
        DoubleBuffered = true;
        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Assets","MaterialGram.png");
        var logo = new PictureBox { SizeMode=PictureBoxSizeMode.Zoom, BackColor=Color.Transparent };
        logo.Image = File.Exists(path) ? Image.FromFile(path) : Icon.ToBitmap();
        logo.SetBounds(28,30,76,76);
        Controls.Add(logo);
        Add(new Label { Text="MaterialGram", Font=new Font("Segoe UI",21,FontStyle.Bold), BackColor=Color.Transparent }, 116,33,318,44);
        Add(new Label { Text="Клиент Telegram для Windows", ForeColor=Color.FromArgb(81,70,113), BackColor=Color.Transparent }, 119,78,316,28);
        Add(new Label { Text="Ключи приложения", Font=new Font("Segoe UI Semibold",14) }, 31,150,390,34);
        Field(id,"api_id",200);
        Field(hash,"api_hash",280);
        Add(remember,34,358,394,30);
        next.FlatAppearance.BorderSize = 0;
        next.FlatAppearance.MouseOverBackColor = Color.FromArgb(90,58,162);
        next.FlatAppearance.MouseDownBackColor = Color.FromArgb(69,43,136);
        Add(next,32,404,400,48);
        using(var outline = Rounded(0,0,400,48,24)) next.Region = new Region(outline);
        keys.TextAlign=ContentAlignment.MiddleCenter;
        keys.LinkBehavior=LinkBehavior.HoverUnderline;
        keys.LinkColor=Color.FromArgb(92,62,162);
        Add(keys,32,465,400,32);
        next.Click += Open;
        keys.LinkClicked += Website;
        AcceptButton = next;
    }

    static GraphicsPath Rounded(int x,int y,int width,int height,int radius)
    {
        int d=2*radius;
        var p=new GraphicsPath();
        p.AddArc(x,y,d,d,180,90);
        p.AddArc(x+width-d,y,d,d,270,90);
        p.AddArc(x+width-d,y+height-d,d,d,0,90);
        p.AddArc(x,y+height-d,d,d,90,90);
        p.CloseFigure();
        return p;
    }

    void Field(TextBox box, string label, int y)
    {
        box.AccessibleName=label;
        box.BorderStyle=BorderStyle.None;
        box.BackColor=Color.FromArgb(237,232,248);
        box.ForeColor=ForeColor;
        box.GotFocus += FocusChanged;
        box.LostFocus += FocusChanged;
        Add(new Label { Text=label, ForeColor=Color.FromArgb(81,70,113) },34,y,390,22);
        Add(box,48,y+35,368,28);
    }

    void FocusChanged(object sender, EventArgs e)
    {
        Invalidate();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
        using(var fill=new LinearGradientBrush(new Rectangle(0,0,464,132),Color.FromArgb(229,219,255),Color.FromArgb(214,247,241),18f))
            e.Graphics.FillRectangle(fill,0,0,464,132);
        foreach(var box in new[]{id,hash})
        {
            if(box==null || box.Top==0)continue;
            using(var shape=Rounded(32,box.Top-11,400,44,12))
            using(var b=new SolidBrush(box.BackColor))
            using(var p=new Pen(Color.FromArgb(103,80,164),2))
            {
                e.Graphics.FillPath(b,shape);
                if(box.Focused)e.Graphics.DrawPath(p,shape);
            }
        }
    }

    void Add(Control control, int x, int y, int width, int height)
    {
        control.SetBounds(x,y,width,height);
        Controls.Add(control);
    }


    void Website(object sender, LinkLabelLinkClickedEventArgs e)
    {
        Process.Start("https://my.telegram.org/apps");
    }

    void Open(object sender, EventArgs e)
    {
        int number;
        string secret = hash.Text.Trim();
        if (!int.TryParse(id.Text.Trim(),out number) || number <= 0 || !Regex.IsMatch(secret, @"\A[0-9a-fA-F]{32}\z"))
        {
            MessageBox.Show("Проверьте api_id и 32 символа api_hash.");
            return;
        }
        try
        {
            if (remember.Checked)
            {
                Directory.CreateDirectory(Folder);
                File.WriteAllBytes(Settings, ProtectedData.Protect(Encoding.UTF8.GetBytes(number + "\n" + secret), null, DataProtectionScope.CurrentUser));
            }
            else if (File.Exists(Settings)) File.Delete(Settings);
            Launch(number.ToString(),secret);
            Close();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    static void Launch(string number, string secret)
    {
        string dir = AppDomain.CurrentDomain.BaseDirectory;
        var start = new ProcessStartInfo(Path.Combine(dir,"MaterialGram.Client.exe")) { WorkingDirectory=dir, UseShellExecute=false };
        start.EnvironmentVariables["MG_API_ID"]=number;
        start.EnvironmentVariables["MG_API_HASH"]=secret;
        if (protocol != null) start.Arguments = "\"" + protocol + "\"";
        Process.Start(start);
    }

    [STAThread]
    static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        if (args.Length == 1 && args[0].StartsWith("----ms-protocol:",StringComparison.Ordinal)
            && args[0].IndexOfAny(new char[] { '"', '\\', '\r', '\n' }) < 0)
        {
            protocol = args[0];
        }
        if (File.Exists(Settings) && Array.IndexOf(args,"--setup") < 0 && (Control.ModifierKeys & Keys.Shift)==0)
        {
            try
            {
                var values=Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(Settings),null,DataProtectionScope.CurrentUser)).Split('\n');
                Launch(values[0],values[1]);
                return;
            }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }
        Application.Run(new Launcher());
    }
}
