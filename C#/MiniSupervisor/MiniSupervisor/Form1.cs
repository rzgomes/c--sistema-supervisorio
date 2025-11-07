using System;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MiniSupervisor
{
    public partial class Form1 : Form
    {
        private string arquivoDeLog = "dados_ldr.csv";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] portasDisponiveis = SerialPort.GetPortNames();
            serialPortasComboBox.Items.AddRange(portasDisponiveis);
            if (serialPortasComboBox.Items.Count > 0)
            {
                serialPortasComboBox.SelectedIndex = 0;
            }

            ConfigurarGrafico();

            InicializarArquivoLog();
        }

        private void ConfigurarGrafico()
        {
            graficoTempoReal.Series.Clear();

            Series serieLDR = new Series("LDR");
            serieLDR.ChartType = SeriesChartType.Spline;
            serieLDR.BorderWidth = 4;
            serieLDR.Color = System.Drawing.Color.Red;

            graficoTempoReal.Series.Add(serieLDR);

            graficoTempoReal.ChartAreas[0].AxisY.Minimum = 0;
            graficoTempoReal.ChartAreas[0].AxisY.Maximum = 1024;
            graficoTempoReal.ChartAreas[0].AxisX.Enabled = AxisEnabled.False;

            graficoTempoReal.Titles.Add("Intensidade Luminosa");

            graficoTempoReal.Titles[0].Font = new Font("Arial", 14, FontStyle.Bold);
        }

        private void InicializarArquivoLog()
        {
            if (!File.Exists(arquivoDeLog))
            {
                try
                {
                    string cabecalho = "DataHora;ValorLido" + Environment.NewLine;
                    File.WriteAllText(arquivoDeLog, cabecalho);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao criar arquivo de log: " + ex.Message, "Erro de Arquivo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void conectarButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!serialPort1.IsOpen)
                {
                    serialPort1.PortName = serialPortasComboBox.Text;
                    serialPort1.BaudRate = 9600;

                    serialPort1.Open();

                    conectarButton.Text = "Desconectar";
                    serialPortasComboBox.Enabled = false;
                }
                else
                {
                    serialPort1.Close();

                    conectarButton.Text = "Conectar";
                    serialPortasComboBox.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar: " + ex.Message, "Erro Serial", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string linhaRecebida = serialPort1.ReadLine();

                int valorLDR = int.Parse(linhaRecebida);

                this.Invoke(new Action(() => {
                    ProcessarDados(valorLDR);
                }));

                int RefLDR = 750;

                if (RefLDR < valorLDR)
                {
                    label3.BackColor = Color.Gray;
                    

                }

                else
                {
                    label3.BackColor = Color.Red;
                    
                }
            }


            catch (Exception ex)
            {
                
            }

            

        }

        private void ProcessarDados(int valorLDR)
        {
            leituraAtualLabel.Text = "Leitura: " + valorLDR.ToString();

            graficoTempoReal.Series["LDR"].Points.AddY(valorLDR);

            if (graficoTempoReal.Series["LDR"].Points.Count > 100)
            {
                graficoTempoReal.Series["LDR"].Points.RemoveAt(0);
            }
            graficoTempoReal.ChartAreas[0].RecalculateAxesScale();

            SalvarDados(valorLDR);

            int setPoint = (int)setPointNumeric.Value;

            if (valorLDR > setPoint)
            {
                EnviarComandoSerial("1");
                statusLedLabel.Text = "SISTEMA: LIGADO (Atuador ON)";
                statusLedLabel.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                EnviarComandoSerial("0");
                statusLedLabel.Text = "SISTEMA: DESLIGADO (Atuador OFF)";
                statusLedLabel.ForeColor = System.Drawing.Color.Green;
            }
        }

        private void EnviarComandoSerial(string comando)
        {
            if (serialPort1.IsOpen)
            {
                try
                {
                    serialPort1.Write(comando);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao enviar comando: " + ex.Message, "Erro Serial", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SalvarDados(int valorLDR)
        {
            try
            {
                string dataHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                string linhaLog = $"{dataHora};{valorLDR}" + Environment.NewLine;

                File.AppendAllText(arquivoDeLog, linhaLog);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao salvar log: " + ex.Message);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                serialPort1.Close();
            }
        }

        private void controleGroupBox_Enter(object sender, EventArgs e)
        {

        }

        private void graficoTempoReal_Click(object sender, EventArgs e)
        {

        }

        private void controleGroupBox_Enter_1(object sender, EventArgs e)
        {

        }
    }
}
