using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

class OtobakoLauncher : Form {
    // Paleta Tema Oscuro
    private readonly Color ColBgMain = Color.FromArgb(24, 26, 31);
    private readonly Color ColBgCard = Color.FromArgb(33, 36, 43);
    private readonly Color ColBgInput = Color.FromArgb(45, 49, 58);
    private readonly Color ColBorder = Color.FromArgb(62, 67, 79);
    private readonly Color ColTextMain = Color.FromArgb(240, 242, 246);
    private readonly Color ColTextMuted = Color.FromArgb(165, 172, 184);
    private readonly Color ColAccentGold = Color.FromArgb(235, 188, 102);
    private readonly Color ColAccentBlue = Color.FromArgb(0, 122, 217);
    private readonly Color ColAccentGreen = Color.FromArgb(46, 139, 71);
    private readonly Color ColAccentRed = Color.FromArgb(185, 58, 58);

    // Navegacion por pestanas
    private Button btnTab1;
    private Button btnTab2;
    private Button btnTab3;
    private Panel pnlTab1;
    private Panel pnlTab2;
    private Panel pnlTab3;

    // Controles Tab 1 (Jugar y Ajustes)
    private RadioButton rbCalidad;
    private RadioButton rbCompatibilidad;
    private RadioButton rbAvanzado;

    private ComboBox cbBackend;
    private ComboBox cbResolucion;
    private ComboBox cbShaders;
    private ComboBox cbOverclock;
    private CheckBox chkVsync;
    private CheckBox chkHiresTextures;

    private CheckBox chkFullscreen;
    private ComboBox cbAspect;
    private ComboBox cbAudio;
    private ComboBox comboMandos;

    // Controles Tab 2 (Partidas y Diagnostico)
    private Label lblEstadoPartidas;
    private TextBox txtDiagnostico;

    private bool cargandoUI = false;

    // Rutas relativas al ejecutable
    private string baseDir;
    private string dolphinDir;
    private string userDir;
    private string configDir;
    private string profilesDir;
    private string backupIconsDir;
    private string dolphinIniPath;
    private string gfxIniPath;
    private string wiimoteIniPath;
    private string firstRunFlagPath;
    private string saveRB3Dir;
    private string saveRB2Dir;
    private string backupsRootDir;

    private class OpcionItem {
        public string Texto;
        public string Valor;
        public OpcionItem(string texto, string valor) {
            Texto = texto;
            Valor = valor;
        }
        public override string ToString() {
            return Texto;
        }
    }

    public OtobakoLauncher() {
        baseDir = AppDomain.CurrentDomain.BaseDirectory;
        dolphinDir = Path.Combine(baseDir, "Dolphin-x64");
        userDir = Path.Combine(dolphinDir, "User");
        configDir = Path.Combine(userDir, "Config");
        profilesDir = Path.Combine(configDir, "Profiles", "Wiimote");
        backupIconsDir = Path.Combine(userDir, "Backup");
        dolphinIniPath = Path.Combine(configDir, "Dolphin.ini");
        gfxIniPath = Path.Combine(configDir, "GFX.ini");
        wiimoteIniPath = Path.Combine(configDir, "WiimoteNew.ini");
        firstRunFlagPath = Path.Combine(configDir, "otobako_welcome.done");

        string wiiTitleDir = Path.Combine(userDir, "Wii", "title", "00010000");
        saveRB3Dir = Path.Combine(wiiTitleDir, "535a4245", "data");
        saveRB2Dir = Path.Combine(wiiTitleDir, "535a4145", "data");
        backupsRootDir = Path.Combine(userDir, "Backups_Partidas");

        this.Text = "Otobako Launcher By Asuran";
        this.ClientSize = new Size(540, 616);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.AutoScaleMode = AutoScaleMode.Font;
        this.Font = new Font("Segoe UI", 9.5f);
        this.BackColor = ColBgMain;
        this.ForeColor = ColTextMain;

        // Auto-blindaje al abrir: limpia cualquier ruta fija con letra de unidad en Dolphin.ini
        LimpiarRutasAbsolutasDolphinIni(false);

        ConstruirHeader();
        ConstruirTabs();
        ConstruirTab1();
        ConstruirTab2();
        ConstruirTab3();

        DetectarEstadoActual();
        ActualizarEstadoPartidas();
        EjecutarDiagnostico();
        CambiarTab(1);

        this.Shown += (s, e) => VerificarPrimerInicio();
    }

    public void EjecutarModoDirecto(string arg) {
        if (DolphinEstaAbierto()) {
            MessageBox.Show(
                "Dolphin est\u00e1 abierto en este momento.\nCi\u00e9rralo primero antes de iniciar el juego.",
                "Emulador en ejecuci\u00f3n",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return;
        }

        LimpiarRutasAbsolutasDolphinIni(true);

        if (arg.Equals("--rb3", StringComparison.OrdinalIgnoreCase)) {
            LanzarRB3();
        } else if (arg.Equals("--rb2", StringComparison.OrdinalIgnoreCase)) {
            LanzarRB2();
        }
    }

    private void VerificarPrimerInicio() {
        if (!File.Exists(firstRunFlagPath)) {
            try {
                Directory.CreateDirectory(configDir);
                File.WriteAllText(firstRunFlagPath, "1");
            } catch {
            }
            MessageBox.Show(
                "Muchas Gracias por usar Otobako Launcher! Asuran lo aprecia mucho!",
                "Otobako Launcher By Asuran",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }

    private void ConstruirHeader() {
        Panel header = new Panel();
        header.Location = new Point(0, 0);
        header.Size = new Size(540, 62);
        header.Paint += (s, e) => {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, header.Width, header.Height);
            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect, Color.FromArgb(20, 22, 27), Color.FromArgb(42, 36, 33), LinearGradientMode.Horizontal)) {
                g.FillRectangle(brush, rect);
            }
            using (Pen goldPen = new Pen(ColAccentGold, 2)) {
                g.DrawLine(goldPen, 0, header.Height - 1, header.Width, header.Height - 1);
            }
            // Barras decorativas con colores de trastes Rock Band
            Color[] fretCols = new Color[] {
                Color.FromArgb(46, 204, 113),
                Color.FromArgb(231, 76, 60),
                Color.FromArgb(241, 196, 15),
                Color.FromArgb(52, 152, 219),
                Color.FromArgb(230, 126, 34)
            };
            int[] heights = new int[] { 20, 32, 26, 36, 22 };
            for (int i = 0; i < 5; i++) {
                using (SolidBrush b = new SolidBrush(fretCols[i])) {
                    int bx = 445 + (i * 15);
                    int bh = heights[i];
                    int by = (56 - bh) / 2;
                    g.FillRectangle(b, bx, by, 9, bh);
                }
            }
        };
        this.Controls.Add(header);

        Label lblTitle = new Label();
        lblTitle.Text = "Otobako Launcher By Asuran";
        lblTitle.BackColor = Color.Transparent;
        lblTitle.ForeColor = ColTextMain;
        lblTitle.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
        lblTitle.Location = new Point(16, 9);
        lblTitle.AutoSize = true;
        header.Controls.Add(lblTitle);

        Label lblSub = new Label();
        lblSub.Text = "Rock Band 3 Enhanced & Rock Band 2  \u2022  Edici\u00f3n Port\u00e1til";
        lblSub.BackColor = Color.Transparent;
        lblSub.ForeColor = ColAccentGold;
        lblSub.Font = new Font("Segoe UI", 8.5f);
        lblSub.Location = new Point(18, 35);
        lblSub.AutoSize = true;
        header.Controls.Add(lblSub);
    }

    private void ConstruirTabs() {
        Panel navBar = new Panel();
        navBar.Location = new Point(0, 62);
        navBar.Size = new Size(540, 36);
        navBar.BackColor = Color.FromArgb(28, 30, 36);
        this.Controls.Add(navBar);

        btnTab1 = CrearBotonTab("Jugar y Ajustes", 0, 180);
        btnTab1.Click += (s, e) => CambiarTab(1);
        navBar.Controls.Add(btnTab1);

        btnTab2 = CrearBotonTab("Partidas y Diagn\u00f3stico", 180, 180);
        btnTab2.Click += (s, e) => {
            ActualizarEstadoPartidas();
            EjecutarDiagnostico();
            CambiarTab(2);
        };
        navBar.Controls.Add(btnTab2);

        btnTab3 = CrearBotonTab("Controles y About", 360, 180);
        btnTab3.Click += (s, e) => CambiarTab(3);
        navBar.Controls.Add(btnTab3);
    }

