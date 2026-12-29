using System;
using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Drawing;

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
        BackColor = Color.FromArgb(250,246,255);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        ClientSize = new Size(420, 374);
        Add(new Label { Text="MaterialGram", Font=new Font("Segoe UI", 19, FontStyle.Bold) }, 18, 46);
        Add(new Label { Text="api_id" }, 78, 24);
        Add(id,104,30);
        Add(new Label { Text="api_hash" },146,24);
        Add(hash,172,30);
        Add(remember,213,30);
        Add(next,258,46);
        Add(keys,322,32);
        next.Click += Open;
        keys.LinkClicked += Website;
        AcceptButton = next;
    }

    void Add(Control control, int y, int h)
    {
        control.SetBounds(30,y,360,h);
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
