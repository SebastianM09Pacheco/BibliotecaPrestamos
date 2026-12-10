namespace BibliotecaPrestamos;

partial class frmPrestamos
{
    private System.ComponentModel.IContainer components = null;
    private GroupBox grpPrestamo;
    private Label lblEstudiante;
    private Label lblCodigo;
    private Label lblTitulo;
    private Label lblFechaPrestamo;
    private Label lblDias;
    private Label lblFechaLimite;
    private Label lblFechaDevolucion;
    private Label lblMora;
    private TextBox txtEstudiante;
    private TextBox txtCodigo;
    private TextBox txtTitulo;
    private TextBox txtDias;
    private DateTimePicker dtpPrestamo;
    private DateTimePicker dtpDevolucion;
    private Button btnPrestar;
    private Button btnDevolver;
    private Button btnSalir;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grpPrestamo = new GroupBox();
        lblEstudiante = new Label();
        txtEstudiante = new TextBox();
        lblCodigo = new Label();
        txtCodigo = new TextBox();
        lblTitulo = new Label();
        txtTitulo = new TextBox();
        lblFechaPrestamo = new Label();
        dtpPrestamo = new DateTimePicker();
        lblDias = new Label();
        txtDias = new TextBox();
        lblFechaLimite = new Label();
        lblFechaDevolucion = new Label();
        dtpDevolucion = new DateTimePicker();
        lblMora = new Label();
        btnPrestar = new Button();
        btnDevolver = new Button();
        btnSalir = new Button();
        grpPrestamo.SuspendLayout();
        SuspendLayout();
        // 
        // grpPrestamo
        // 
        grpPrestamo.Controls.Add(lblEstudiante);
        grpPrestamo.Controls.Add(txtEstudiante);
        grpPrestamo.Controls.Add(lblCodigo);
        grpPrestamo.Controls.Add(txtCodigo);
        grpPrestamo.Controls.Add(lblTitulo);
        grpPrestamo.Controls.Add(txtTitulo);
        grpPrestamo.Controls.Add(lblFechaPrestamo);
        grpPrestamo.Controls.Add(dtpPrestamo);
        grpPrestamo.Controls.Add(lblDias);
        grpPrestamo.Controls.Add(txtDias);
        grpPrestamo.Controls.Add(lblFechaLimite);
        grpPrestamo.Controls.Add(lblFechaDevolucion);
        grpPrestamo.Controls.Add(dtpDevolucion);
        grpPrestamo.Controls.Add(lblMora);
        grpPrestamo.Controls.Add(btnPrestar);
        grpPrestamo.Controls.Add(btnDevolver);
        grpPrestamo.Controls.Add(btnSalir);
        grpPrestamo.Location = new Point(21, 24);
        grpPrestamo.Margin = new Padding(3, 4, 3, 4);
        grpPrestamo.Name = "grpPrestamo";
        grpPrestamo.Padding = new Padding(3, 4, 3, 4);
        grpPrestamo.Size = new Size(743, 467);
        grpPrestamo.TabIndex = 0;
        grpPrestamo.TabStop = false;
        grpPrestamo.Text = "Biblioteca - Préstamos (frmPrestamos)";
        grpPrestamo.Enter += grpPrestamo_Enter;
        // 
        // lblEstudiante
        // 
        lblEstudiante.AutoSize = true;
        lblEstudiante.Location = new Point(25, 57);
        lblEstudiante.Name = "lblEstudiante";
        lblEstudiante.Size = new Size(81, 20);
        lblEstudiante.TabIndex = 0;
        lblEstudiante.Text = "Estudiante:";
        // 
        // txtEstudiante
        // 
        txtEstudiante.Location = new Point(120, 52);
        txtEstudiante.Margin = new Padding(3, 4, 3, 4);
        txtEstudiante.Name = "txtEstudiante";
        txtEstudiante.Size = new Size(274, 27);
        txtEstudiante.TabIndex = 1;
        // 
        // lblCodigo
        // 
        lblCodigo.AutoSize = true;
        lblCodigo.Location = new Point(423, 57);
        lblCodigo.Name = "lblCodigo";
        lblCodigo.Size = new Size(61, 20);
        lblCodigo.TabIndex = 2;
        lblCodigo.Text = "Código:";
        // 
        // txtCodigo
        // 
        txtCodigo.Location = new Point(497, 52);
        txtCodigo.Margin = new Padding(3, 4, 3, 4);
        txtCodigo.Name = "txtCodigo";
        txtCodigo.Size = new Size(148, 27);
        txtCodigo.TabIndex = 3;
        // 
        // lblTitulo
        // 
        lblTitulo.AutoSize = true;
        lblTitulo.Location = new Point(25, 111);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(50, 20);
        lblTitulo.TabIndex = 4;
        lblTitulo.Text = "Título:";
        // 
        // txtTitulo
        // 
        txtTitulo.Location = new Point(120, 105);
        txtTitulo.Margin = new Padding(3, 4, 3, 4);
        txtTitulo.Name = "txtTitulo";
        txtTitulo.Size = new Size(274, 27);
        txtTitulo.TabIndex = 5;
        // 
        // lblFechaPrestamo
        // 
        lblFechaPrestamo.AutoSize = true;
        lblFechaPrestamo.Location = new Point(423, 111);
        lblFechaPrestamo.Name = "lblFechaPrestamo";
        lblFechaPrestamo.Size = new Size(50, 20);
        lblFechaPrestamo.TabIndex = 6;
        lblFechaPrestamo.Text = "Fecha:";
        // 
        // dtpPrestamo
        // 
        dtpPrestamo.Format = DateTimePickerFormat.Short;
        dtpPrestamo.Location = new Point(497, 105);
        dtpPrestamo.Margin = new Padding(3, 4, 3, 4);
        dtpPrestamo.Name = "dtpPrestamo";
        dtpPrestamo.Size = new Size(142, 27);
        dtpPrestamo.TabIndex = 7;
        // 
        // lblDias
        // 
        lblDias.AutoSize = true;
        lblDias.Location = new Point(423, 164);
        lblDias.Name = "lblDias";
        lblDias.Size = new Size(41, 20);
        lblDias.TabIndex = 8;
        lblDias.Text = "Días:";
        // 
        // txtDias
        // 
        txtDias.Location = new Point(497, 159);
        txtDias.Margin = new Padding(3, 4, 3, 4);
        txtDias.Name = "txtDias";
        txtDias.Size = new Size(74, 27);
        txtDias.TabIndex = 9;
        // 
        // lblFechaLimite
        // 
        lblFechaLimite.AutoSize = true;
        lblFechaLimite.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFechaLimite.Location = new Point(25, 176);
        lblFechaLimite.Name = "lblFechaLimite";
        lblFechaLimite.Size = new Size(171, 20);
        lblFechaLimite.TabIndex = 10;
        lblFechaLimite.Text = "Fecha límite: pendiente";
        // 
        // lblFechaDevolucion
        // 
        lblFechaDevolucion.AutoSize = true;
        lblFechaDevolucion.Location = new Point(25, 253);
        lblFechaDevolucion.Name = "lblFechaDevolucion";
        lblFechaDevolucion.Size = new Size(88, 20);
        lblFechaDevolucion.TabIndex = 11;
        lblFechaDevolucion.Text = "Devuelto el:";
        // 
        // dtpDevolucion
        // 
        dtpDevolucion.Format = DateTimePickerFormat.Short;
        dtpDevolucion.Location = new Point(120, 248);
        dtpDevolucion.Margin = new Padding(3, 4, 3, 4);
        dtpDevolucion.Name = "dtpDevolucion";
        dtpDevolucion.Size = new Size(142, 27);
        dtpDevolucion.TabIndex = 12;
        // 
        // lblMora
        // 
        lblMora.AutoSize = true;
        lblMora.Location = new Point(291, 253);
        lblMora.Name = "lblMora";
        lblMora.Size = new Size(222, 20);
        lblMora.TabIndex = 13;
        lblMora.Text = "Retraso: 0 días    Mora: RD$ 0.00";
        // 
        // btnPrestar
        // 
        btnPrestar.Location = new Point(25, 360);
        btnPrestar.Margin = new Padding(3, 4, 3, 4);
        btnPrestar.Name = "btnPrestar";
        btnPrestar.Size = new Size(137, 51);
        btnPrestar.TabIndex = 14;
        btnPrestar.Text = "Prestar";
        btnPrestar.UseVisualStyleBackColor = true;
        btnPrestar.Click += btnPrestar_Click;
        // 
        // btnDevolver
        // 
        btnDevolver.Location = new Point(177, 360);
        btnDevolver.Margin = new Padding(3, 4, 3, 4);
        btnDevolver.Name = "btnDevolver";
        btnDevolver.Size = new Size(137, 51);
        btnDevolver.TabIndex = 15;
        btnDevolver.Text = "Devolver";
        btnDevolver.UseVisualStyleBackColor = true;
        btnDevolver.Click += btnDevolver_Click;
        // 
        // btnSalir
        // 
        btnSalir.Location = new Point(571, 360);
        btnSalir.Margin = new Padding(3, 4, 3, 4);
        btnSalir.Name = "btnSalir";
        btnSalir.Size = new Size(137, 51);
        btnSalir.TabIndex = 16;
        btnSalir.Text = "Salir";
        btnSalir.UseVisualStyleBackColor = true;
        btnSalir.Click += btnSalir_Click;
        // 
        // frmPrestamos
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 515);
        Controls.Add(grpPrestamo);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Margin = new Padding(3, 4, 3, 4);
        MaximizeBox = false;
        Name = "frmPrestamos";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Biblioteca - Préstamos";
        grpPrestamo.ResumeLayout(false);
        grpPrestamo.PerformLayout();
        ResumeLayout(false);
    }
}
