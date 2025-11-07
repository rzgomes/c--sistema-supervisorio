namespace MiniSupervisor
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea9 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend9 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series9 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.conectarButton = new System.Windows.Forms.Button();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.serialPortasComboBox = new System.Windows.Forms.ComboBox();
            this.leituraAtualLabel = new System.Windows.Forms.Label();
            this.statusLedLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.setPointNumeric = new System.Windows.Forms.NumericUpDown();
            this.controleGroupBox = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.statusGroupBox = new System.Windows.Forms.GroupBox();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.graficoTempoReal = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.setPointNumeric)).BeginInit();
            this.controleGroupBox.SuspendLayout();
            this.statusGroupBox.SuspendLayout();
            this.flowLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.graficoTempoReal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // conectarButton
            // 
            this.conectarButton.Location = new System.Drawing.Point(31, 107);
            this.conectarButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.conectarButton.Name = "conectarButton";
            this.conectarButton.Size = new System.Drawing.Size(112, 36);
            this.conectarButton.TabIndex = 0;
            this.conectarButton.Text = "Conectar";
            this.conectarButton.UseVisualStyleBackColor = true;
            this.conectarButton.Click += new System.EventHandler(this.conectarButton_Click);
            // 
            // serialPort1
            // 
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            // 
            // serialPortasComboBox
            // 
            this.serialPortasComboBox.FormattingEnabled = true;
            this.serialPortasComboBox.Location = new System.Drawing.Point(31, 64);
            this.serialPortasComboBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.serialPortasComboBox.Name = "serialPortasComboBox";
            this.serialPortasComboBox.Size = new System.Drawing.Size(180, 33);
            this.serialPortasComboBox.TabIndex = 1;
            // 
            // leituraAtualLabel
            // 
            this.leituraAtualLabel.AutoSize = true;
            this.leituraAtualLabel.Location = new System.Drawing.Point(4, 0);
            this.leituraAtualLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.leituraAtualLabel.Name = "leituraAtualLabel";
            this.leituraAtualLabel.Size = new System.Drawing.Size(93, 25);
            this.leituraAtualLabel.TabIndex = 3;
            this.leituraAtualLabel.Text = "Leitura: 0";
            // 
            // statusLedLabel
            // 
            this.statusLedLabel.AutoSize = true;
            this.statusLedLabel.Location = new System.Drawing.Point(105, 0);
            this.statusLedLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.statusLedLabel.Name = "statusLedLabel";
            this.statusLedLabel.Size = new System.Drawing.Size(177, 25);
            this.statusLedLabel.TabIndex = 4;
            this.statusLedLabel.Text = "LED: DESLIGADO";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(271, 34);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "Set Point:";
            // 
            // setPointNumeric
            // 
            this.setPointNumeric.Location = new System.Drawing.Point(276, 64);
            this.setPointNumeric.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.setPointNumeric.Name = "setPointNumeric";
            this.setPointNumeric.Size = new System.Drawing.Size(180, 30);
            this.setPointNumeric.TabIndex = 6;
            // 
            // controleGroupBox
            // 
            this.controleGroupBox.AutoSize = true;
            this.controleGroupBox.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.controleGroupBox.Controls.Add(this.pictureBox1);
            this.controleGroupBox.Controls.Add(this.label3);
            this.controleGroupBox.Controls.Add(this.label2);
            this.controleGroupBox.Controls.Add(this.setPointNumeric);
            this.controleGroupBox.Controls.Add(this.flowLayoutPanel1);
            this.controleGroupBox.Controls.Add(this.label1);
            this.controleGroupBox.Controls.Add(this.serialPortasComboBox);
            this.controleGroupBox.Controls.Add(this.conectarButton);
            this.controleGroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.controleGroupBox.Location = new System.Drawing.Point(0, 0);
            this.controleGroupBox.Name = "controleGroupBox";
            this.controleGroupBox.Size = new System.Drawing.Size(705, 174);
            this.controleGroupBox.TabIndex = 9;
            this.controleGroupBox.TabStop = false;
            this.controleGroupBox.Text = "Controle e Conexão";
            this.controleGroupBox.Enter += new System.EventHandler(this.controleGroupBox_Enter_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Porta COM:";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoSize = true;
            this.flowLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 26);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(699, 0);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // statusGroupBox
            // 
            this.statusGroupBox.AutoSize = true;
            this.statusGroupBox.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.statusGroupBox.Controls.Add(this.flowLayoutPanel2);
            this.statusGroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.statusGroupBox.Location = new System.Drawing.Point(0, 174);
            this.statusGroupBox.Name = "statusGroupBox";
            this.statusGroupBox.Size = new System.Drawing.Size(705, 69);
            this.statusGroupBox.TabIndex = 10;
            this.statusGroupBox.TabStop = false;
            this.statusGroupBox.Text = "Status em Tempo Real";
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLayoutPanel2.Controls.Add(this.leituraAtualLabel);
            this.flowLayoutPanel2.Controls.Add(this.statusLedLabel);
            this.flowLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(3, 26);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(699, 40);
            this.flowLayoutPanel2.TabIndex = 0;
            // 
            // graficoTempoReal
            // 
            chartArea9.CursorY.SelectionEnd = 1000D;
            chartArea9.CursorY.SelectionStart = 0D;
            chartArea9.Name = "ChartArea1";
            this.graficoTempoReal.ChartAreas.Add(chartArea9);
            legend9.BorderWidth = 10;
            legend9.Name = "Legend1";
            this.graficoTempoReal.Legends.Add(legend9);
            this.graficoTempoReal.Location = new System.Drawing.Point(12, 265);
            this.graficoTempoReal.Name = "graficoTempoReal";
            this.graficoTempoReal.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            series9.ChartArea = "ChartArea1";
            series9.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series9.Legend = "Legend1";
            series9.Name = "Series1";
            this.graficoTempoReal.Series.Add(series9);
            this.graficoTempoReal.Size = new System.Drawing.Size(681, 255);
            this.graficoTempoReal.TabIndex = 11;
            this.graficoTempoReal.Text = "graficoTempoReal";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(490, 58);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 39);
            this.label3.TabIndex = 7;
            this.label3.Text = "LED";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::MiniSupervisor.Properties.Resources.led_light;
            this.pictureBox1.Location = new System.Drawing.Point(564, 58);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(43, 39);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(705, 532);
            this.Controls.Add(this.graficoTempoReal);
            this.Controls.Add(this.statusGroupBox);
            this.Controls.Add(this.controleGroupBox);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sensor de Luminosidade";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.setPointNumeric)).EndInit();
            this.controleGroupBox.ResumeLayout(false);
            this.controleGroupBox.PerformLayout();
            this.statusGroupBox.ResumeLayout(false);
            this.flowLayoutPanel2.ResumeLayout(false);
            this.flowLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.graficoTempoReal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button conectarButton;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.ComboBox serialPortasComboBox;
        private System.Windows.Forms.Label leituraAtualLabel;
        private System.Windows.Forms.Label statusLedLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown setPointNumeric;
        private System.Windows.Forms.GroupBox controleGroupBox;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox statusGroupBox;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.DataVisualization.Charting.Chart graficoTempoReal;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

