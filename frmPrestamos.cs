using System;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaPrestamos;

public partial class frmPrestamos : Form
{
    private bool prestamoRegistrado = false;
    private decimal moraAcumulada = 0;
    private DateTime fechaLimite;

    public frmPrestamos()
    {
        InitializeComponent();
        dtpPrestamo.Value = DateTime.Today;
        dtpDevolucion.Value = DateTime.Today;
        lblFechaLimite.Text = "Fecha límite: pendiente";
        lblMora.Text = "Retraso: 0 días    Mora: RD$ 0.00";
    }

    private bool ValidarCampos()
    {
        bool valido = true;
        errorProvider1.Clear();

        if (string.IsNullOrWhiteSpace(txtEstudiante.Text) ||
            txtEstudiante.Text.Any(c => !char.IsLetter(c) && !char.IsWhiteSpace(c)))
        {
            errorProvider1.SetError(txtEstudiante, "Ingrese un nombre válido.");
            valido = false;
        }

        if (txtCodigo.Text.Length != 4 || !txtCodigo.Text.All(char.IsDigit))
        {
            errorProvider1.SetError(txtCodigo, "El código debe tener 4 dígitos.");
            valido = false;
        }

        if (string.IsNullOrWhiteSpace(txtTitulo.Text))
        {
            errorProvider1.SetError(txtTitulo, "Ingrese el título del libro.");
            valido = false;
        }

        if (!int.TryParse(txtDias.Text, out int dias) || dias < 1 || dias > 15)
        {
            errorProvider1.SetError(txtDias, "Ingrese un entero entre 1 y 15.");
            valido = false;
        }

        if (dtpDevolucion.Value.Date < dtpPrestamo.Value.Date)
        {
            errorProvider1.SetError(dtpDevolucion, "La devolución no puede ser anterior al préstamo.");
            valido = false;
        }

        return valido;
    }

    private void BloquearDatos(bool bloquear)
    {
        txtEstudiante.Enabled = !bloquear;
        txtCodigo.Enabled = !bloquear;
        txtTitulo.Enabled = !bloquear;
        txtDias.Enabled = !bloquear;
        dtpPrestamo.Enabled = !bloquear;
    }

    private void btnPrestar_Click(object sender, EventArgs e)
    {
        if (prestamoRegistrado)
        {
            MessageBox.Show("Ya existe un préstamo registrado.", "Advertencia",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!ValidarCampos())
        {
            MessageBox.Show("Hay campos inválidos.", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        int dias = int.Parse(txtDias.Text);
        fechaLimite = dtpPrestamo.Value.Date.AddDays(dias);

        lblFechaLimite.Text = "Fecha límite: " + fechaLimite.ToString("dd/MM/yyyy");
        lblMora.Text = "Retraso: 0 días    Mora: RD$ 0.00";

        prestamoRegistrado = true;
        BloquearDatos(true);

        MessageBox.Show("Préstamo registrado correctamente.", "Información",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnDevolver_Click(object sender, EventArgs e)
    {
        if (!prestamoRegistrado)
        {
            MessageBox.Show("No hay un préstamo registrado.", "Advertencia",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        errorProvider1.Clear();

        if (dtpDevolucion.Value.Date < dtpPrestamo.Value.Date)
        {
            errorProvider1.SetError(dtpDevolucion,
                "La devolución no puede ser anterior a la fecha del préstamo.");
            MessageBox.Show("Hay campos inválidos.", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        DialogResult respuesta = MessageBox.Show(
            "¿Desea confirmar la devolución del libro?",
            "Confirmar devolución",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (respuesta != DialogResult.Yes)
            return;

        int diasRetraso = Math.Max(0, (dtpDevolucion.Value.Date - fechaLimite.Date).Days);
        decimal mora = diasRetraso * 25m;
        moraAcumulada += mora;

        lblMora.Text = "Retraso: " + diasRetraso +
                       " días    Mora: RD$ " + mora.ToString("N2");

        if (diasRetraso > 0)
        {
            MessageBox.Show("El libro fue entregado con retraso.", "Advertencia",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        MessageBox.Show(
            "Días de retraso: " + diasRetraso +
            "\nMora a pagar: RD$ " + mora.ToString("N2") +
            "\nMora acumulada: RD$ " + moraAcumulada.ToString("N2"),
            "Resultado de devolución",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        BloquearDatos(false);
        prestamoRegistrado = false;
        errorProvider1.Clear();
    }

    private void btnSalir_Click(object sender, EventArgs e)
    {
        DialogResult respuesta = MessageBox.Show(
            "¿Está seguro de que desea salir?",
            "Confirmar salida",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (respuesta == DialogResult.Yes)
            Application.Exit();
    }

    private void grpPrestamo_Enter(object sender, EventArgs e)
    {

    }
}
