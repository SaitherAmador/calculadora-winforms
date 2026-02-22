using System;
using System.Drawing;
using System.Windows.Forms;

namespace Calculadora
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormCalculadora());
        }
    }

    public class FormCalculadora : Form
    {
       
        private double numero1    = 0;
        private string operacion  = "";
        private bool nuevaEntrada = false;

        private Label   lblTitulo;
        private Label   lblHistorial;
        private TextBox txtPantalla;

        private Button btn0, btn1, btn2, btn3, btn4, btn5,
                       btn6, btn7, btn8, btn9, btnPunto,
                       btnIgual, btnC, btnDel,
                       btnSuma, btnResta, btnMulti, btnDiv, btnPorcentaje;

        public FormCalculadora()
        {
            ConfigurarVentana();
            CrearControles();
        }

        private void ConfigurarVentana()
        {
            this.Text            = "Calculadora";
            this.ClientSize      = new Size(400, 545);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.BackColor       = Color.White;
        }

        // ── Crear controles ──────────────────────────────────────────────
        private void CrearControles()
        {
            Color bgNum   = Color.FromArgb(242, 242, 242);
            Color bgOp    = Color.FromArgb(220, 220, 220);
            Color bgIgual = Color.FromArgb(50, 50, 50);
            Color fgDark  = Color.FromArgb(25, 25, 25);
            Color border  = Color.FromArgb(195, 195, 195);
            Color hover   = Color.FromArgb(200, 200, 200);

            Font fTitulo = new Font("Century Gothic", 20f, FontStyle.Bold);
            Font fDisplay = new Font("Consolas", 28f);
            Font fHist = new Font("Consolas", 10f);
            Font fNum = new Font("Century Gothic", 15f);
            Font fOp = new Font("Century Gothic", 16f, FontStyle.Bold);

            // Título
            lblTitulo = new Label();
            lblTitulo.Text      = "CALCULADORA";
            lblTitulo.Font      = fTitulo;
            lblTitulo.ForeColor = fgDark;
            lblTitulo.Bounds    = new Rectangle(0, 12, 400, 42);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

       
            lblHistorial = new Label();
            lblHistorial.Text      = "";
            lblHistorial.Font      = fHist;
            lblHistorial.ForeColor = Color.Gray;
            lblHistorial.Bounds    = new Rectangle(10, 58, 378, 20);
            lblHistorial.TextAlign = ContentAlignment.MiddleRight;

            txtPantalla = new TextBox();
            txtPantalla.Text        = "0";
            txtPantalla.Font        = fDisplay;
            txtPantalla.ForeColor   = fgDark;
            txtPantalla.BackColor   = Color.White;
            txtPantalla.ReadOnly    = true;
            txtPantalla.BorderStyle = BorderStyle.None;
            txtPantalla.TextAlign   = HorizontalAlignment.Right;
            txtPantalla.Bounds      = new Rectangle(10, 78, 378, 52);

            // Separador
            Panel sep = new Panel();
            sep.Bounds    = new Rectangle(10, 133, 378, 1);
            sep.BackColor = border;

            // Helper para crear botones
            int bw = 80, bh = 68, g = 6;

            Button Crear(string texto, int col, int fila, int colSpan,
                         Color bg, Color fg, Font fuente)
            {
                Button b = new Button();
                b.Text      = texto;
                b.Font      = fuente;
                b.BackColor = bg;
                b.ForeColor = fg;
                b.FlatStyle = FlatStyle.Flat;
                b.Cursor    = Cursors.Hand;
                b.Bounds    = new Rectangle(
                    10 + col * (bw + g),
                    140 + fila * (bh + g),
                    colSpan * bw + (colSpan - 1) * g,
                    bh);
                b.FlatAppearance.BorderColor        = border;
                b.FlatAppearance.BorderSize         = 1;
                b.FlatAppearance.MouseOverBackColor = hover;
                return b;
            }

            //         texto   col  fil  span  bg      fg      fuente
            btn1   = Crear("1",   0,  0,  1,  bgNum, fgDark, fNum);
            btn2   = Crear("2",   1,  0,  1,  bgNum, fgDark, fNum);
            btn3   = Crear("3",   2,  0,  1,  bgNum, fgDark, fNum);
            btnC   = Crear("C",   3,  0,  1,  bgOp,  fgDark, fOp);

            btn4   = Crear("4",   0,  1,  1,  bgNum, fgDark, fNum);
            btn5   = Crear("5",   1,  1,  1,  bgNum, fgDark, fNum);
            btn6   = Crear("6",   2,  1,  1,  bgNum, fgDark, fNum);
            btnDel = Crear("DEL", 3,  1,  1,  bgOp,  fgDark, fNum);

            btn7   = Crear("7",   0,  2,  1,  bgNum, fgDark, fNum);
            btn8   = Crear("8",   1,  2,  1,  bgNum, fgDark, fNum);
            btn9   = Crear("9",   2,  2,  1,  bgNum, fgDark, fNum);
            btnSuma = Crear("+",  3,  2,  1,  bgOp,  fgDark, fOp);

            btn0          = Crear("0",  0,  3,  2,  bgNum, fgDark, fNum);
            btnPunto      = Crear(".",  2,  3,  1,  bgNum, fgDark, fNum);
            btnPorcentaje = Crear("%",  3,  3,  1,  bgOp,  fgDark, fOp);

            btnIgual = Crear("=",  0,  4,  1,  bgIgual, Color.White, fOp);
            btnResta = Crear("-",  1,  4,  1,  bgOp,  fgDark, fOp);
            btnMulti = Crear("x",  2,  4,  1,  bgOp,  fgDark, fOp);
            btnDiv   = Crear("/",  3,  4,  1,  bgOp,  fgDark, fOp);

            // Eventos
            btn0.Click += NumeroClick; btn1.Click += NumeroClick;
            btn2.Click += NumeroClick; btn3.Click += NumeroClick;
            btn4.Click += NumeroClick; btn5.Click += NumeroClick;
            btn6.Click += NumeroClick; btn7.Click += NumeroClick;
            btn8.Click += NumeroClick; btn9.Click += NumeroClick;
            btnPunto.Click       += PuntoClick;
            btnSuma.Click        += OperacionClick;
            btnResta.Click       += OperacionClick;
            btnMulti.Click       += OperacionClick;
            btnDiv.Click         += OperacionClick;
            btnIgual.Click       += IgualClick;
            btnC.Click           += CClick;
            btnDel.Click         += DelClick;
            btnPorcentaje.Click  += PorcentajeClick;

            // Agregar al Form
            this.Controls.AddRange(new Control[] {
                lblTitulo, lblHistorial, txtPantalla, sep,
                btn1, btn2, btn3, btn4, btn5, btn6,
                btn7, btn8, btn9, btn0, btnPunto,
                btnIgual, btnResta, btnMulti, btnDiv,
                btnC, btnDel, btnSuma, btnPorcentaje
            });
        }

        // ── Lógica ───────────────────────────────────────────────────────

        private void NumeroClick(object sender, EventArgs e)
        {
            string d = ((Button)sender).Text;
            if (nuevaEntrada || txtPantalla.Text == "0")
            {
                txtPantalla.Text = d;
                nuevaEntrada = false;
            }
            else if (txtPantalla.Text.Length < 15)
            {
                txtPantalla.Text += d;
            }
        }

        private void PuntoClick(object sender, EventArgs e)
        {
            if (nuevaEntrada)
            {
                txtPantalla.Text = "0.";
                nuevaEntrada = false;
            }
            else if (!txtPantalla.Text.Contains("."))
            {
                txtPantalla.Text += ".";
            }
        }

        private void OperacionClick(object sender, EventArgs e)
        {
            string op = ((Button)sender).Text;
            if (!nuevaEntrada)
            {
                if (operacion != "") Calcular();
                numero1   = double.Parse(txtPantalla.Text);
                operacion = op;
                lblHistorial.Text = Fmt(numero1) + " " + operacion;
                nuevaEntrada = true;
            }
            else
            {
                operacion = op;
                lblHistorial.Text = Fmt(numero1) + " " + operacion;
            }
        }

        private void IgualClick(object sender, EventArgs e)
        {
            if (operacion == "" || nuevaEntrada) return;
            double n2 = double.Parse(txtPantalla.Text);
            lblHistorial.Text = Fmt(numero1) + " " + operacion + " " + Fmt(n2) + " =";
            Calcular();
            operacion = "";
        }

        private void Calcular()
        {
            if (operacion == "") return;
            double n2 = double.Parse(txtPantalla.Text);
            double r  = 0;
            switch (operacion)
            {
                case "+": r = numero1 + n2; break;
                case "-": r = numero1 - n2; break;
                case "x": r = numero1 * n2; break;
                case "/":
                    if (n2 == 0) { Error("Division entre 0"); return; }
                    r = numero1 / n2;
                    break;
                default: return;
            }
            txtPantalla.Text = Fmt(r);
            numero1      = r;
            nuevaEntrada = true;
        }

        private void CClick(object sender, EventArgs e)
        {
            txtPantalla.Text  = "0";
            lblHistorial.Text = "";
            numero1      = 0;
            operacion    = "";
            nuevaEntrada = false;
        }

        private void DelClick(object sender, EventArgs e)
        {
            if (nuevaEntrada || txtPantalla.Text == "Error") return;
            if (txtPantalla.Text.Length > 1)
                txtPantalla.Text = txtPantalla.Text.Substring(0, txtPantalla.Text.Length - 1);
            else
                txtPantalla.Text = "0";
        }

        private void PorcentajeClick(object sender, EventArgs e)
        {
            double v;
            if (double.TryParse(txtPantalla.Text, out v))
                txtPantalla.Text = Fmt(v / 100);
        }

        private void Error(string msg)
        {
            txtPantalla.Text  = "Error";
            lblHistorial.Text = msg;
            operacion         = "";
            nuevaEntrada      = true;
        }

        private static string Fmt(double n)
        {
            return n % 1 == 0 ? ((long)n).ToString() : Math.Round(n, 10).ToString();
        }
    }
}
