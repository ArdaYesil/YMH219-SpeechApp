namespace SpeechApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblStatus = new Label();
        grpTts = new GroupBox();
        lblTtsText = new Label();
        rtbTtsText = new RichTextBox();
        lblVoice = new Label();
        cmbVoice = new ComboBox();
        lblRate = new Label();
        trkRate = new TrackBar();
        btnSpeak = new Button();
        btnPause = new Button();
        btnStopSpeak = new Button();
        btnTtsClear = new Button();
        lblTtsInfo = new Label();
        grpStt = new GroupBox();
        lblModel = new Label();
        btnModel = new Button();
        btnListen = new Button();
        btnStopListen = new Button();
        pbLevel = new ProgressBar();
        lblPartial = new Label();
        txtSttResult = new TextBox();
        lblHistory = new Label();
        lstResults = new ListBox();
        btnSttClear = new Button();
        btnSttSave = new Button();
        grpTts.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
        grpStt.SuspendLayout();
        SuspendLayout();
        //
        // lblStatus
        //
        lblStatus.BackColor = Color.DimGray;
        lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblStatus.ForeColor = Color.White;
        lblStatus.Location = new Point(12, 10);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(956, 38);
        lblStatus.Text = "● Hazır";
        lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        //
        // grpTts
        //
        grpTts.Controls.Add(lblTtsText);
        grpTts.Controls.Add(rtbTtsText);
        grpTts.Controls.Add(lblVoice);
        grpTts.Controls.Add(cmbVoice);
        grpTts.Controls.Add(lblRate);
        grpTts.Controls.Add(trkRate);
        grpTts.Controls.Add(btnSpeak);
        grpTts.Controls.Add(btnPause);
        grpTts.Controls.Add(btnStopSpeak);
        grpTts.Controls.Add(btnTtsClear);
        grpTts.Controls.Add(lblTtsInfo);
        grpTts.Font = new Font("Segoe UI", 9F);
        grpTts.Location = new Point(12, 58);
        grpTts.Name = "grpTts";
        grpTts.Size = new Size(470, 482);
        grpTts.Text = "Text-to-Speech  (metni sesli oku)";
        //
        // lblTtsText
        //
        lblTtsText.AutoSize = true;
        lblTtsText.Location = new Point(12, 24);
        lblTtsText.Name = "lblTtsText";
        lblTtsText.Text = "Okunacak metin:";
        //
        // rtbTtsText
        //
        rtbTtsText.Font = new Font("Segoe UI", 10.5F);
        rtbTtsText.Location = new Point(12, 44);
        rtbTtsText.Name = "rtbTtsText";
        rtbTtsText.Size = new Size(446, 236);
        rtbTtsText.Text = "";
        //
        // lblVoice
        //
        lblVoice.AutoSize = true;
        lblVoice.Location = new Point(12, 296);
        lblVoice.Name = "lblVoice";
        lblVoice.Text = "Ses:";
        //
        // cmbVoice
        //
        cmbVoice.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbVoice.Location = new Point(90, 292);
        cmbVoice.Name = "cmbVoice";
        cmbVoice.Size = new Size(368, 23);
        //
        // lblRate
        //
        lblRate.AutoSize = true;
        lblRate.Location = new Point(12, 334);
        lblRate.Name = "lblRate";
        lblRate.Text = "Hız: 1.0x";
        //
        // trkRate
        //
        trkRate.LargeChange = 2;
        trkRate.Location = new Point(84, 326);
        trkRate.Maximum = 20;
        trkRate.Minimum = 5;
        trkRate.Name = "trkRate";
        trkRate.Size = new Size(374, 45);
        trkRate.TickFrequency = 5;
        trkRate.Value = 10;
        trkRate.ValueChanged += TrkRate_ValueChanged;
        //
        // btnSpeak
        //
        btnSpeak.BackColor = Color.FromArgb(46, 125, 50);
        btnSpeak.FlatStyle = FlatStyle.Flat;
        btnSpeak.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnSpeak.ForeColor = Color.White;
        btnSpeak.Location = new Point(12, 378);
        btnSpeak.Name = "btnSpeak";
        btnSpeak.Size = new Size(108, 38);
        btnSpeak.Text = "▶ Başlat";
        btnSpeak.UseVisualStyleBackColor = false;
        btnSpeak.Click += BtnSpeak_Click;
        //
        // btnPause
        //
        btnPause.BackColor = Color.FromArgb(245, 124, 0);
        btnPause.FlatStyle = FlatStyle.Flat;
        btnPause.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnPause.ForeColor = Color.White;
        btnPause.Location = new Point(126, 378);
        btnPause.Name = "btnPause";
        btnPause.Size = new Size(108, 38);
        btnPause.Text = "❚❚ Duraklat";
        btnPause.UseVisualStyleBackColor = false;
        btnPause.Click += BtnPause_Click;
        //
        // btnStopSpeak
        //
        btnStopSpeak.BackColor = Color.FromArgb(198, 40, 40);
        btnStopSpeak.FlatStyle = FlatStyle.Flat;
        btnStopSpeak.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnStopSpeak.ForeColor = Color.White;
        btnStopSpeak.Location = new Point(240, 378);
        btnStopSpeak.Name = "btnStopSpeak";
        btnStopSpeak.Size = new Size(108, 38);
        btnStopSpeak.Text = "■ Durdur";
        btnStopSpeak.UseVisualStyleBackColor = false;
        btnStopSpeak.Click += BtnStopSpeak_Click;
        //
        // btnTtsClear
        //
        btnTtsClear.Font = new Font("Segoe UI", 9.75F);
        btnTtsClear.Location = new Point(354, 378);
        btnTtsClear.Name = "btnTtsClear";
        btnTtsClear.Size = new Size(104, 38);
        btnTtsClear.Text = "Temizle";
        btnTtsClear.Click += BtnTtsClear_Click;
        //
        // lblTtsInfo
        //
        lblTtsInfo.ForeColor = Color.DimGray;
        lblTtsInfo.Location = new Point(12, 426);
        lblTtsInfo.Name = "lblTtsInfo";
        lblTtsInfo.Size = new Size(446, 46);
        lblTtsInfo.Text = "Windows konuşma sentezleyicisi kullanılır.";
        //
        // grpStt
        //
        grpStt.Controls.Add(lblModel);
        grpStt.Controls.Add(btnModel);
        grpStt.Controls.Add(btnListen);
        grpStt.Controls.Add(btnStopListen);
        grpStt.Controls.Add(pbLevel);
        grpStt.Controls.Add(lblPartial);
        grpStt.Controls.Add(txtSttResult);
        grpStt.Controls.Add(lblHistory);
        grpStt.Controls.Add(lstResults);
        grpStt.Controls.Add(btnSttClear);
        grpStt.Controls.Add(btnSttSave);
        grpStt.Font = new Font("Segoe UI", 9F);
        grpStt.Location = new Point(496, 58);
        grpStt.Name = "grpStt";
        grpStt.Size = new Size(472, 482);
        grpStt.Text = "Speech-to-Text  (konuşmayı yazıya çevir)";
        //
        // lblModel
        //
        lblModel.ForeColor = Color.DimGray;
        lblModel.Location = new Point(12, 22);
        lblModel.Name = "lblModel";
        lblModel.Size = new Size(330, 36);
        lblModel.Text = "Model: yükleniyor...";
        lblModel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // btnModel
        //
        btnModel.Location = new Point(348, 24);
        btnModel.Name = "btnModel";
        btnModel.Size = new Size(112, 30);
        btnModel.Text = "Model Seç...";
        btnModel.Click += BtnModel_Click;
        //
        // btnListen
        //
        btnListen.BackColor = Color.FromArgb(46, 125, 50);
        btnListen.FlatStyle = FlatStyle.Flat;
        btnListen.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnListen.ForeColor = Color.White;
        btnListen.Location = new Point(12, 64);
        btnListen.Name = "btnListen";
        btnListen.Size = new Size(150, 38);
        btnListen.Text = "● Dinlemeye Başla";
        btnListen.UseVisualStyleBackColor = false;
        btnListen.Click += BtnListen_Click;
        //
        // btnStopListen
        //
        btnStopListen.BackColor = Color.FromArgb(198, 40, 40);
        btnStopListen.FlatStyle = FlatStyle.Flat;
        btnStopListen.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnStopListen.ForeColor = Color.White;
        btnStopListen.Location = new Point(168, 64);
        btnStopListen.Name = "btnStopListen";
        btnStopListen.Size = new Size(108, 38);
        btnStopListen.Text = "■ Durdur";
        btnStopListen.UseVisualStyleBackColor = false;
        btnStopListen.Click += BtnStopListen_Click;
        //
        // pbLevel
        //
        pbLevel.Location = new Point(284, 73);
        pbLevel.Name = "pbLevel";
        pbLevel.Size = new Size(176, 20);
        //
        // lblPartial
        //
        lblPartial.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
        lblPartial.ForeColor = Color.SteelBlue;
        lblPartial.Location = new Point(12, 108);
        lblPartial.Name = "lblPartial";
        lblPartial.Size = new Size(448, 40);
        lblPartial.Text = "";
        //
        // txtSttResult
        //
        txtSttResult.Font = new Font("Segoe UI", 10.5F);
        txtSttResult.Location = new Point(12, 150);
        txtSttResult.Multiline = true;
        txtSttResult.Name = "txtSttResult";
        txtSttResult.ScrollBars = ScrollBars.Vertical;
        txtSttResult.Size = new Size(448, 150);
        //
        // lblHistory
        //
        lblHistory.AutoSize = true;
        lblHistory.Location = new Point(12, 306);
        lblHistory.Name = "lblHistory";
        lblHistory.Text = "Tanınan cümleler (zaman damgalı):";
        //
        // lstResults
        //
        lstResults.Font = new Font("Consolas", 9F);
        lstResults.HorizontalScrollbar = true;
        lstResults.IntegralHeight = false;
        lstResults.Location = new Point(12, 326);
        lstResults.Name = "lstResults";
        lstResults.Size = new Size(448, 100);
        //
        // btnSttClear
        //
        btnSttClear.Location = new Point(12, 436);
        btnSttClear.Name = "btnSttClear";
        btnSttClear.Size = new Size(120, 34);
        btnSttClear.Text = "Temizle";
        btnSttClear.Click += BtnSttClear_Click;
        //
        // btnSttSave
        //
        btnSttSave.Location = new Point(138, 436);
        btnSttSave.Name = "btnSttSave";
        btnSttSave.Size = new Size(150, 34);
        btnSttSave.Text = "Metni .txt Kaydet";
        btnSttSave.Click += BtnSttSave_Click;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 552);
        Controls.Add(lblStatus);
        Controls.Add(grpTts);
        Controls.Add(grpStt);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Speech-to-Text / Text-to-Speech";
        FormClosing += MainForm_FormClosing;
        Shown += MainForm_Shown;
        grpTts.ResumeLayout(false);
        grpTts.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
        grpStt.ResumeLayout(false);
        grpStt.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Label lblStatus;
    private GroupBox grpTts;
    private Label lblTtsText;
    private RichTextBox rtbTtsText;
    private Label lblVoice;
    private ComboBox cmbVoice;
    private Label lblRate;
    private TrackBar trkRate;
    private Button btnSpeak;
    private Button btnPause;
    private Button btnStopSpeak;
    private Button btnTtsClear;
    private Label lblTtsInfo;
    private GroupBox grpStt;
    private Label lblModel;
    private Button btnModel;
    private Button btnListen;
    private Button btnStopListen;
    private ProgressBar pbLevel;
    private Label lblPartial;
    private TextBox txtSttResult;
    private Label lblHistory;
    private ListBox lstResults;
    private Button btnSttClear;
    private Button btnSttSave;
}