    private Button CrearBotonTab(string texto, int x, int ancho) {
        Button btn = new Button();
        btn.Text = texto;
        btn.Location = new Point(x, 0);
        btn.Size = new Size(ancho, 36);
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font = new Font("Segoe UI", 9.2f, FontStyle.Bold);
        btn.Cursor = Cursors.Hand;
        return btn;
    }

    private void CambiarTab(int num) {
        pnlTab1.Visible = (num == 1);
        pnlTab2.Visible = (num == 2);
        pnlTab3.Visible = (num == 3);

        EstilizarTabActivo(btnTab1, num == 1);
        EstilizarTabActivo(btnTab2, num == 2);
        EstilizarTabActivo(btnTab3, num == 3);
    }

    private void EstilizarTabActivo(Button btn, bool activo) {
        btn.BackColor = activo ? ColBgCard : Color.FromArgb(26, 28, 34);
        btn.ForeColor = activo ? ColAccentGold : ColTextMuted;
    }

    private Panel CrearTarjeta(Panel parent, string titulo, int x, int y, int w, int h) {
        Panel card = new Panel();
        card.Location = new Point(x, y);
        card.Size = new Size(w, h);
        card.BackColor = ColBgCard;
        card.Paint += (s, e) => {
            using (Pen p = new Pen(ColBorder, 1)) {
                e.Graphics.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
            }
        };
        parent.Controls.Add(card);

        Label lbl = new Label();
        lbl.Text = titulo;
        lbl.ForeColor = ColAccentGold;
        lbl.Font = new Font("Segoe UI", 9.2f, FontStyle.Bold);
        lbl.Location = new Point(12, 7);
        lbl.AutoSize = true;
        card.Controls.Add(lbl);

        return card;
    }

    private ComboBox CrearComboOscuro(Panel parent, int x, int y, int w) {
        ComboBox cb = new ComboBox();
        cb.Location = new Point(x, y);
        cb.Width = w;
        cb.DropDownStyle = ComboBoxStyle.DropDownList;
        cb.FlatStyle = FlatStyle.Flat;
        cb.BackColor = ColBgInput;
        cb.ForeColor = ColTextMain;
        parent.Controls.Add(cb);
        return cb;
    }

