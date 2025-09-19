using System.Text;

namespace BarlangokGUI;

public partial class FrmBarlangok : Form
{
    private const string BarlangokFile = "..\\..\\..\\..\\BarlangokCLI\\resources\\barlangok.txt";
    private List<Barlang> barlangok = [];
    private Barlang? kivBarlang = null;

    public FrmBarlangok()
    {
        InitializeComponent();
        this.Load += FrmBarlangok_Load;
        txtAzonosito.TextChanged += TxtAzonosito_TextChanged;
        btnBarlangKeresese.Click += BtnBarlangKeresese_Click;
        btnAdatokMentese.Click += BtnAdatokMentese_Click;
    }

    private void BtnAdatokMentese_Click(object? sender, EventArgs e)
    {
        if (kivBarlang is null) return;
        if (!int.TryParse(txtHosszusag.Text, out _) 
            || !int.TryParse(txtMelyseg.Text, out _)) return;

        try
        {
            kivBarlang.Hossz = int.Parse(txtHosszusag.Text);
            kivBarlang.Melyseg = int.Parse(txtMelyseg.Text);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                caption: "hibás érték!",
                text: ex.Message,
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Warning);
        }
        finally
        {
            txtAzonosito.Text = string.Empty;
        }
    }

    private void BtnBarlangKeresese_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtAzonosito.Text, out _)) return;

        kivBarlang = barlangok
            .SingleOrDefault(b => b.Azon == int.Parse(txtAzonosito.Text));

        if (kivBarlang is null)
        {
            MessageBox.Show(
                caption: "hiba",
                text: "Ezzel az azonosítóval nem létezik barlang!",
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Error);

            txtAzonosito.Text = string.Empty;
            txtAzonosito.Focus();

            return;
        }

        txtHosszusag.Enabled = true;
        txtMelyseg.Enabled = true;

        lblBarlangNeve.Text = $"{kivBarlang.Nev}";
        txtHosszusag.Text = $"{kivBarlang.Hossz}";
        txtMelyseg.Text = $"{kivBarlang.Melyseg}";

        btnAdatokMentese.Enabled = true;
    }

    private void TxtAzonosito_TextChanged(object? sender, EventArgs e)
    {
        kivBarlang = null;

        lblBarlangNeve.Text = string.Empty;
        txtHosszusag.Text = string.Empty;
        txtMelyseg.Text = string.Empty;

        txtHosszusag.Enabled = false;
        txtMelyseg.Enabled = false;

        btnAdatokMentese.Enabled = false;
    }

    private void FrmBarlangok_Load(object? sender, EventArgs e)
    {
        using StreamReader sr = new(BarlangokFile, Encoding.UTF8);
        _ = sr.ReadLine();
        while (!sr.EndOfStream) barlangok.Add(new(sr.ReadLine()!));
    }
}
