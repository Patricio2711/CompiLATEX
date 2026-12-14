using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace CompiladorTex
{
    public enum SetupChoice
    {
        None,
        TinyTeX,
        MiKTeX
    }

    public class EngineSetupDialog : Form
    {
        public SetupChoice Choice { get; private set; }

        public EngineSetupDialog(Icon appIcon)
        {
            this.Choice = SetupChoice.None;
            this.Text = "Motor LaTeX no encontrado";
            this.Icon = appIcon;
            this.ClientSize = new Size(520, 290);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 9.5f);
            this.BackColor = Color.White;

            Label titleLabel = new Label();
            titleLabel.Text = "Esta PC no tiene un compilador LaTeX instalado";
            titleLabel.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            titleLabel.ForeColor = ColorTranslator.FromHtml("#1B365D");
            titleLabel.Location = new Point(20, 18);
            titleLabel.Size = new Size(480, 26);

            Label descLabel = new Label();
            descLabel.Text = "Eleg\u00ed c\u00f3mo quer\u00e9s configurarlo autom\u00e1ticamente (se hace una sola vez):";
            descLabel.ForeColor = ColorTranslator.FromHtml("#4A5568");
            descLabel.Location = new Point(20, 48);
            descLabel.Size = new Size(480, 22);

            Button tinyBtn = new Button();
            tinyBtn.Text = "Descargar TinyTeX portable (Recomendado)";
            tinyBtn.Location = new Point(20, 82);
            tinyBtn.Size = new Size(480, 38);
            tinyBtn.BackColor = ColorTranslator.FromHtml("#1B365D");
            tinyBtn.ForeColor = Color.White;
            tinyBtn.FlatStyle = FlatStyle.Flat;
            tinyBtn.FlatAppearance.BorderSize = 0;
            tinyBtn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            tinyBtn.Cursor = Cursors.Hand;
            tinyBtn.Click += new EventHandler(delegate(object s, EventArgs e)
            {
                this.Choice = SetupChoice.TinyTeX;
                this.DialogResult = DialogResult.OK;
                this.Close();
            });

            Label tinyInfo = new Label();
            tinyInfo.Text = "Sin permisos de admin. Guarda el motor en .\\tex\\ (~236 MB) desde github.com/rstudio/tinytex-releases.";
            tinyInfo.Font = new Font("Segoe UI", 8.5f);
            tinyInfo.ForeColor = ColorTranslator.FromHtml("#64748B");
            tinyInfo.Location = new Point(22, 124);
            tinyInfo.Size = new Size(476, 32);

            Button miktexBtn = new Button();
            miktexBtn.Text = "Instalar MiKTeX en Windows (winget)";
            miktexBtn.Location = new Point(20, 166);
            miktexBtn.Size = new Size(480, 36);
            miktexBtn.FlatStyle = FlatStyle.System;
            miktexBtn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            miktexBtn.Click += new EventHandler(delegate(object s, EventArgs e)
            {
                this.Choice = SetupChoice.MiKTeX;
                this.DialogResult = DialogResult.OK;
                this.Close();
            });

            Label miktexInfo = new Label();
            miktexInfo.Text = "Instala MiKTeX.MiKTeX en el sistema y activa descarga autom\u00e1tica de paquetes.";
            miktexInfo.Font = new Font("Segoe UI", 8.5f);
            miktexInfo.ForeColor = ColorTranslator.FromHtml("#64748B");
            miktexInfo.Location = new Point(22, 206);
            miktexInfo.Size = new Size(476, 22);

            Button cancelBtn = new Button();
            cancelBtn.Text = "Cancelar";
            cancelBtn.Location = new Point(400, 242);
            cancelBtn.Size = new Size(100, 32);
            cancelBtn.FlatStyle = FlatStyle.System;
            cancelBtn.Click += new EventHandler(delegate(object s, EventArgs e)
            {
                this.Choice = SetupChoice.None;
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            });

            this.Controls.Add(titleLabel);
            this.Controls.Add(descLabel);
            this.Controls.Add(tinyBtn);
            this.Controls.Add(tinyInfo);
            this.Controls.Add(miktexBtn);
            this.Controls.Add(miktexInfo);
            this.Controls.Add(cancelBtn);
        }
    }

    public class DropZonePanel : Panel
    {
        private bool isDragHover;

        public bool IsDragHover
        {
            get { return isDragHover; }
            set
            {
                if (isDragHover != value)
                {
                    isDragHover = value;
                    Invalidate();
                }
            }
        }

        public DropZonePanel()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            this.Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF rect = new RectangleF(2, 2, this.Width - 5, this.Height - 5);
            float radius = 14f;
            using (GraphicsPath path = CreateRoundedRect(rect, radius))
            {
                Color bg = isDragHover
                    ? ColorTranslator.FromHtml("#DBEAFE")
                    : ColorTranslator.FromHtml("#F0F7FF");
                Color border = isDragHover
                    ? ColorTranslator.FromHtml("#1B365D")
                    : ColorTranslator.FromHtml("#60A5FA");

                using (SolidBrush brush = new SolidBrush(bg))
                {
                    g.FillPath(brush, path);
                }

                using (Pen pen = new Pen(border, 2f))
                {
                    pen.DashStyle = DashStyle.Dash;
                    g.DrawPath(pen, path);
                }
            }

            // Icono vectorial minimalista de archivo con flecha centrado arriba.
            float cx = this.Width / 2f;
            float topY = 16f;
            Color iconColor = isDragHover
                ? ColorTranslator.FromHtml("#1B365D")
                : ColorTranslator.FromHtml("#2B6CB0");

            using (Pen iconPen = new Pen(iconColor, 2.2f))
            {
                iconPen.StartCap = LineCap.Round;
                iconPen.EndCap = LineCap.Round;
                iconPen.LineJoin = LineJoin.Round;

                PointF[] docPoints = new PointF[]
                {
                    new PointF(cx - 11f, topY),
                    new PointF(cx + 4f, topY),
                    new PointF(cx + 11f, topY + 7f),
                    new PointF(cx + 11f, topY + 26f),
                    new PointF(cx - 11f, topY + 26f),
                    new PointF(cx - 11f, topY)
                };
                g.DrawLines(iconPen, docPoints);

                g.DrawLine(iconPen, cx, topY + 9f, cx, topY + 20f);
                g.DrawLine(iconPen, cx - 4f, topY + 16f, cx, topY + 20f);
                g.DrawLine(iconPen, cx + 4f, topY + 16f, cx, topY + 20f);
            }
        }

        private static GraphicsPath CreateRoundedRect(RectangleF bounds, float radius)
        {
            float d = radius * 2f;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class MainForm : Form
    {
        private const string TinyTexUrl = "https://github.com/rstudio/tinytex-releases/releases/download/daily/TinyTeX.zip";

        private DropZonePanel dropPanel;
        private Label dropTitleLabel;
        private Label dropSubtitleLabel;
        private Label fileBadgeLabel;
        private ToolTip toolTip;
        private ComboBox passesComboBox;
        private CheckBox openPdfCheckBox;
        private Button compileButton;
        private Button openPdfButton;
        private Button openFolderButton;
        private ProgressBar progressBar;
        private Label statusLabel;
        private TextBox logTextBox;

        private string selectedInputPath;
        private string lastOutputPdfPath;
        private string lastOutputFolder;
        private bool isCompiling;

        public MainForm(string initialPath)
        {
            InitializeUi();
            LoadInitialFile(initialPath);
        }

        private void InitializeUi()
        {
            this.Text = "CompiLATEX (MiKTeX / TinyTeX)";
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            this.ClientSize = new Size(640, 520);
            this.MinimumSize = new Size(580, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f);
            this.BackColor = Color.White;
            this.AllowDrop = true;
            this.DragEnter += new DragEventHandler(OnDragEnter);
            this.DragLeave += new EventHandler(OnDragLeave);
            this.DragDrop += new DragEventHandler(OnDragDrop);

            toolTip = new ToolTip();

            // Tarjeta dedicada para arrastrar y soltar archivos.
            dropPanel = new DropZonePanel();
            dropPanel.Location = new Point(18, 16);
            dropPanel.Size = new Size(604, 130);
            dropPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dropPanel.BackColor = Color.White;
            dropPanel.AllowDrop = true;
            dropPanel.DragEnter += new DragEventHandler(OnDragEnter);
            dropPanel.DragLeave += new EventHandler(OnDragLeave);
            dropPanel.DragDrop += new DragEventHandler(OnDragDrop);
            dropPanel.Click += new EventHandler(OnBrowseClick);

            dropTitleLabel = new Label();
            dropTitleLabel.Text = "Solt\u00e1 ac\u00e1 tu .zip de Overleaf o archivo .tex";
            dropTitleLabel.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            dropTitleLabel.ForeColor = ColorTranslator.FromHtml("#1B365D");
            dropTitleLabel.BackColor = Color.Transparent;
            dropTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            dropTitleLabel.Location = new Point(16, 48);
            dropTitleLabel.Size = new Size(572, 26);
            dropTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dropTitleLabel.Cursor = Cursors.Hand;
            dropTitleLabel.AllowDrop = true;
            dropTitleLabel.DragEnter += new DragEventHandler(OnDragEnter);
            dropTitleLabel.DragLeave += new EventHandler(OnDragLeave);
            dropTitleLabel.DragDrop += new DragEventHandler(OnDragDrop);
            dropTitleLabel.Click += new EventHandler(OnBrowseClick);

            dropSubtitleLabel = new Label();
            dropSubtitleLabel.Text = "o hac\u00e9 clic en esta ventanita para buscarlo en tu PC";
            dropSubtitleLabel.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            dropSubtitleLabel.ForeColor = ColorTranslator.FromHtml("#64748B");
            dropSubtitleLabel.BackColor = Color.Transparent;
            dropSubtitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            dropSubtitleLabel.Location = new Point(16, 74);
            dropSubtitleLabel.Size = new Size(572, 20);
            dropSubtitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dropSubtitleLabel.Cursor = Cursors.Hand;
            dropSubtitleLabel.AllowDrop = true;
            dropSubtitleLabel.DragEnter += new DragEventHandler(OnDragEnter);
            dropSubtitleLabel.DragLeave += new EventHandler(OnDragLeave);
            dropSubtitleLabel.DragDrop += new DragEventHandler(OnDragDrop);
            dropSubtitleLabel.Click += new EventHandler(OnBrowseClick);

            fileBadgeLabel = new Label();
            fileBadgeLabel.Text = "Ning\u00fan archivo seleccionado";
            fileBadgeLabel.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            fileBadgeLabel.ForeColor = ColorTranslator.FromHtml("#64748B");
            fileBadgeLabel.BackColor = Color.Transparent;
            fileBadgeLabel.TextAlign = ContentAlignment.MiddleCenter;
            fileBadgeLabel.Location = new Point(16, 98);
            fileBadgeLabel.Size = new Size(572, 22);
            fileBadgeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            fileBadgeLabel.Cursor = Cursors.Hand;
            fileBadgeLabel.AllowDrop = true;
            fileBadgeLabel.DragEnter += new DragEventHandler(OnDragEnter);
            fileBadgeLabel.DragLeave += new EventHandler(OnDragLeave);
            fileBadgeLabel.DragDrop += new DragEventHandler(OnDragDrop);
            fileBadgeLabel.Click += new EventHandler(OnBrowseClick);

            dropPanel.Controls.Add(dropTitleLabel);
            dropPanel.Controls.Add(dropSubtitleLabel);
            dropPanel.Controls.Add(fileBadgeLabel);

            // Fila de opciones de compilacion.
            Label passesLabel = new Label();
            passesLabel.Text = "Pasadas:";
            passesLabel.Location = new Point(18, 162);
            passesLabel.Size = new Size(64, 24);
            passesLabel.TextAlign = ContentAlignment.MiddleLeft;

            passesComboBox = new ComboBox();
            passesComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            passesComboBox.Location = new Point(86, 160);
            passesComboBox.Size = new Size(236, 26);
            passesComboBox.Items.Add("Autom\u00e1tico (Recomendado)");
            passesComboBox.Items.Add("1 pasada (R\u00e1pida, sin \u00edndices)");
            passesComboBox.Items.Add("2 pasadas fijas");
            passesComboBox.SelectedIndex = 0;

            string passesTip = "LaTeX compila 2 veces para armar bien \u00edndices y referencias cruzadas.";
            toolTip.SetToolTip(passesLabel, passesTip);
            toolTip.SetToolTip(passesComboBox, passesTip);

            openPdfCheckBox = new CheckBox();
            openPdfCheckBox.Text = "Abrir PDF al terminar";
            openPdfCheckBox.Location = new Point(342, 162);
            openPdfCheckBox.Size = new Size(180, 24);
            openPdfCheckBox.Checked = true;

            // Botones de accion.
            compileButton = new Button();
            compileButton.Text = "Compilar PDF";
            compileButton.Location = new Point(18, 198);
            compileButton.Size = new Size(160, 36);
            compileButton.BackColor = ColorTranslator.FromHtml("#1B365D");
            compileButton.ForeColor = Color.White;
            compileButton.FlatStyle = FlatStyle.Flat;
            compileButton.FlatAppearance.BorderSize = 0;
            compileButton.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            compileButton.Cursor = Cursors.Hand;
            compileButton.Click += new EventHandler(OnCompileClick);

            openPdfButton = new Button();
            openPdfButton.Text = "Abrir PDF";
            openPdfButton.Location = new Point(190, 198);
            openPdfButton.Size = new Size(120, 36);
            openPdfButton.Enabled = false;
            openPdfButton.FlatStyle = FlatStyle.System;
            openPdfButton.Click += new EventHandler(OnOpenPdfClick);

            openFolderButton = new Button();
            openFolderButton.Text = "Abrir carpeta";
            openFolderButton.Location = new Point(322, 198);
            openFolderButton.Size = new Size(126, 36);
            openFolderButton.Enabled = false;
            openFolderButton.FlatStyle = FlatStyle.System;
            openFolderButton.Click += new EventHandler(OnOpenFolderClick);

            // Barra de progreso y etiqueta de estado.
            progressBar = new ProgressBar();
            progressBar.Location = new Point(18, 246);
            progressBar.Size = new Size(604, 10);
            progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.MarqueeAnimationSpeed = 25;
            progressBar.Visible = false;

            statusLabel = new Label();
            statusLabel.Text = "Listo. Solt\u00e1 un .zip de Overleaf o un .tex en la ventanita de arriba.";
            statusLabel.Location = new Point(18, 262);
            statusLabel.Size = new Size(604, 22);
            statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            statusLabel.ForeColor = ColorTranslator.FromHtml("#4A5568");
            statusLabel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            // Registro de salida de compilacion.
            logTextBox = new TextBox();
            logTextBox.Location = new Point(18, 290);
            logTextBox.Size = new Size(604, 214);
            logTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            logTextBox.Multiline = true;
            logTextBox.ReadOnly = true;
            logTextBox.ScrollBars = ScrollBars.Vertical;
            logTextBox.Font = new Font("Consolas", 9f);
            logTextBox.BackColor = ColorTranslator.FromHtml("#F8FAFC");

            this.Controls.Add(dropPanel);
            this.Controls.Add(passesLabel);
            this.Controls.Add(passesComboBox);
            this.Controls.Add(openPdfCheckBox);
            this.Controls.Add(compileButton);
            this.Controls.Add(openPdfButton);
            this.Controls.Add(openFolderButton);
            this.Controls.Add(progressBar);
            this.Controls.Add(statusLabel);
            this.Controls.Add(logTextBox);
        }

        private void LoadInitialFile(string initialPath)
        {
            if (!string.IsNullOrEmpty(initialPath) && File.Exists(initialPath))
            {
                SetInputFile(initialPath);
                return;
            }

            string localMain = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "main.tex");
            if (File.Exists(localMain))
            {
                SetInputFile(localMain);
            }
        }

        private void SetInputFile(string filePath)
        {
            selectedInputPath = Path.GetFullPath(filePath);
            string fileName = Path.GetFileName(selectedInputPath);
            fileBadgeLabel.Text = "Archivo listo: " + fileName;
            fileBadgeLabel.ForeColor = ColorTranslator.FromHtml("#1E7E34");
            toolTip.SetToolTip(dropPanel, selectedInputPath);
            toolTip.SetToolTip(fileBadgeLabel, selectedInputPath);

            lastOutputFolder = Path.GetDirectoryName(selectedInputPath);
            openFolderButton.Enabled = Directory.Exists(lastOutputFolder);

            string candidatePdf = Path.ChangeExtension(selectedInputPath, ".pdf");
            if (selectedInputPath.EndsWith(".tex", StringComparison.OrdinalIgnoreCase) && File.Exists(candidatePdf))
            {
                lastOutputPdfPath = candidatePdf;
                openPdfButton.Enabled = true;
            }
            else
            {
                lastOutputPdfPath = null;
                openPdfButton.Enabled = false;
            }

            SetStatus("Archivo listo para compilar: " + fileName, ColorTranslator.FromHtml("#4A5568"));
        }

        private void OnDragEnter(object sender, DragEventArgs e)
        {
            if (!isCompiling && e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
                dropPanel.IsDragHover = true;
            }
        }

        private void OnDragLeave(object sender, EventArgs e)
        {
            Point clientPos = dropPanel.PointToClient(Cursor.Position);
            if (!dropPanel.ClientRectangle.Contains(clientPos))
            {
                dropPanel.IsDragHover = false;
            }
        }

        private void OnDragDrop(object sender, DragEventArgs e)
        {
            dropPanel.IsDragHover = false;
            if (isCompiling || e.Data == null)
            {
                return;
            }

            string[] files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files != null && files.Length > 0 && File.Exists(files[0]))
            {
                string ext = Path.GetExtension(files[0]).ToLowerInvariant();
                if (ext == ".zip" || ext == ".tex")
                {
                    SetInputFile(files[0]);
                }
                else
                {
                    SetStatus("Formato no soportado. Us\u00e1 un .zip o un .tex.", Color.Firebrick);
                }
            }
        }

        private void OnBrowseClick(object sender, EventArgs e)
        {
            if (isCompiling)
            {
                return;
            }

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Proyecto LaTeX (*.zip;*.tex)|*.zip;*.tex|Todos los archivos (*.*)|*.*";
                dialog.Title = "Seleccionar archivo .zip o .tex";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    SetInputFile(dialog.FileName);
                }
            }
        }

        private void OnCompileClick(object sender, EventArgs e)
        {
            if (isCompiling)
            {
                return;
            }

            if (string.IsNullOrEmpty(selectedInputPath) || !File.Exists(selectedInputPath))
            {
                SetStatus("Primero seleccion\u00e1 o solt\u00e1 un archivo .zip o .tex v\u00e1lido.", Color.Firebrick);
                return;
            }

            SetupChoice setupChoice = SetupChoice.None;
            if (string.IsNullOrEmpty(FindPdflatex()))
            {
                using (EngineSetupDialog dlg = new EngineSetupDialog(this.Icon))
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK || dlg.Choice == SetupChoice.None)
                    {
                        SetStatus("Compilaci\u00f3n cancelada: falta configurar un motor LaTeX.", ColorTranslator.FromHtml("#4A5568"));
                        return;
                    }
                    setupChoice = dlg.Choice;
                }
            }

            int modeIndex = passesComboBox.SelectedIndex;
            bool autoMode = (modeIndex == 0);
            int passes = (modeIndex == 1) ? 1 : 2;
            bool openAfter = openPdfCheckBox.Checked;
            string input = selectedInputPath;

            isCompiling = true;
            compileButton.Enabled = false;
            passesComboBox.Enabled = false;
            openPdfButton.Enabled = false;
            progressBar.Visible = true;
            logTextBox.Clear();
            SetStatus("Compilando...", ColorTranslator.FromHtml("#2B6CB0"));

            ThreadPool.QueueUserWorkItem(delegate(object state)
            {
                RunCompilation(input, passes, autoMode, openAfter, setupChoice);
            });
        }

        private void OnOpenPdfClick(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lastOutputPdfPath) && File.Exists(lastOutputPdfPath))
            {
                Process.Start(new ProcessStartInfo(lastOutputPdfPath) { UseShellExecute = true });
            }
        }

        private void OnOpenFolderClick(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lastOutputFolder) && Directory.Exists(lastOutputFolder))
            {
                Process.Start(new ProcessStartInfo("explorer.exe", "\"" + lastOutputFolder + "\""));
            }
        }

        private void RunCompilation(string inputPath, int passes, bool autoMode, bool openAfter, SetupChoice setupChoice)
        {
            try
            {
                string pdflatexPath = FindPdflatex();
                if (string.IsNullOrEmpty(pdflatexPath))
                {
                    if (setupChoice == SetupChoice.TinyTeX)
                    {
                        if (!DownloadTinyTeXPortable())
                        {
                            FinishCompilation(false, "Error al descargar TinyTeX portable.", null, Path.GetDirectoryName(inputPath), false);
                            return;
                        }
                    }
                    else if (setupChoice == SetupChoice.MiKTeX)
                    {
                        if (!InstallMiKTeXViaWinget())
                        {
                            FinishCompilation(false, "Error al instalar MiKTeX con winget.", null, Path.GetDirectoryName(inputPath), false);
                            return;
                        }
                    }

                    pdflatexPath = FindPdflatex();
                }

                if (string.IsNullOrEmpty(pdflatexPath))
                {
                    AppendLog("ERROR: No se encontr\u00f3 pdflatex.exe tras la configuraci\u00f3n.");
                    FinishCompilation(false, "Error: pdflatex.exe no encontrado.", null, Path.GetDirectoryName(inputPath), false);
                    return;
                }

                AppendLog("Usando compilador: " + pdflatexPath);

                string workDir;
                string mainTexRelative;

                if (inputPath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                {
                    string baseName = Path.GetFileNameWithoutExtension(inputPath);
                    workDir = Path.Combine(Path.GetDirectoryName(inputPath), baseName + "_compilado");

                    AppendLog("Extrayendo ZIP en: " + workDir);
                    if (Directory.Exists(workDir))
                    {
                        Directory.Delete(workDir, true);
                    }
                    Directory.CreateDirectory(workDir);
                    ZipFile.ExtractToDirectory(inputPath, workDir);

                    mainTexRelative = FindMainTexFile(workDir);
                    if (string.IsNullOrEmpty(mainTexRelative))
                    {
                        AppendLog("ERROR: No se encontr\u00f3 ning\u00fan archivo .tex principal dentro del ZIP.");
                        FinishCompilation(false, "Error: no se encontr\u00f3 .tex principal en el ZIP.", null, workDir, false);
                        return;
                    }
                }
                else
                {
                    workDir = Path.GetDirectoryName(inputPath);
                    mainTexRelative = Path.GetFileName(inputPath);
                }

                // Ajustar subcarpeta de trabajo si el archivo principal esta anidado.
                string fullTexPath = Path.Combine(workDir, mainTexRelative);
                string texDir = Path.GetDirectoryName(fullTexPath);
                string texFileName = Path.GetFileName(fullTexPath);
                string logPath = Path.ChangeExtension(fullTexPath, ".log");
                AppendLog("Archivo principal: " + fullTexPath);

                for (int pass = 1; pass <= passes; pass++)
                {
                    int exitCode = RunPassWithPackageRecovery(pdflatexPath, texDir, texFileName, logPath, pass, passes);
                    if (exitCode != 0)
                    {
                        AppendLog(string.Format("La pasada {0} finaliz\u00f3 con c\u00f3digo de error {1}.", pass, exitCode));
                        FinishCompilation(false, string.Format("Error en pasada {0} (c\u00f3digo {1}). Revis\u00e1 el log.", pass, exitCode), null, texDir, false);
                        return;
                    }
                }

                if (autoMode && NeedsAnotherPass(logPath))
                {
                    int exitCode3 = RunPassWithPackageRecovery(pdflatexPath, texDir, texFileName, logPath, 3, 3);
                    if (exitCode3 != 0)
                    {
                        AppendLog(string.Format("La pasada 3 finaliz\u00f3 con c\u00f3digo de error {0}.", exitCode3));
                        FinishCompilation(false, string.Format("Error en pasada 3 (c\u00f3digo {0}). Revis\u00e1 el log.", exitCode3), null, texDir, false);
                        return;
                    }
                }

                string pdfPath = Path.ChangeExtension(fullTexPath, ".pdf");
                if (!File.Exists(pdfPath))
                {
                    AppendLog("ERROR: pdflatex termin\u00f3 sin generar el archivo PDF.");
                    FinishCompilation(false, "Error: no se gener\u00f3 el PDF.", null, texDir, false);
                    return;
                }

                string summary = ExtractPdfSummary(logPath, pdfPath);
                AppendLog("");
                AppendLog("COMPILACI\u00d3N EXITOSA: " + summary);
                FinishCompilation(true, "Listo: " + summary, pdfPath, texDir, openAfter);
            }
            catch (Exception ex)
            {
                AppendLog("EXCEPCI\u00d3N: " + ex.Message);
                FinishCompilation(false, "Error inesperado: " + ex.Message, null, Path.GetDirectoryName(inputPath), false);
            }
        }

        private int RunPassWithPackageRecovery(string pdflatexPath, string texDir, string texFileName, string logPath, int pass, int totalPasses)
        {
            for (int attempt = 0; attempt < 5; attempt++)
            {
                AppendLog("");
                AppendLog(string.Format("=== Pasada {0} de {1} ===", pass, totalPasses));
                UpdateStatusAsync(string.Format("Compilando (pasada {0} de {1})...", pass, totalPasses), ColorTranslator.FromHtml("#2B6CB0"));

                int exitCode = ExecutePdflatex(pdflatexPath, texDir, texFileName);
                if (exitCode == 0)
                {
                    return 0;
                }

                if (!TryInstallMissingPackageWithTlmgr(pdflatexPath, logPath))
                {
                    return exitCode;
                }
            }

            return 1;
        }

        private bool TryInstallMissingPackageWithTlmgr(string pdflatexPath, string logPath)
        {
            string binDir = Path.GetDirectoryName(pdflatexPath);
            string tlmgrPath = Path.Combine(binDir, "tlmgr.bat");
            if (!File.Exists(tlmgrPath) || !File.Exists(logPath))
            {
                return false;
            }

            string logContent = File.ReadAllText(logPath);
            Match m = Regex.Match(logContent, @"File [`']([^'\r\n]+)' not found");
            if (!m.Success)
            {
                return false;
            }

            string missingFile = m.Groups[1].Value.Trim();
            string pkgName = Path.GetFileNameWithoutExtension(missingFile);
            if (string.IsNullOrEmpty(pkgName))
            {
                return false;
            }

            AppendLog("Paquete faltante detectado (" + missingFile + "). Instalando con tlmgr: " + pkgName);
            UpdateStatusAsync("Instalando paquete LaTeX: " + pkgName + "...", ColorTranslator.FromHtml("#2B6CB0"));

            int code = RunSimpleCommand("cmd.exe", string.Format("/c \"\"{0}\" install {1}\"", tlmgrPath, pkgName), binDir);
            return code == 0;
        }

        private bool DownloadTinyTeXPortable()
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string zipPath = Path.Combine(appDir, "tex_download.zip");
            string texDir = Path.Combine(appDir, "tex");

            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                AppendLog("Descargando TinyTeX portable desde: " + TinyTexUrl);
                UpdateStatusAsync("Descargando TinyTeX portable (0%)...", ColorTranslator.FromHtml("#2B6CB0"));

                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(TinyTexUrl);
                req.UserAgent = "CompiLATEX";
                req.AllowAutoRedirect = true;

                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (Stream src = resp.GetResponseStream())
                using (FileStream dst = new FileStream(zipPath, FileMode.Create, FileAccess.Write))
                {
                    long total = resp.ContentLength;
                    byte[] buffer = new byte[65536];
                    long readTotal = 0;
                    int lastPercent = -1;
                    int read;

                    while ((read = src.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        dst.Write(buffer, 0, read);
                        readTotal += read;

                        if (total > 0)
                        {
                            int pct = (int)((readTotal * 100L) / total);
                            if (pct != lastPercent && (pct % 2 == 0 || pct == 100))
                            {
                                lastPercent = pct;
                                double mbDone = readTotal / (1024.0 * 1024.0);
                                double mbTotal = total / (1024.0 * 1024.0);
                                UpdateStatusAsync(string.Format("Descargando TinyTeX portable ({0}% - {1:0.0}/{2:0.0} MB)...", pct, mbDone, mbTotal), ColorTranslator.FromHtml("#2B6CB0"));
                            }
                        }
                    }
                }

                AppendLog("Extrayendo TinyTeX portable en: " + texDir);
                UpdateStatusAsync("Extrayendo TinyTeX portable...", ColorTranslator.FromHtml("#2B6CB0"));

                if (Directory.Exists(texDir))
                {
                    Directory.Delete(texDir, true);
                }
                Directory.CreateDirectory(texDir);
                ZipFile.ExtractToDirectory(zipPath, texDir);

                if (File.Exists(zipPath))
                {
                    File.Delete(zipPath);
                }

                AppendLog("TinyTeX portable listo.");
                return true;
            }
            catch (Exception ex)
            {
                AppendLog("ERROR al descargar TinyTeX: " + ex.Message);
                if (File.Exists(zipPath))
                {
                    try { File.Delete(zipPath); } catch { }
                }
                return false;
            }
        }

        private bool InstallMiKTeXViaWinget()
        {
            AppendLog("Instalando MiKTeX con winget...");
            UpdateStatusAsync("Instalando MiKTeX (puede demorar 2-3 minutos)...", ColorTranslator.FromHtml("#2B6CB0"));

            int installCode = RunSimpleCommand(
                "winget",
                "install --id MiKTeX.MiKTeX --exact --silent --accept-package-agreements --accept-source-agreements",
                AppDomain.CurrentDomain.BaseDirectory);

            if (installCode != 0)
            {
                AppendLog("ERROR: winget finaliz\u00f3 con c\u00f3digo " + installCode);
                return false;
            }

            string pdflatexPath = FindPdflatex();
            if (string.IsNullOrEmpty(pdflatexPath))
            {
                AppendLog("ERROR: No se encontr\u00f3 pdflatex.exe luego de instalar MiKTeX.");
                return false;
            }

            string binDir = Path.GetDirectoryName(pdflatexPath);
            AppendLog("Configurando auto-instalaci\u00f3n de paquetes en MiKTeX...");
            UpdateStatusAsync("Configurando base de paquetes de MiKTeX...", ColorTranslator.FromHtml("#2B6CB0"));

            RunSimpleCommand(Path.Combine(binDir, "initexmf.exe"), "--set-config-value [MPM]AutoInstall=1", binDir);
            string miktexExe = Path.Combine(binDir, "miktex.exe");
            if (File.Exists(miktexExe))
            {
                RunSimpleCommand(miktexExe, "packages update-package-database", binDir);
            }
            RunSimpleCommand(Path.Combine(binDir, "initexmf.exe"), "--update-fndb", binDir);
            return true;
        }

        private int RunSimpleCommand(string fileName, string arguments, string workDir)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = fileName;
            psi.Arguments = arguments;
            psi.WorkingDirectory = workDir;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;

            using (Process proc = new Process())
            {
                proc.StartInfo = psi;
                proc.OutputDataReceived += new DataReceivedEventHandler(delegate(object s, DataReceivedEventArgs ev)
                {
                    if (!string.IsNullOrEmpty(ev.Data))
                    {
                        AppendLog(ev.Data);
                    }
                });
                proc.ErrorDataReceived += new DataReceivedEventHandler(delegate(object s, DataReceivedEventArgs ev)
                {
                    if (!string.IsNullOrEmpty(ev.Data))
                    {
                        AppendLog(ev.Data);
                    }
                });

                proc.Start();
                proc.BeginOutputReadLine();
                proc.BeginErrorReadLine();
                proc.WaitForExit();
                return proc.ExitCode;
            }
        }

        private bool NeedsAnotherPass(string logPath)
        {
            if (!File.Exists(logPath))
            {
                return false;
            }

            string logText = File.ReadAllText(logPath);
            return logText.IndexOf("Rerun to get", StringComparison.Ordinal) >= 0
                || logText.IndexOf("Label(s) may have changed", StringComparison.Ordinal) >= 0;
        }

        private string FindPdflatex()
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string localTexDir = Path.Combine(appDir, "tex");
            string[] portableCandidates = new string[]
            {
                Path.Combine(localTexDir, @"TinyTeX\bin\windows\pdflatex.exe"),
                Path.Combine(localTexDir, @"TinyTeX\bin\win32\pdflatex.exe"),
                Path.Combine(localTexDir, @"bin\windows\pdflatex.exe"),
                Path.Combine(localTexDir, @"bin\win32\pdflatex.exe")
            };

            for (int i = 0; i < portableCandidates.Length; i++)
            {
                if (File.Exists(portableCandidates[i]))
                {
                    return portableCandidates[i];
                }
            }

            if (Directory.Exists(localTexDir))
            {
                string[] foundPortable = Directory.GetFiles(localTexDir, "pdflatex.exe", SearchOption.AllDirectories);
                if (foundPortable.Length > 0)
                {
                    return foundPortable[0];
                }
            }

            string pathEnv = Environment.GetEnvironmentVariable("PATH") ?? "";
            string[] pathDirs = pathEnv.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < pathDirs.Length; i++)
            {
                string candidate = Path.Combine(pathDirs[i].Trim(), "pdflatex.exe");
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string[] knownPaths = new string[]
            {
                Path.Combine(localAppData, @"Programs\MiKTeX\miktex\bin\x64\pdflatex.exe"),
                @"C:\Program Files\MiKTeX\miktex\bin\x64\pdflatex.exe",
                @"C:\Program Files (x86)\MiKTeX\miktex\bin\x64\pdflatex.exe",
                Path.Combine(appData, @"TinyTeX\bin\windows\pdflatex.exe")
            };

            for (int i = 0; i < knownPaths.Length; i++)
            {
                if (File.Exists(knownPaths[i]))
                {
                    return knownPaths[i];
                }
            }

            return null;
        }

        private string FindMainTexFile(string rootDir)
        {
            string rootMain = Path.Combine(rootDir, "main.tex");
            if (File.Exists(rootMain))
            {
                return "main.tex";
            }

            string[] texFiles = Directory.GetFiles(rootDir, "*.tex", SearchOption.AllDirectories);
            for (int i = 0; i < texFiles.Length; i++)
            {
                if (string.Equals(Path.GetFileName(texFiles[i]), "main.tex", StringComparison.OrdinalIgnoreCase))
                {
                    return texFiles[i].Substring(rootDir.Length).TrimStart('\\', '/');
                }
            }

            for (int i = 0; i < texFiles.Length; i++)
            {
                string content = File.ReadAllText(texFiles[i]);
                if (content.IndexOf("\\documentclass", StringComparison.Ordinal) >= 0)
                {
                    return texFiles[i].Substring(rootDir.Length).TrimStart('\\', '/');
                }
            }

            return null;
        }

        private int ExecutePdflatex(string pdflatexPath, string workDir, string texFileName)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = pdflatexPath;
            psi.Arguments = string.Format("-interaction=nonstopmode -file-line-error \"{0}\"", texFileName);
            psi.WorkingDirectory = workDir;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;

            string binDir = Path.GetDirectoryName(pdflatexPath);
            string currentPath = psi.EnvironmentVariables["PATH"] ?? "";
            psi.EnvironmentVariables["PATH"] = binDir + ";" + currentPath;

            using (Process proc = new Process())
            {
                proc.StartInfo = psi;
                proc.OutputDataReceived += new DataReceivedEventHandler(delegate(object s, DataReceivedEventArgs ev)
                {
                    if (!string.IsNullOrEmpty(ev.Data))
                    {
                        if (ev.Data.StartsWith("!") || Regex.IsMatch(ev.Data, @":\d+:") || ev.Data.StartsWith("Output written"))
                        {
                            AppendLog(ev.Data);
                        }
                    }
                });
                proc.ErrorDataReceived += new DataReceivedEventHandler(delegate(object s, DataReceivedEventArgs ev)
                {
                    if (!string.IsNullOrEmpty(ev.Data))
                    {
                        AppendLog("[stderr] " + ev.Data);
                    }
                });

                proc.Start();
                proc.BeginOutputReadLine();
                proc.BeginErrorReadLine();
                proc.WaitForExit();
                return proc.ExitCode;
            }
        }

        private string ExtractPdfSummary(string logPath, string pdfPath)
        {
            FileInfo info = new FileInfo(pdfPath);
            double mb = info.Length / (1024.0 * 1024.0);
            string pagesText = "";

            if (File.Exists(logPath))
            {
                string[] lines = File.ReadAllLines(logPath);
                for (int i = lines.Length - 1; i >= 0; i--)
                {
                    Match m = Regex.Match(lines[i], @"Output written on .*?\((\d+)\s+pages?");
                    if (m.Success)
                    {
                        pagesText = m.Groups[1].Value + " p\u00e1ginas, ";
                        break;
                    }
                }
            }

            return string.Format("{0} ({1}{2:0.00} MB)", Path.GetFileName(pdfPath), pagesText, mb);
        }

        private void AppendLog(string text)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<string>(AppendLog), text);
                return;
            }

            logTextBox.AppendText(text + Environment.NewLine);
        }

        private void UpdateStatusAsync(string text, Color color)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<string, Color>(UpdateStatusAsync), text, color);
                return;
            }

            SetStatus(text, color);
        }

        private void SetStatus(string text, Color color)
        {
            statusLabel.Text = text;
            statusLabel.ForeColor = color;
        }

        private void FinishCompilation(bool success, string message, string pdfPath, string folderPath, bool openAfter)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<bool, string, string, string, bool>(FinishCompilation), success, message, pdfPath, folderPath, openAfter);
                return;
            }

            isCompiling = false;
            progressBar.Visible = false;
            compileButton.Enabled = true;
            passesComboBox.Enabled = true;

            lastOutputFolder = folderPath;
            openFolderButton.Enabled = !string.IsNullOrEmpty(folderPath) && Directory.Exists(folderPath);

            if (success && !string.IsNullOrEmpty(pdfPath) && File.Exists(pdfPath))
            {
                lastOutputPdfPath = pdfPath;
                openPdfButton.Enabled = true;
                SetStatus(message, ColorTranslator.FromHtml("#1E7E34"));

                if (openAfter)
                {
                    Process.Start(new ProcessStartInfo(pdfPath) { UseShellExecute = true });
                }
            }
            else
            {
                SetStatus(message, Color.Firebrick);
            }
        }

        [STAThread]
        public static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string initial = (args != null && args.Length > 0) ? args[0] : null;
            Application.Run(new MainForm(initial));
        }
    }
}