    private void ConstruirTab1() {
        pnlTab1 = new Panel();
        pnlTab1.Location = new Point(0, 98);
        pnlTab1.Size = new Size(540, 518);
        pnlTab1.BackColor = ColBgMain;
        this.Controls.Add(pnlTab1);

        // Tarjeta 1: Modo Grafico y Rendimiento (incluye Texturas HD)
        Panel cardGfx = CrearTarjeta(pnlTab1, "1. Modo Gr\u00e1fico y Rendimiento", 16, 10, 508, 262);

        rbCalidad = new RadioButton();
        rbCalidad.Text = "Modo Calidad (Vulkan, Auto Res, V-Sync, Texturas HD, Overclock 0.85)";
        rbCalidad.Location = new Point(14, 28);
        rbCalidad.AutoSize = true;
        rbCalidad.CheckedChanged += (s, e) => {
            if (!cargandoUI && rbCalidad.Checked) {
                AplicarBaseCalidadEnControles();
                AlternarControlesAvanzados(false);
            }
        };
        cardGfx.Controls.Add(rbCalidad);

        rbCompatibilidad = new RadioButton();
        rbCompatibilidad.Text = "Modo Compatibilidad (Direct3D 11, 1x Nativa, Sin HD, Overclock 0.50)";
        rbCompatibilidad.Location = new Point(14, 51);
        rbCompatibilidad.AutoSize = true;
        rbCompatibilidad.CheckedChanged += (s, e) => {
            if (!cargandoUI && rbCompatibilidad.Checked) {
                AplicarBaseCompatibilidadEnControles();
                AlternarControlesAvanzados(false);
            }
        };
        cardGfx.Controls.Add(rbCompatibilidad);

        rbAvanzado = new RadioButton();
        rbAvanzado.Text = "Modo Avanzado (Personalizar ajustes manualmente)";
        rbAvanzado.Location = new Point(14, 74);
        rbAvanzado.AutoSize = true;
        rbAvanzado.CheckedChanged += (s, e) => {
            if (!cargandoUI && rbAvanzado.Checked) {
                AlternarControlesAvanzados(true);
            }
        };
        cardGfx.Controls.Add(rbAvanzado);

        Label lblBackend = new Label();
        lblBackend.Text = "Backend gr\u00e1fico:";
        lblBackend.Location = new Point(18, 104);
        lblBackend.AutoSize = true;
        cardGfx.Controls.Add(lblBackend);

        cbBackend = CrearComboOscuro(cardGfx, 200, 101, 290);
        cbBackend.Items.Add(new OpcionItem("Vulkan (Recomendado Calidad)", "Vulkan"));
        cbBackend.Items.Add(new OpcionItem("Direct3D 11 (Compatibilidad)", "D3D"));
        cbBackend.Items.Add(new OpcionItem("Direct3D 12", "D3D12"));
        cbBackend.Items.Add(new OpcionItem("OpenGL", "OGL"));

        Label lblRes = new Label();
        lblRes.Text = "Resoluci\u00f3n interna:";
        lblRes.Location = new Point(18, 132);
        lblRes.AutoSize = true;
        cardGfx.Controls.Add(lblRes);

        cbResolucion = CrearComboOscuro(cardGfx, 200, 129, 290);
        cbResolucion.Items.Add(new OpcionItem("Auto (M\u00faltiple de 640x528)", "0"));
        cbResolucion.Items.Add(new OpcionItem("1x Nativa (640x528)", "1"));
        cbResolucion.Items.Add(new OpcionItem("2x (720p - 1280x1056)", "2"));
        cbResolucion.Items.Add(new OpcionItem("3x (1080p - 1920x1584)", "3"));
        cbResolucion.Items.Add(new OpcionItem("4x (1440p - 2560x2112)", "4"));
        cbResolucion.Items.Add(new OpcionItem("6x (4K - 3840x3168)", "6"));

        Label lblShaders = new Label();
        lblShaders.Text = "Compilaci\u00f3n sombreadores:";
        lblShaders.Location = new Point(18, 160);
        lblShaders.AutoSize = true;
        cardGfx.Controls.Add(lblShaders);

        cbShaders = CrearComboOscuro(cardGfx, 200, 157, 290);
        cbShaders.Items.Add(new OpcionItem("Especializada (S\u00edncrona / Ligera)", "0"));
        cbShaders.Items.Add(new OpcionItem("Ubershaders Exclusivos", "1"));
        cbShaders.Items.Add(new OpcionItem("Ubershaders H\u00edbridos (Calidad)", "2"));
        cbShaders.Items.Add(new OpcionItem("Omitir dibujo (Skip Drawing)", "3"));

        Label lblOc = new Label();
        lblOc.Text = "Overclock CPU Wii:";
        lblOc.Location = new Point(18, 188);
        lblOc.AutoSize = true;
        cardGfx.Controls.Add(lblOc);

        cbOverclock = CrearComboOscuro(cardGfx, 200, 185, 290);
        cbOverclock.Items.Add(new OpcionItem("0.50 (50% - Compatibilidad)", "0.50"));
        cbOverclock.Items.Add(new OpcionItem("0.60 (60% - Underclock medio)", "0.60"));
        cbOverclock.Items.Add(new OpcionItem("0.75 (75% - Underclock suave)", "0.75"));
        cbOverclock.Items.Add(new OpcionItem("0.85 (85% - Calidad)", "0.85"));
        cbOverclock.Items.Add(new OpcionItem("Desactivado (100% Nativo)", "OFF"));
        cbOverclock.Items.Add(new OpcionItem("1.25 (125% - Overclock)", "1.25"));

        chkVsync = new CheckBox();
        chkVsync.Text = "Activar sincronizaci\u00f3n vertical (V-Sync)";
        chkVsync.Location = new Point(18, 214);
        chkVsync.AutoSize = true;
        cardGfx.Controls.Add(chkVsync);

        chkHiresTextures = new CheckBox();
        chkHiresTextures.Text = "Activar texturas de alta resoluci\u00f3n (HD)";
        chkHiresTextures.Location = new Point(18, 237);
        chkHiresTextures.AutoSize = true;
        cardGfx.Controls.Add(chkHiresTextures);

        // Tarjeta 2: Pantalla y Audio
        Panel cardExtra = CrearTarjeta(pnlTab1, "2. Pantalla y Audio", 16, 280, 508, 84);

        chkFullscreen = new CheckBox();
        chkFullscreen.Text = "Iniciar en pantalla completa";
        chkFullscreen.Location = new Point(14, 28);
        chkFullscreen.AutoSize = true;
        cardExtra.Controls.Add(chkFullscreen);

        Label lblAspect = new Label();
        lblAspect.Text = "Relaci\u00f3n aspecto:";
        lblAspect.Location = new Point(14, 56);
        lblAspect.AutoSize = true;
        cardExtra.Controls.Add(lblAspect);

        cbAspect = CrearComboOscuro(cardExtra, 126, 53, 148);
        cbAspect.Items.Add(new OpcionItem("Auto", "0"));
        cbAspect.Items.Add(new OpcionItem("16:9 Panor\u00e1mico", "1"));
        cbAspect.Items.Add(new OpcionItem("4:3 Cl\u00e1sico", "2"));
        cbAspect.Items.Add(new OpcionItem("Estirar pantalla", "3"));

        Label lblAudio = new Label();
        lblAudio.Text = "Motor de audio (Latencia):";
        lblAudio.Location = new Point(292, 28);
        lblAudio.AutoSize = true;
        cardExtra.Controls.Add(lblAudio);

        cbAudio = CrearComboOscuro(cardExtra, 292, 50, 198);
        cbAudio.Items.Add(new OpcionItem("Cubeb (Est\u00e1ndar)", "Cubeb"));
        cbAudio.Items.Add(new OpcionItem("WASAPI (Baja latencia)", "WASAPI"));

        // Tarjeta 3: Perfil de Mando
        Panel cardPad = CrearTarjeta(pnlTab1, "3. Perfil de Mando (Jugador 1)", 16, 372, 508, 60);
        comboMandos = CrearComboOscuro(cardPad, 14, 28, 476);

        // Botones de Ejecucion
        Button btnJugarRB3 = new Button();
        btnJugarRB3.Text = "\u25b6  Jugar RB3 Enhanced";
        btnJugarRB3.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnJugarRB3.BackColor = ColAccentBlue;
        btnJugarRB3.ForeColor = Color.White;
        btnJugarRB3.FlatStyle = FlatStyle.Flat;
        btnJugarRB3.FlatAppearance.BorderSize = 0;
        btnJugarRB3.Location = new Point(16, 440);
        btnJugarRB3.Size = new Size(248, 36);
        btnJugarRB3.Cursor = Cursors.Hand;
        btnJugarRB3.Click += (s, e) => {
            if (AplicarConfiguracion(true)) {
                LanzarRB3();
            }
        };
        pnlTab1.Controls.Add(btnJugarRB3);

        Button btnJugarRB2 = new Button();
        btnJugarRB2.Text = "\u25b6  Jugar Rock Band 2";
        btnJugarRB2.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnJugarRB2.BackColor = ColAccentGreen;
        btnJugarRB2.ForeColor = Color.White;
        btnJugarRB2.FlatStyle = FlatStyle.Flat;
        btnJugarRB2.FlatAppearance.BorderSize = 0;
        btnJugarRB2.Location = new Point(276, 440);
        btnJugarRB2.Size = new Size(248, 36);
        btnJugarRB2.Cursor = Cursors.Hand;
        btnJugarRB2.Click += (s, e) => {
            if (AplicarConfiguracion(true)) {
                LanzarRB2();
            }
        };
        pnlTab1.Controls.Add(btnJugarRB2);

        Button btnGuardar = new Button();
        btnGuardar.Text = "Guardar ajustes";
        btnGuardar.BackColor = ColBgInput;
        btnGuardar.ForeColor = ColTextMain;
        btnGuardar.FlatStyle = FlatStyle.Flat;
        btnGuardar.FlatAppearance.BorderColor = ColBorder;
        btnGuardar.Location = new Point(16, 482);
        btnGuardar.Size = new Size(248, 30);
        btnGuardar.Cursor = Cursors.Hand;
        btnGuardar.Click += (s, e) => {
            if (AplicarConfiguracion(true)) {
                MessageBox.Show(
                    "Todos los ajustes se guardaron correctamente.",
                    "Ajustes guardados",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        };
        pnlTab1.Controls.Add(btnGuardar);

        Button btnDolphin = new Button();
        btnDolphin.Text = "Abrir Dolphin";
        btnDolphin.BackColor = ColBgInput;
        btnDolphin.ForeColor = ColTextMain;
        btnDolphin.FlatStyle = FlatStyle.Flat;
        btnDolphin.FlatAppearance.BorderColor = ColBorder;
        btnDolphin.Location = new Point(276, 482);
        btnDolphin.Size = new Size(248, 30);
        btnDolphin.Cursor = Cursors.Hand;
        btnDolphin.Click += (s, e) => AbrirDolphin();
        pnlTab1.Controls.Add(btnDolphin);
    }

    private void ConstruirTab2() {
        pnlTab2 = new Panel();
        pnlTab2.Location = new Point(0, 98);
        pnlTab2.Size = new Size(540, 518);
        pnlTab2.BackColor = ColBgMain;
        pnlTab2.Visible = false;
        this.Controls.Add(pnlTab2);

        // Tarjeta 1: Gestion de Partidas Guardadas
        Panel cardSaves = CrearTarjeta(pnlTab2, "Respaldo y Reinicio de Partidas (Sin borrar DLCs)", 16, 10, 508, 204);

        lblEstadoPartidas = new Label();
        lblEstadoPartidas.Location = new Point(14, 28);
        lblEstadoPartidas.Size = new Size(480, 40);
        lblEstadoPartidas.ForeColor = ColTextMain;
        cardSaves.Controls.Add(lblEstadoPartidas);

        Button btnBackup = new Button();
        btnBackup.Text = "Crear respaldo de partidas ahora (Backup)";
        btnBackup.BackColor = ColAccentBlue;
        btnBackup.ForeColor = Color.White;
        btnBackup.FlatStyle = FlatStyle.Flat;
        btnBackup.FlatAppearance.BorderSize = 0;
        btnBackup.Location = new Point(14, 74);
        btnBackup.Size = new Size(480, 34);
        btnBackup.Cursor = Cursors.Hand;
        btnBackup.Click += (s, e) => CrearRespaldoPartidas();
        cardSaves.Controls.Add(btnBackup);

        Button btnRestaurar = new Button();
        btnRestaurar.Text = "Restaurar \u00faltimo respaldo guardado";
        btnRestaurar.BackColor = ColBgInput;
        btnRestaurar.ForeColor = ColTextMain;
        btnRestaurar.FlatStyle = FlatStyle.Flat;
        btnRestaurar.FlatAppearance.BorderColor = ColBorder;
        btnRestaurar.Location = new Point(14, 115);
        btnRestaurar.Size = new Size(480, 34);
        btnRestaurar.Cursor = Cursors.Hand;
        btnRestaurar.Click += (s, e) => RestaurarUltimoRespaldo();
        cardSaves.Controls.Add(btnRestaurar);

        Button btnReset = new Button();
        btnReset.Text = "Reiniciar partidas (Dejar juegos limpios desde cero)";
        btnReset.BackColor = ColAccentRed;
        btnReset.ForeColor = Color.White;
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.FlatAppearance.BorderSize = 0;
        btnReset.Location = new Point(14, 156);
        btnReset.Size = new Size(480, 34);
        btnReset.Cursor = Cursors.Hand;
        btnReset.Click += (s, e) => ReiniciarPartidas();
        cardSaves.Controls.Add(btnReset);

        // Tarjeta 2: Diagnostico, Blindaje Portatil y Accesos Directos
        Panel cardDiag = CrearTarjeta(pnlTab2, "Diagn\u00f3stico, Blindaje Port\u00e1til y Accesos Directos", 16, 222, 508, 290);

        txtDiagnostico = new TextBox();
        txtDiagnostico.Multiline = true;
        txtDiagnostico.ReadOnly = true;
        txtDiagnostico.ScrollBars = ScrollBars.Vertical;
        txtDiagnostico.BackColor = Color.FromArgb(20, 22, 26);
        txtDiagnostico.ForeColor = Color.FromArgb(215, 225, 235);
        txtDiagnostico.BorderStyle = BorderStyle.FixedSingle;
        txtDiagnostico.Font = new Font("Consolas", 9f);
        txtDiagnostico.Location = new Point(14, 28);
        txtDiagnostico.Size = new Size(480, 166);
        cardDiag.Controls.Add(txtDiagnostico);

        Button btnVerificar = new Button();
        btnVerificar.Text = "Verificar archivos ahora";
        btnVerificar.BackColor = ColBgInput;
        btnVerificar.ForeColor = ColTextMain;
        btnVerificar.FlatStyle = FlatStyle.Flat;
        btnVerificar.FlatAppearance.BorderColor = ColBorder;
        btnVerificar.Location = new Point(14, 202);
        btnVerificar.Size = new Size(234, 32);
        btnVerificar.Cursor = Cursors.Hand;
        btnVerificar.Click += (s, e) => EjecutarDiagnostico();
        cardDiag.Controls.Add(btnVerificar);

        Button btnLimpiar = new Button();
        btnLimpiar.Text = "Limpiar rutas fijas en INI";
        btnLimpiar.BackColor = ColBgInput;
        btnLimpiar.ForeColor = ColTextMain;
        btnLimpiar.FlatStyle = FlatStyle.Flat;
        btnLimpiar.FlatAppearance.BorderColor = ColBorder;
        btnLimpiar.Location = new Point(260, 202);
        btnLimpiar.Size = new Size(234, 32);
        btnLimpiar.Cursor = Cursors.Hand;
        btnLimpiar.Click += (s, e) => {
            if (DolphinEstaAbierto()) {
                MessageBox.Show("Cierra Dolphin primero para limpiar las rutas.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LimpiarRutasAbsolutasDolphinIni(true);
            EjecutarDiagnostico();
            MessageBox.Show("Rutas relativas verificadas y limpiadas.", "Blindaje aplicado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
        cardDiag.Controls.Add(btnLimpiar);

        Button btnAccesos = new Button();
        btnAccesos.Text = "Crear accesos directos (Escritorio y Men\u00fa Inicio)";
        btnAccesos.BackColor = ColAccentBlue;
        btnAccesos.ForeColor = Color.White;
        btnAccesos.FlatStyle = FlatStyle.Flat;
        btnAccesos.FlatAppearance.BorderSize = 0;
        btnAccesos.Location = new Point(14, 242);
        btnAccesos.Size = new Size(480, 34);
        btnAccesos.Cursor = Cursors.Hand;
        btnAccesos.Click += (s, e) => CrearAccesosDirectos();
        cardDiag.Controls.Add(btnAccesos);
    }

    private void ConstruirTab3() {
        pnlTab3 = new Panel();
        pnlTab3.Location = new Point(0, 98);
        pnlTab3.Size = new Size(540, 518);
        pnlTab3.BackColor = ColBgMain;
        pnlTab3.Visible = false;
        this.Controls.Add(pnlTab3);

        // Tarjeta 1: Diagrama Visual con colores reales
        Panel cardDiagrama = CrearTarjeta(pnlTab3, "Mapa Visual de Controles (Teclado - Jugador 1)", 16, 10, 508, 162);

        Panel pnlCanvas = new Panel();
        pnlCanvas.Location = new Point(10, 26);
        pnlCanvas.Size = new Size(488, 128);
        pnlCanvas.BackColor = Color.FromArgb(22, 24, 29);
        pnlCanvas.Paint += (s, e) => DibujarDiagramaControles(e.Graphics);
        cardDiagrama.Controls.Add(pnlCanvas);

        // Tarjeta 2: About y Guia completa
        Panel cardAbout = CrearTarjeta(pnlTab3, "About / Gu\u00eda Completa", 16, 180, 508, 332);

        TextBox txtAbout = new TextBox();
        txtAbout.Multiline = true;
        txtAbout.ReadOnly = true;
        txtAbout.ScrollBars = ScrollBars.Vertical;
        txtAbout.BackColor = Color.FromArgb(24, 26, 32);
        txtAbout.ForeColor = ColTextMain;
        txtAbout.BorderStyle = BorderStyle.FixedSingle;
        txtAbout.Font = new Font("Segoe UI", 9.2f);
        txtAbout.Location = new Point(14, 28);
        txtAbout.Size = new Size(480, 290);
        txtAbout.Text =
            "Hola! Soy Asuran. Cree estos .exe para hacerte la vida m\u00e1s facil con el emulador. Espero disfrutes mucho de Rock Band 3 y 2!. A continuaci\u00f3n la explicaci\u00f3n de cada cosa:\r\n\r\n" +
            "1. JUGAR ROCK BAND 3 ENHANCED / ROCK BAND 2\r\n" +
            "Aplica tu configuraci\u00f3n actual y el instrumento seleccionado y lanza el juego elegido directamente sin tener que configurar rutas ni buscar archivos.\r\n\r\n" +
            "2. MODOS DE RENDIMIENTO Y MODO AVANZADO\r\n" +
            "- Modo Calidad: Usa Vulkan, resoluci\u00f3n autom\u00e1tica, V-Sync, texturas HD activadas, Ubershaders H\u00edbridos y Overclock CPU en 0.85 (85%). Ideal si tienes buena gr\u00e1fica.\r\n" +
            "- Modo Compatibilidad: Usa Direct3D 11, resoluci\u00f3n 1x Nativa, shaders ligeros, sin V-Sync ni texturas HD y Overclock en 0.50 (50%) para evitar cortes de audio en PCs de gama baja.\r\n" +
            "- Modo Avanzado: Toma de base el Modo Calidad y desbloquea cada opci\u00f3n por separado (incluidas las texturas de alta resoluci\u00f3n). Si cambias entre Guitarra y Bater\u00eda, tus ajustes avanzados se conservan sin reiniciarse.\r\n\r\n" +
            "3. PANTALLA Y AUDIO\r\n" +
            "- Pantalla completa y relaci\u00f3n de aspecto: Configura c\u00f3mo se ajusta el juego a tu monitor (16:9, 4:3 o Auto).\r\n" +
            "- Motor de Audio: WASAPI reduce el retraso de sonido en Windows (ideal para juegos de ritmo); usa Cubeb si tu tarjeta de sonido da problemas con WASAPI.\r\n\r\n" +
            "4. PARTIDAS, DIAGN\u00d3STICO Y ACCESOS DIRECTOS\r\n" +
            "Permite respaldar tus avances de RB3 y RB2, restaurarlos o reiniciar las partidas desde cero sin tocar las canciones DLC instaladas. Tambi\u00e9n crea accesos directos en el Escritorio y Men\u00fa Inicio (para lanzarlos directo o agregarlos f\u00e1cilmente a Steam).\r\n\r\n" +
            "5. ABRIR DOLPHIN\r\n" +
            "Abre el emulador normal por si deseas mapear un mando f\u00edsico (Guitarra, Bater\u00eda o control de Xbox) o calibrar el audio/video dentro del juego. Cierra Dolphin antes de aplicar cambios desde este launcher.";
        txtAbout.SelectionStart = 0;
        txtAbout.SelectionLength = 0;
        cardAbout.Controls.Add(txtAbout);
    }

    private void DibujarDiagramaControles(Graphics g) {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Font fTitulo = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        Font fTecla = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        Font fSub = new Font("Segoe UI", 7.8f);

        // Fila 1: Guitarra
        using (SolidBrush bTxt = new SolidBrush(ColTextMain)) {
            g.DrawString("GUITARRA:", fTitulo, bTxt, 8, 18);
        }

        Color[] gCols = new Color[] {
            Color.FromArgb(39, 174, 96),
            Color.FromArgb(192, 57, 43),
            Color.FromArgb(212, 172, 13),
            Color.FromArgb(41, 128, 185),
            Color.FromArgb(211, 84, 0)
        };
        string[] gKeys = new string[] { "1", "2", "3", "4", "5" };

        for (int i = 0; i < 5; i++) {
            int x = 84 + (i * 34);
            using (SolidBrush b = new SolidBrush(gCols[i])) {
                g.FillRectangle(b, x, 10, 28, 30);
            }
            using (Pen p = new Pen(Color.White, 1)) {
                g.DrawRectangle(p, x, 10, 28, 30);
            }
            TextRenderer.DrawText(g, gKeys[i], fTecla, new Rectangle(x, 10, 28, 30), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        using (SolidBrush bSub = new SolidBrush(ColTextMuted)) {
            g.DrawString("Rasgueo: \u2191 / \u2193   |   Overdrive: \u2190 / Shift", fSub, bSub, 260, 11);
            g.DrawString("Whammy: Espacio   |   Pausa: Enter", fSub, bSub, 260, 26);
        }

        // Linea divisoria
        using (Pen pDiv = new Pen(ColBorder, 1)) {
            g.DrawLine(pDiv, 8, 52, 480, 52);
        }

        // Fila 2: Bateria
        using (SolidBrush bTxt = new SolidBrush(ColTextMain)) {
            g.DrawString("BATER\u00cdA:", fTitulo, bTxt, 8, 68);
        }

        Color[] dCols = new Color[] {
            Color.FromArgb(192, 57, 43),
            Color.FromArgb(212, 172, 13),
            Color.FromArgb(41, 128, 185),
            Color.FromArgb(211, 84, 0)
        };
        string[] dKeys = new string[] { "D", "F", "J", "K" };

        for (int i = 0; i < 4; i++) {
            int x = 84 + (i * 42);
            using (SolidBrush b = new SolidBrush(dCols[i])) {
                g.FillEllipse(b, x, 59, 32, 32);
            }
            using (Pen p = new Pen(Color.White, 1)) {
                g.DrawEllipse(p, x, 59, 32, 32);
            }
            TextRenderer.DrawText(g, dKeys[i], fTecla, new Rectangle(x, 59, 32, 32), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        using (SolidBrush bSub = new SolidBrush(ColTextMuted)) {
            g.DrawString("Pausa: Enter   |   Select (-): Shift", fSub, bSub, 260, 62);
            g.DrawString("Men\u00fas: Flechas de direcci\u00f3n", fSub, bSub, 260, 77);
        }

        // Pedal de Bombo (Espacio)
        using (SolidBrush bPedal = new SolidBrush(Color.FromArgb(125, 60, 152))) {
            g.FillRectangle(bPedal, 84, 98, 158, 22);
        }
        using (Pen pPedal = new Pen(Color.White, 1)) {
            g.DrawRectangle(pPedal, 84, 98, 158, 22);
        }
        TextRenderer.DrawText(g, "BOMBO: ESPACIO", fSub, new Rectangle(84, 98, 158, 22), Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private void AlternarControlesAvanzados(bool habilitar) {
        cbBackend.Enabled = habilitar;
        cbResolucion.Enabled = habilitar;
        cbShaders.Enabled = habilitar;
        cbOverclock.Enabled = habilitar;
        chkVsync.Enabled = habilitar;
        chkHiresTextures.Enabled = habilitar;
    }

    private void SeleccionarComboPorValor(ComboBox cb, string valor, int fallbackIndex) {
        for (int i = 0; i < cb.Items.Count; i++) {
            OpcionItem item = cb.Items[i] as OpcionItem;
            if (item != null && item.Valor.Equals(valor, StringComparison.OrdinalIgnoreCase)) {
                cb.SelectedIndex = i;
                return;
            }
        }
        if (cb.Items.Count > fallbackIndex) cb.SelectedIndex = fallbackIndex;
    }

    private void AplicarBaseCalidadEnControles() {
        SeleccionarComboPorValor(cbBackend, "Vulkan", 0);
        SeleccionarComboPorValor(cbResolucion, "0", 0);
        SeleccionarComboPorValor(cbShaders, "2", 2);
        SeleccionarComboPorValor(cbOverclock, "0.85", 3);
        chkVsync.Checked = true;
        chkHiresTextures.Checked = true;
    }

    private void AplicarBaseCompatibilidadEnControles() {
        SeleccionarComboPorValor(cbBackend, "D3D", 1);
        SeleccionarComboPorValor(cbResolucion, "1", 1);
        SeleccionarComboPorValor(cbShaders, "0", 0);
        SeleccionarComboPorValor(cbOverclock, "0.50", 0);
        chkVsync.Checked = false;
        chkHiresTextures.Checked = false;
    }

    private string LeerClaveIni(string ruta, string seccion, string clave, string defecto) {
        if (!File.Exists(ruta)) return defecto;
        bool enSeccion = false;
        foreach (string line in File.ReadAllLines(ruta)) {
            string trim = line.Trim();
            if (trim.StartsWith("[") && trim.EndsWith("]")) {
                enSeccion = trim.Equals("[" + seccion + "]", StringComparison.OrdinalIgnoreCase);
                continue;
            }
            if (enSeccion && trim.StartsWith(clave, StringComparison.OrdinalIgnoreCase)) {
                int eq = trim.IndexOf('=');
                if (eq > 0 && trim.Substring(0, eq).Trim().Equals(clave, StringComparison.OrdinalIgnoreCase)) {
                    return trim.Substring(eq + 1).Trim();
                }
            }
        }
        return defecto;
    }

    private void DetectarEstadoActual() {
        cargandoUI = true;

        string backend = LeerClaveIni(dolphinIniPath, "Core", "GFXBackend", "Vulkan");
        string ocEnable = LeerClaveIni(dolphinIniPath, "Core", "OverclockEnable", "True");
        string ocRaw = LeerClaveIni(dolphinIniPath, "Core", "Overclock", "0.85");
        string audioBackend = LeerClaveIni(dolphinIniPath, "DSP", "Backend", "Cubeb");
        string fullscreenRaw = LeerClaveIni(dolphinIniPath, "Display", "Fullscreen", "True");

        string res = LeerClaveIni(gfxIniPath, "Settings", "InternalResolution", "0");
        string shaders = LeerClaveIni(gfxIniPath, "Settings", "ShaderCompilationMode", "2");
        string aspect = LeerClaveIni(gfxIniPath, "Settings", "AspectRatio", "0");
        string hiresRaw = LeerClaveIni(gfxIniPath, "Settings", "HiresTextures", "True");
        string vsyncRaw = LeerClaveIni(gfxIniPath, "Hardware", "VSync", "True");

        string ocValor = "0.85";
        if (ocEnable.Equals("False", StringComparison.OrdinalIgnoreCase)) {
            ocValor = "OFF";
        } else {
            double ocNum;
            if (double.TryParse(ocRaw, NumberStyles.Any, CultureInfo.InvariantCulture, out ocNum)) {
                if (ocNum <= 0.52) ocValor = "0.50";
                else if (ocNum <= 0.65) ocValor = "0.60";
                else if (ocNum <= 0.79) ocValor = "0.75";
                else if (ocNum <= 0.90) ocValor = "0.85";
                else ocValor = "1.25";
            }
        }

        bool vsync = vsyncRaw.Equals("True", StringComparison.OrdinalIgnoreCase);
        bool hires = hiresRaw.Equals("True", StringComparison.OrdinalIgnoreCase);
        bool fullscreen = fullscreenRaw.Equals("True", StringComparison.OrdinalIgnoreCase);

        SeleccionarComboPorValor(cbBackend, backend, 0);
        SeleccionarComboPorValor(cbResolucion, res, 0);
        SeleccionarComboPorValor(cbShaders, shaders, 2);
        SeleccionarComboPorValor(cbOverclock, ocValor, 3);
        chkVsync.Checked = vsync;
        chkHiresTextures.Checked = hires;

        chkFullscreen.Checked = fullscreen;
        SeleccionarComboPorValor(cbAspect, aspect, 0);
        SeleccionarComboPorValor(cbAudio, audioBackend, 0);

        bool esCalidad = backend.Equals("Vulkan", StringComparison.OrdinalIgnoreCase) &&
                         res == "0" && shaders == "2" && ocValor == "0.85" && vsync && hires;

        bool esCompat = backend.Equals("D3D", StringComparison.OrdinalIgnoreCase) &&
                        res == "1" && shaders == "0" && ocValor == "0.50" && !vsync && !hires;

        if (esCalidad) {
            rbCalidad.Checked = true;
            AlternarControlesAvanzados(false);
        } else if (esCompat) {
            rbCompatibilidad.Checked = true;
            AlternarControlesAvanzados(false);
        } else {
            rbAvanzado.Checked = true;
            AlternarControlesAvanzados(true);
        }

        // Cargar perfiles de mando
        comboMandos.Items.Clear();
        string wiimote1Actual = "";
        if (File.Exists(wiimoteIniPath)) {
            string fullW = File.ReadAllText(wiimoteIniPath);
            int idx2 = fullW.IndexOf("[Wiimote2]");
            wiimote1Actual = (idx2 >= 0 ? fullW.Substring(0, idx2) : fullW).Trim();
        }

        int indiceDetectado = 0;
        if (Directory.Exists(profilesDir)) {
            string[] files = Directory.GetFiles(profilesDir, "*.ini");
            for (int i = 0; i < files.Length; i++) {
                string nombre = Path.GetFileNameWithoutExtension(files[i]);
                comboMandos.Items.Add(nombre);

                string contenidoPerfil = File.ReadAllText(files[i]).Replace("[Profile]", "[Wiimote1]").Trim();
                if (!string.IsNullOrEmpty(wiimote1Actual) && contenidoPerfil == wiimote1Actual) {
                    indiceDetectado = i;
                }
            }
        }
        if (comboMandos.Items.Count > 0) {
            comboMandos.SelectedIndex = indiceDetectado;
        }

        cargandoUI = false;
    }

    private bool DolphinEstaAbierto() {
        return Process.GetProcessesByName("Dolphin").Length > 0;
    }

    private void LimpiarRutasAbsolutasDolphinIni(bool forzarSiAbierto) {
        if (!File.Exists(dolphinIniPath)) return;
        if (!forzarSiAbierto && DolphinEstaAbierto()) return;

        string[] lineas = File.ReadAllLines(dolphinIniPath);
        List<string> resultado = new List<string>();
        bool modificado = false;

        foreach (string linea in lineas) {
            string trim = linea.Trim();
            bool tieneUnidadFija = trim.Contains(":/") || trim.Contains(":\\");

            if (tieneUnidadFija &&
                (trim.StartsWith("WFSPath", StringComparison.OrdinalIgnoreCase) ||
                 trim.StartsWith("NANDRootPath", StringComparison.OrdinalIgnoreCase) ||
                 trim.StartsWith("DumpPath", StringComparison.OrdinalIgnoreCase) ||
                 trim.StartsWith("LoadPath", StringComparison.OrdinalIgnoreCase) ||
                 trim.StartsWith("ResourcePackPath", StringComparison.OrdinalIgnoreCase))) {
                modificado = true;
                continue;
            }

            if (tieneUnidadFija && trim.StartsWith("ISOPath0", StringComparison.OrdinalIgnoreCase)) {
                resultado.Add("ISOPath0 = .\\games");
                modificado = true;
                continue;
            }

            if (tieneUnidadFija && trim.StartsWith("DefaultISO", StringComparison.OrdinalIgnoreCase)) {
                resultado.Add("DefaultISO = games/Rock Band 3 (USA).wbfs");
                modificado = true;
                continue;
            }

            if (tieneUnidadFija &&
                (trim.StartsWith("BIOS", StringComparison.OrdinalIgnoreCase) ||
                 trim.StartsWith("SavesPath", StringComparison.OrdinalIgnoreCase))) {
                int eq = trim.IndexOf('=');
                if (eq > 0) {
                    resultado.Add(trim.Substring(0, eq).Trim() + " = ");
                    modificado = true;
                    continue;
                }
            }

            resultado.Add(linea);
        }

        if (modificado) {
            File.WriteAllLines(dolphinIniPath, resultado.ToArray());
        }
    }

    private void EscribirClaveIni(string ruta, string seccion, string clave, string valor) {
        List<string> lineas = new List<string>();
        if (File.Exists(ruta)) {
            lineas.AddRange(File.ReadAllLines(ruta));
        }

        List<string> resultado = new List<string>();
        bool seccionEncontrada = false;
        bool enSeccion = false;
        bool claveEscrita = false;

        for (int i = 0; i < lineas.Count; i++) {
            string linea = lineas[i];
            string trim = linea.Trim();

            if (trim.StartsWith("[") && trim.EndsWith("]")) {
                if (enSeccion && !claveEscrita) {
                    resultado.Add(clave + " = " + valor);
                    claveEscrita = true;
                }
                enSeccion = trim.Equals("[" + seccion + "]", StringComparison.OrdinalIgnoreCase);
                if (enSeccion) seccionEncontrada = true;
                resultado.Add(linea);
                continue;
            }

            if (enSeccion && trim.StartsWith(clave, StringComparison.OrdinalIgnoreCase)) {
                int eq = trim.IndexOf('=');
                if (eq > 0 && trim.Substring(0, eq).Trim().Equals(clave, StringComparison.OrdinalIgnoreCase)) {
                    resultado.Add(clave + " = " + valor);
                    claveEscrita = true;
                    continue;
                }
            }

            resultado.Add(linea);
        }

        if (!seccionEncontrada) {
            resultado.Add("[" + seccion + "]");
            resultado.Add(clave + " = " + valor);
        } else if (enSeccion && !claveEscrita) {
            resultado.Add(clave + " = " + valor);
        }

        Directory.CreateDirectory(Path.GetDirectoryName(ruta));
        File.WriteAllLines(ruta, resultado.ToArray());
    }

    private bool AplicarConfiguracion(bool avisarSiAbierto) {
        if (avisarSiAbierto && DolphinEstaAbierto()) {
            MessageBox.Show(
                "Dolphin est\u00e1 abierto en este momento.\nCi\u00e9rralo primero para que no sobrescriba los cambios.",
                "Emulador en ejecuci\u00f3n",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return false;
        }

        LimpiarRutasAbsolutasDolphinIni(true);

        OpcionItem itemBackend = cbBackend.SelectedItem as OpcionItem;
        OpcionItem itemRes = cbResolucion.SelectedItem as OpcionItem;
        OpcionItem itemShaders = cbShaders.SelectedItem as OpcionItem;
        OpcionItem itemOc = cbOverclock.SelectedItem as OpcionItem;
        OpcionItem itemAspect = cbAspect.SelectedItem as OpcionItem;
        OpcionItem itemAudio = cbAudio.SelectedItem as OpcionItem;

        string valBackend = itemBackend != null ? itemBackend.Valor : "Vulkan";
        string valRes = itemRes != null ? itemRes.Valor : "0";
        string valShaders = itemShaders != null ? itemShaders.Valor : "2";
        string valOc = itemOc != null ? itemOc.Valor : "0.85";
        string valVsync = chkVsync.Checked ? "True" : "False";

        string valHires = chkHiresTextures.Checked ? "True" : "False";
        string valFullscreen = chkFullscreen.Checked ? "True" : "False";
        string valAspect = itemAspect != null ? itemAspect.Valor : "0";
        string valAudio = itemAudio != null ? itemAudio.Valor : "Cubeb";

        // 1. Escribir en Dolphin.ini
        EscribirClaveIni(dolphinIniPath, "Core", "GFXBackend", valBackend);
        if (valOc == "OFF") {
            EscribirClaveIni(dolphinIniPath, "Core", "OverclockEnable", "False");
            EscribirClaveIni(dolphinIniPath, "Core", "Overclock", "1.00");
        } else {
            EscribirClaveIni(dolphinIniPath, "Core", "OverclockEnable", "True");
            EscribirClaveIni(dolphinIniPath, "Core", "Overclock", valOc);
        }
        EscribirClaveIni(dolphinIniPath, "DSP", "Backend", valAudio);
        EscribirClaveIni(dolphinIniPath, "Display", "Fullscreen", valFullscreen);

        // 2. Escribir en GFX.ini
        EscribirClaveIni(gfxIniPath, "Settings", "InternalResolution", valRes);
        EscribirClaveIni(gfxIniPath, "Settings", "ShaderCompilationMode", valShaders);
        EscribirClaveIni(gfxIniPath, "Settings", "AspectRatio", valAspect);
        EscribirClaveIni(gfxIniPath, "Settings", "HiresTextures", valHires);
        EscribirClaveIni(gfxIniPath, "Settings", "CacheHiresTextures", valHires);
        EscribirClaveIni(gfxIniPath, "Hardware", "VSync", valVsync);

        if (rbCalidad.Checked) {
            EscribirClaveIni(gfxIniPath, "Enhancements", "MaxAnisotropy", "4");
            EscribirClaveIni(gfxIniPath, "Settings", "MSAA", "0x00000002");
        } else if (rbCompatibilidad.Checked) {
            EscribirClaveIni(gfxIniPath, "Enhancements", "MaxAnisotropy", "0");
            EscribirClaveIni(gfxIniPath, "Settings", "MSAA", "0x00000001");
        }

        // 3. Aplicar perfil de mando seleccionado en WiimoteNew.ini
        if (comboMandos.SelectedItem != null) {
            string profileFile = Path.Combine(profilesDir, comboMandos.SelectedItem.ToString() + ".ini");
            if (File.Exists(profileFile)) {
                string wiimote1Section = File.ReadAllText(profileFile).Replace("[Profile]", "[Wiimote1]").Trim();
                string restOfFile = "";
                if (File.Exists(wiimoteIniPath)) {
                    string current = File.ReadAllText(wiimoteIniPath);
                    int idx = current.IndexOf("[Wiimote2]");
                    if (idx >= 0) {
                        restOfFile = "\r\n" + current.Substring(idx).Trim();
                    }
                }
                File.WriteAllText(wiimoteIniPath, wiimote1Section + restOfFile + "\r\n");
            }
        }

        return true;
    }

    private bool VerificarArchivosParaLanzar(bool esRB3) {
        List<string> faltantes = new List<string>();
        string dolphinExe = Path.Combine(dolphinDir, "Dolphin.exe");
        string portableTxt = Path.Combine(dolphinDir, "portable.txt");

        if (!File.Exists(dolphinExe)) faltantes.Add("- Dolphin-x64\\Dolphin.exe");
        if (!File.Exists(portableTxt)) faltantes.Add("- Dolphin-x64\\portable.txt");

        if (esRB3) {
            string isoPath = Path.Combine(dolphinDir, "games", "Rock Band 3 (USA).wbfs");
            if (!File.Exists(isoPath)) faltantes.Add("- Dolphin-x64\\games\\Rock Band 3 (USA).wbfs");

            string gamesDir = Path.Combine(dolphinDir, "games");
            string[] dolFiles = Directory.Exists(gamesDir) ? Directory.GetFiles(gamesDir, "*.dol", SearchOption.AllDirectories) : new string[0];
            if (dolFiles.Length == 0) faltantes.Add("- Archivo .dol de RB3 Enhanced dentro de Dolphin-x64\\games");
        } else {
            string rb2Path = Path.Combine(dolphinDir, "games", "Rock Band 2 (USA).wbfs");
            if (!File.Exists(rb2Path)) faltantes.Add("- Dolphin-x64\\games\\Rock Band 2 (USA).wbfs");
        }

        if (faltantes.Count > 0) {
            MessageBox.Show(
                "No se puede iniciar el juego porque faltan los siguientes archivos:\r\n\r\n" +
                string.Join("\r\n", faltantes.ToArray()) +
                "\r\n\r\nAseg\u00farate de haber extra\u00eddo todo el .zip completo.",
                "Archivos faltantes",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
            return false;
        }
        return true;
    }

    private void LanzarRB3() {
        if (!VerificarArchivosParaLanzar(true)) return;

        string dolphinExe = Path.Combine(dolphinDir, "Dolphin.exe");
        string isoPath = Path.Combine(dolphinDir, "games", "Rock Band 3 (USA).wbfs");
        string[] dolFiles = Directory.GetFiles(Path.Combine(dolphinDir, "games"), "*.dol", SearchOption.AllDirectories);
        string dolPath = dolFiles[0];

        ProcessStartInfo psi = new ProcessStartInfo();
        psi.FileName = dolphinExe;
        psi.WorkingDirectory = dolphinDir;
        psi.Arguments = string.Format("-b -C \"Dolphin.Core.DefaultISO={0}\" -e \"{1}\"", isoPath, dolPath);
        Process.Start(psi);
        if (this.Visible) this.Close();
    }

    private void LanzarRB2() {
        if (!VerificarArchivosParaLanzar(false)) return;

        string dolphinExe = Path.Combine(dolphinDir, "Dolphin.exe");
        string rb2Path = Path.Combine(dolphinDir, "games", "Rock Band 2 (USA).wbfs");

        ProcessStartInfo psi = new ProcessStartInfo();
        psi.FileName = dolphinExe;
        psi.WorkingDirectory = dolphinDir;
        psi.Arguments = string.Format("-b -e \"{0}\"", rb2Path);
        Process.Start(psi);
        if (this.Visible) this.Close();
    }

    private void AbrirDolphin() {
        string dolphinExe = Path.Combine(dolphinDir, "Dolphin.exe");
        if (!File.Exists(dolphinExe)) {
            MessageBox.Show("No se encontr\u00f3 Dolphin-x64\\Dolphin.exe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        ProcessStartInfo psi = new ProcessStartInfo();
        psi.FileName = dolphinExe;
        psi.WorkingDirectory = dolphinDir;
        Process.Start(psi);
    }

    // Funciones de Partidas (Tab 2)
    private void ActualizarEstadoPartidas() {
        bool tieneRB3 = Directory.Exists(saveRB3Dir) && Directory.GetFiles(saveRB3Dir).Length > 0;
        bool tieneRB2 = Directory.Exists(saveRB2Dir) && Directory.GetFiles(saveRB2Dir).Length > 0;
        int totalBackups = 0;
        if (Directory.Exists(backupsRootDir)) {
            totalBackups = Directory.GetDirectories(backupsRootDir, "Backup_*").Length;
        }

        lblEstadoPartidas.Text = string.Format(
            "Partida RB3: {0}   |   Partida RB2: {1}\r\nRespaldos guardados disponibles: {2}",
            tieneRB3 ? "Detectada" : "Vac\u00eda (Nueva)",
            tieneRB2 ? "Detectada" : "Vac\u00eda (Nueva)",
            totalBackups
        );
    }

    private void CopiarArchivosCarpeta(string origen, string destino) {
        if (!Directory.Exists(origen)) return;
        string[] files = Directory.GetFiles(origen);
        if (files.Length == 0) return;

        Directory.CreateDirectory(destino);
        foreach (string f in files) {
            File.Copy(f, Path.Combine(destino, Path.GetFileName(f)), true);
        }
    }

    private void CrearRespaldoPartidas() {
        bool hayRB3 = Directory.Exists(saveRB3Dir) && Directory.GetFiles(saveRB3Dir).Length > 0;
        bool hayRB2 = Directory.Exists(saveRB2Dir) && Directory.GetFiles(saveRB2Dir).Length > 0;

        if (!hayRB3 && !hayRB2) {
            MessageBox.Show("No hay ninguna partida guardada todav\u00eda para respaldar.", "Sin partidas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string folderName = "Backup_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        string targetDir = Path.Combine(backupsRootDir, folderName);

        CopiarArchivosCarpeta(saveRB3Dir, Path.Combine(targetDir, "RB3_535a4245"));
        CopiarArchivosCarpeta(saveRB2Dir, Path.Combine(targetDir, "RB2_535a4145"));

        ActualizarEstadoPartidas();
        MessageBox.Show(
            "Respaldo creado con \u00e9xito en:\r\nDolphin-x64\\User\\Backups_Partidas\\" + folderName,
            "Respaldo completado",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
    }

    private void RestaurarUltimoRespaldo() {
        if (DolphinEstaAbierto()) {
            MessageBox.Show("Cierra Dolphin antes de restaurar una partida.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!Directory.Exists(backupsRootDir)) {
            MessageBox.Show("No existe ning\u00fan respaldo guardado todav\u00eda.", "Sin respaldos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string[] backups = Directory.GetDirectories(backupsRootDir, "Backup_*");
        if (backups.Length == 0) {
            MessageBox.Show("No existe ning\u00fan respaldo guardado todav\u00eda.", "Sin respaldos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Array.Sort(backups);
        string ultimo = backups[backups.Length - 1];
        string nombreBackup = Path.GetFileName(ultimo);

        DialogResult res = MessageBox.Show(
            "\u00bfRestaurar el respaldo m\u00e1s reciente (" + nombreBackup + ")?\r\nEsto sobrescribir\u00e1 las partidas actuales.",
            "Confirmar restauraci\u00f3n",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );
        if (res != DialogResult.Yes) return;

        CopiarArchivosCarpeta(Path.Combine(ultimo, "RB3_535a4245"), saveRB3Dir);
        CopiarArchivosCarpeta(Path.Combine(ultimo, "RB2_535a4145"), saveRB2Dir);

        ActualizarEstadoPartidas();
        MessageBox.Show("Partidas restauradas correctamente.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ReiniciarPartidas() {
        if (DolphinEstaAbierto()) {
            MessageBox.Show("Cierra Dolphin antes de reiniciar las partidas.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult res = MessageBox.Show(
            "\u00bfSeguro que quieres borrar las partidas guardadas de Rock Band 3 y Rock Band 2?\r\n\r\nTus canciones DLC NO se borrar\u00e1n, pero el progreso de banda y puntuaciones empezar\u00e1n desde cero.",
            "Reiniciar partidas",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );
        if (res != DialogResult.Yes) return;

        if (Directory.Exists(saveRB3Dir)) {
            foreach (string f in Directory.GetFiles(saveRB3Dir)) File.Delete(f);
        }
        if (Directory.Exists(saveRB2Dir)) {
            foreach (string f in Directory.GetFiles(saveRB2Dir)) File.Delete(f);
        }

        ActualizarEstadoPartidas();
        MessageBox.Show("Partidas eliminadas. Los juegos iniciar\u00e1n limpios.", "Partidas reiniciadas", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Accesos directos en Escritorio y Menu Inicio
    private void CrearAccesosDirectos() {
        try {
            string exePath = Application.ExecutablePath;
            string desktopDir = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string startMenuDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Programs),
                "Otobako Launcher"
            );
            Directory.CreateDirectory(startMenuDir);

            string icoLauncher = Path.Combine(backupIconsDir, "Otobako.ico");
            string icoRB3 = Path.Combine(backupIconsDir, "Rock Band 3.ico");
            string icoRB2 = Path.Combine(backupIconsDir, "Rock Band 2.ico");

            string[] destinos = new string[] { desktopDir, startMenuDir };
            foreach (string dir in destinos) {
                CrearAccesoDirecto(
                    Path.Combine(dir, "Otobako Launcher.lnk"),
                    exePath,
                    "",
                    baseDir,
                    icoLauncher,
                    "Otobako Launcher By Asuran"
                );
                CrearAccesoDirecto(
                    Path.Combine(dir, "Rock Band 3 Enhanced.lnk"),
                    exePath,
                    "--rb3",
                    baseDir,
                    icoRB3,
                    "Jugar Rock Band 3 Enhanced"
                );
                CrearAccesoDirecto(
                    Path.Combine(dir, "Rock Band 2.lnk"),
                    exePath,
                    "--rb2",
                    baseDir,
                    icoRB2,
                    "Jugar Rock Band 2"
                );
            }

            MessageBox.Show(
                "Se crearon los 3 accesos directos en el Escritorio y en el Men\u00fa Inicio:\r\n\r\n" +
                "- Otobako Launcher\r\n" +
                "- Rock Band 3 Enhanced\r\n" +
                "- Rock Band 2\r\n\r\n" +
                "Tambi\u00e9n puedes agregarlos directamente a Steam desde Juegos -> A\u00f1adir un producto que no es de Steam.",
                "Accesos directos creados",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        } catch (Exception ex) {
            MessageBox.Show(
                "No se pudieron crear los accesos directos:\r\n" + ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void CrearAccesoDirecto(string rutaLnk, string targetExe, string argumentos, string workingDir, string iconPath, string descripcion) {
        Type shellType = Type.GetTypeFromProgID("WScript.Shell");
        if (shellType == null) return;
        object shell = Activator.CreateInstance(shellType);
        object shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { rutaLnk });
        Type scType = shortcut.GetType();
        scType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { targetExe });
        if (!string.IsNullOrEmpty(argumentos)) {
            scType.InvokeMember("Arguments", BindingFlags.SetProperty, null, shortcut, new object[] { argumentos });
        }
        scType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { workingDir });
        if (!string.IsNullOrEmpty(iconPath) && File.Exists(iconPath)) {
            scType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { iconPath + ",0" });
        }
        if (!string.IsNullOrEmpty(descripcion)) {
            scType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { descripcion });
        }
        scType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
    }

    // Diagnostico de archivos (Tab 2)
    private void EjecutarDiagnostico() {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== DIAGN\u00d3STICO DEL PAQUETE PORT\u00c1TIL ===");
        sb.AppendLine();

        AppendCheck(sb, File.Exists(Path.Combine(dolphinDir, "Dolphin.exe")), "Emulador (Dolphin-x64\\Dolphin.exe)");
        AppendCheck(sb, File.Exists(Path.Combine(dolphinDir, "portable.txt")), "Modo port\u00e1til (Dolphin-x64\\portable.txt)");
        AppendCheck(sb, File.Exists(Path.Combine(dolphinDir, "games", "Rock Band 3 (USA).wbfs")), "ISO Rock Band 3 (USA).wbfs");

        string gamesDir = Path.Combine(dolphinDir, "games");
        bool tieneDol = Directory.Exists(gamesDir) && Directory.GetFiles(gamesDir, "*.dol", SearchOption.AllDirectories).Length > 0;
        AppendCheck(sb, tieneDol, "Mod RB3 Enhanced (.dol)");

        AppendCheck(sb, File.Exists(Path.Combine(dolphinDir, "games", "Rock Band 2 (USA).wbfs")), "ISO Rock Band 2 (USA).wbfs");
        AppendCheck(sb, File.Exists(Path.Combine(profilesDir, "RB (Guitarra).ini")), "Perfil de mando: RB (Guitarra)");
        AppendCheck(sb, File.Exists(Path.Combine(profilesDir, "RB (Bater\u00eda).ini")), "Perfil de mando: RB (Bater\u00eda)");

        bool rutasLimpias = true;
        if (File.Exists(dolphinIniPath)) {
            string iniText = File.ReadAllText(dolphinIniPath);
            if (iniText.Contains(":/") || iniText.Contains(":\\")) rutasLimpias = false;
        }
        AppendCheck(sb, rutasLimpias, "Dolphin.ini libre de rutas absolutas (C:/F:)");

        txtDiagnostico.Text = sb.ToString();
    }

    private void AppendCheck(StringBuilder sb, bool ok, string etiqueta) {
        sb.AppendLine(string.Format("[{0}] {1}", ok ? "OK" : "FALTA", etiqueta));
    }

    [STAThread]
    static void Main(string[] args) {
        Application.EnableVisualStyles();
        OtobakoLauncher launcher = new OtobakoLauncher();
        if (args != null && args.Length > 0 &&
            (args[0].Equals("--rb3", StringComparison.OrdinalIgnoreCase) ||
             args[0].Equals("--rb2", StringComparison.OrdinalIgnoreCase))) {
            launcher.EjecutarModoDirecto(args[0]);
            return;
        }
        Application.Run(launcher);
    }
}