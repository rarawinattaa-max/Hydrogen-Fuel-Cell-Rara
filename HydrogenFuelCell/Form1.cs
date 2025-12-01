using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.IO;

namespace HydrogenFuelCell
{
    public partial class Form1 : Form
    {
        // Parameter Sampling
        private const int MAX_POINTS_DISPLAYED = 500; // Tampilkan 500 poin (5 detik)
        private const double SAMPLING_FREQ = 100; // Hz
        private const double dt = 1.0 / SAMPLING_FREQ; // 0.01 s

        // Variabel state simulasi
        private double currentTime = 0.0;
        private Random rand = new Random();

        // Variabel Tetap (Konstanta Datasheet/Model HFC)
        private const double V_SUPPLY_MPX = 5.0;
        private const double R_SHUNT_INA = 0.01;
        private const double V_NOMINAL_CELL = 24.0;
        private const double R0_PT100 = 100.0;
        private const double PT100_A = 3.9083E-3;

        // ** KONSTANTA MODEL FUEL CELL TAMBAHAN **
        private const double R_GAS = 8.314; // J/(mol·K) Konstanta gas ideal
        private const double F_CONST = 96485; // C/mol Konstanta Faraday
        private const double NUM_CELLS = 1.0; // Jumlah sel tunggal (asumsi)
        private const double T_REF = 298.15; // K (25°C)
        private const double R_MEMBRAN_BASE = 0.01; // Ohm
        private const double J_REF = 100.0; // mA/cm^2 (Referensi kepadatan arus)

        // Sensor data queues untuk "sliding window"
        private Queue<double> pressureData = new Queue<double>();
        private Queue<double> voltageData = new Queue<double>();
        private Queue<double> flowData = new Queue<double>();
        private Queue<double> gasData = new Queue<double>();
        private Queue<double> tempData = new Queue<double>();

        public Form1()
        {
            InitializeComponent();
            InitializeCharts(); // Panggil fungsi setup Chart

            // Atur Interval Timer
            simulationTimer.Interval = (int)(dt * 1000); // 10 ms
            analysisTimer.Interval = 500; // 500 ms (Untuk perhitungan Poles/Zeros yang lebih jarang)
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // =======================================================
            // Memuat Gambar 3D (PERBAIKAN)
            // =======================================================
            try
            {
                // Ganti dengan nama file gambar 3D Anda yang sebenarnya. 
                // Disarankan: ganti nama file Anda menjadi '3d_fuel_cell.png.jpeg'
                string imagePath = "3d_fuel_cell.png.jpeg";

                if (File.Exists(imagePath))
                {
                    // Pastikan pictureBox3DModel sudah didefinisikan di Designer
                    pictureBox3DModel.Image = Image.FromFile(imagePath);
                    pictureBox3DModel.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    // Visual feedback jika gambar tidak ditemukan
                    pictureBox3DModel.BackColor = Color.LightGray;
                    pictureBox3DModel.BorderStyle = BorderStyle.FixedSingle;
                    Console.WriteLine("Peringatan: Gambar 3D model tidak ditemukan di: " + Path.GetFullPath(imagePath));
                    // Hapus MessageBox agar tidak memblokir aplikasi
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Gagal memuat gambar: " + ex.Message);
                pictureBox3DModel.BackColor = Color.Red;
            }

            btnRunSimulation.Text = "Pause Simulation";
            simulationTimer.Start();
            analysisTimer.Start();
        }

        // =======================================================
        // SETUP CHART & TRACKBARS 
        // =======================================================
        private void InitializeCharts()
        {
            SetupChart(TimeDomainPressure, "Pressure vs Time", "Time (s)", "Pressure (kPa)", SeriesChartType.Spline);
            SetupChart(TimeDomainVoltage, "Voltage vs Time", "Time (s)", "Voltage (V)", SeriesChartType.Spline);
            SetupChart(TimeDomainFlow, "Flow vs Time", "Time (s)", "Flow (SLPM)", SeriesChartType.Spline);
            SetupChart(TimeDomainGas, "Gas Concentration vs Time", "Time (s)", "H2 (ppm)", SeriesChartType.Spline);
            SetupChart(TimeDomainTemp, "Temperature vs Time", "Time (s)", "Temp (°C)", SeriesChartType.Spline);

            SetupChart(FreqDomainPressure, "Pressure Frequency", "Frequency (Hz)", "Magnitude", SeriesChartType.Column);
            SetupChart(FreqDomainVoltage, "Voltage Frequency", "Frequency (Hz)", "Magnitude", SeriesChartType.Column);
            SetupChart(FreqDomainFlow, "Flow Frequency", "Frequency (Hz)", "Magnitude", SeriesChartType.Column);
            SetupChart(FreqDomainGas, "Gas Frequency", "Frequency (Hz)", "Magnitude", SeriesChartType.Column);
            SetupChart(FreqDomainTemp, "Temperature Frequency", "Frequency (Hz)", "Magnitude", SeriesChartType.Column);

            SetupChart(SDomain, "S-Domain (Laplace)", "Real Axis (σ)", "Imaginary Axis (jω)", SeriesChartType.Point, true);
            SetupChart(ZDomain, "Z-Domain", "Real", "Imaginary", SeriesChartType.Point, true);

            double windowDuration = MAX_POINTS_DISPLAYED * dt; // 5 detik
            SetChartXAxis(TimeDomainPressure, 0, windowDuration);
            SetChartXAxis(TimeDomainVoltage, 0, windowDuration);
            SetChartXAxis(TimeDomainFlow, 0, windowDuration);
            SetChartXAxis(TimeDomainGas, 0, windowDuration);
            SetChartXAxis(TimeDomainTemp, 0, windowDuration);
        }

        private void SetupChart(Chart chart, string title, string xLabel, string yLabel, SeriesChartType type, bool isDomainPlot = false)
        {
            chart.Series.Clear();
            chart.ChartAreas[0].AxisX.Title = xLabel;
            chart.ChartAreas[0].AxisY.Title = yLabel;
            chart.Titles.Clear();
            chart.Titles.Add(title);
            chart.ChartAreas[0].AxisX.MajorGrid.Enabled = true;
            chart.ChartAreas[0].AxisY.MajorGrid.Enabled = true;

            if (chart.Legends.Count > 0)
            {
                chart.Legends[0].Enabled = isDomainPlot;
                if (isDomainPlot) chart.Legends[0].Docking = Docking.Right;
            }

            if (!isDomainPlot)
            {
                Series series = new Series("Data")
                {
                    ChartType = type,
                    Color = Color.DodgerBlue,
                    BorderWidth = (type == SeriesChartType.Column) ? 1 : 2,
                    MarkerSize = 0,
                };
                chart.Series.Add(series);
            }
        }

        private void SetChartXAxis(Chart chart, double min, double max)
        {
            if (double.IsNaN(min) || double.IsInfinity(min) || double.IsNaN(max) || double.IsInfinity(max) || min >= max)
            {
                chart.ChartAreas[0].AxisX.Minimum = double.NaN;
                chart.ChartAreas[0].AxisX.Maximum = double.NaN;
                chart.ChartAreas[0].AxisX.Interval = double.NaN;
                return;
            }

            chart.ChartAreas[0].AxisX.Minimum = min;
            chart.ChartAreas[0].AxisX.Maximum = max;
            chart.ChartAreas[0].AxisX.Interval = (max - min) / 5.0;
        }

        private void btnRunSimulation_Click(object sender, EventArgs e)
        {
            simulationTimer.Enabled = !simulationTimer.Enabled;
            analysisTimer.Enabled = !analysisTimer.Enabled;

            if (simulationTimer.Enabled)
            {
                btnRunSimulation.Text = "Pause Simulation";
            }
            else
            {
                btnRunSimulation.Text = "Resume Simulation";
            }
        }

        // =======================================================
        // --- EVENT HANDLER UNTUK TIMER SIMULASI ---
        // =======================================================

        private void simulationTimer_Tick(object sender, EventArgs e)
        {
            // 1. Ambil nilai TrackBar (real-time)
            double pressureF_norm = trackBarFPressure.Value / 10.0;
            double pressureA_norm = trackBarAPressure.Value / 100.0;
            double currentI_norm = trackBarIVoltage.Value / 10.0;
            double flowDeltaP_norm = trackBarPFlow.Value / 100.0;
            double gasH2_norm = 100 + (trackBarH2Gas.Value / 100.0) * 9900;
            double tempT_norm = 20 + (trackBarTemp.Value / 100.0) * 80;

            double t = currentTime;
            double noise = (rand.NextDouble() - 0.5) * 0.05;

            // Variabel crosstalk
            double currentI = currentI_norm * (1 + 0.5 * Math.Sin(2 * Math.PI * 5 * t));
            double flowRateBase = flowDeltaP_norm * 200.0;
            double avgTempC = tempT_norm;
            double pressureAbs = pressureF_norm * 10.0;

            /// 1. Pressure
            double P_flowBack = flowRateBase * 0.005;
            double P_tempEffect = (avgTempC - 60) * 0.01;
            double newPressure = (pressureAbs * pressureA_norm + P_flowBack + P_tempEffect) + 0.5 * Math.Sin(2 * Math.PI * 2 * t) + noise * 0.1;

            /// 2. Voltage (V_cell aktual) - Menggunakan model yang lebih realistis
            double E_Nernst = 24.0;
            double V_akt = currentI_norm * 0.5 * Math.Exp(-0.05 * avgTempC);
            double V_ohm = currentI_norm * R_MEMBRAN_BASE * Math.Exp(0.01 * avgTempC);

            double denominator = (flowRateBase * 0.1);
            if (denominator < 0.001) denominator = 0.001;
            double V_kons = currentI_norm * 0.1 / (1.0 - currentI_norm / denominator);

            double newVoltage = E_Nernst - V_akt - V_ohm - V_kons + 0.3 * Math.Sin(2 * Math.PI * 5 * t) + noise * 0.05;

            /// 3. Flow
            double Flow_pressure = pressureAbs * 10.0;
            double densityFactor = 1.0 / (1.0 + (avgTempC - 60) * 0.005);
            double newFlow = (flowRateBase + Flow_pressure) * densityFactor + 2.0 * Math.Sin(2 * Math.PI * 3 * t) + noise * 0.5;

            /// 4. Gas
            double H2_tempEffect = gasH2_norm * Math.Exp((avgTempC - 60) / 100.0);
            double H2_flowDispersion = flowRateBase * 0.5;
            double newGas = (gasH2_norm + H2_flowDispersion) * H2_tempEffect * 0.001 + 100 * Math.Sin(2 * Math.PI * 1 * t) + noise * 10;

            /// 5. Temp
            double T_heatI2R = currentI * currentI * 0.1;
            double T_heatReaction = (gasH2_norm / 10000.0) * 5.0;
            double T_coolingFlow = flowRateBase * 0.05;
            double newTemp = avgTempC + T_heatI2R + T_heatReaction - T_coolingFlow + 1.0 * Math.Sin(2 * Math.PI * 0.5 * t) + noise * 0.5;

            // *******************************************************
            // *** VALIDASI DATA UNTUK MENCEGAH OVERFLOW ***
            // *******************************************************
            if (double.IsNaN(newPressure) || double.IsInfinity(newPressure) || newPressure < 0) newPressure = 0.01;
            if (double.IsNaN(newVoltage) || double.IsInfinity(newVoltage) || newVoltage < 0) newVoltage = 0.01;
            if (double.IsNaN(newFlow) || double.IsInfinity(newFlow) || newFlow < 0) newFlow = 0.01;
            if (double.IsNaN(newGas) || double.IsInfinity(newGas) || newGas < 0) newGas = 100.0;
            if (double.IsNaN(newTemp) || double.IsInfinity(newTemp) || newTemp < 0) newTemp = 20.0;

            // 3. Tambahkan data baru ke Queue
            lock (pressureData) { pressureData.Enqueue(newPressure); }
            lock (voltageData) { voltageData.Enqueue(newVoltage); }
            lock (flowData) { flowData.Enqueue(newFlow); }
            lock (gasData) { gasData.Enqueue(newGas); }
            lock (tempData) { tempData.Enqueue(newTemp); }

            // 4. Tambahkan data baru ke Chart
            TimeDomainPressure.Series[0].Points.AddXY(t, newPressure);
            TimeDomainVoltage.Series[0].Points.AddXY(t, newVoltage);
            TimeDomainFlow.Series[0].Points.AddXY(t, newFlow);
            TimeDomainGas.Series[0].Points.AddXY(t, newGas);
            TimeDomainTemp.Series[0].Points.AddXY(t, newTemp);

            // 5. Hapus data lama (Sliding Window)
            while (TimeDomainPressure.Series[0].Points.Count > MAX_POINTS_DISPLAYED)
            {
                // Hapus dari Queue (data logis)
                lock (pressureData) { pressureData.Dequeue(); }
                lock (voltageData) { voltageData.Dequeue(); }
                lock (flowData) { flowData.Dequeue(); }
                lock (gasData) { gasData.Dequeue(); }
                lock (tempData) { tempData.Dequeue(); }

                // Hapus dari Chart (data visual)
                TimeDomainPressure.Series[0].Points.RemoveAt(0);
                TimeDomainVoltage.Series[0].Points.RemoveAt(0);
                TimeDomainFlow.Series[0].Points.RemoveAt(0);
                TimeDomainGas.Series[0].Points.RemoveAt(0);
                TimeDomainTemp.Series[0].Points.RemoveAt(0);
            }

            // 6. Sesuaikan Sumbu X agar "bergeser"
            double windowDuration = MAX_POINTS_DISPLAYED * dt;
            if (t >= windowDuration)
            {
                double minTime = t - windowDuration + dt;
                double maxTime = t + dt;
                SetChartXAxis(TimeDomainPressure, minTime, maxTime);
                SetChartXAxis(TimeDomainVoltage, minTime, maxTime);
                SetChartXAxis(TimeDomainFlow, minTime, maxTime);
                SetChartXAxis(TimeDomainGas, minTime, maxTime);
                SetChartXAxis(TimeDomainTemp, minTime, maxTime);
            }

            // 7. Update waktu
            currentTime += dt;
        }

        private void analysisTimer_Tick(object sender, EventArgs e)
        {
            if (pressureData.Count < MAX_POINTS_DISPLAYED) return;

            // 1. Buat snapshot data saat ini dari Queue ke Array
            double[] pressureArray;
            double[] voltageArray;
            double[] flowArray;
            double[] gasArray;
            double[] tempArray;

            lock (pressureData) { pressureArray = pressureData.ToArray(); }
            lock (voltageData) { voltageArray = voltageData.ToArray(); }
            lock (flowData) { flowArray = flowData.ToArray(); }
            lock (gasData) { gasArray = gasData.ToArray(); }
            lock (tempData) { tempArray = tempData.ToArray(); }

            // 2. Panggil fungsi update
            UpdateFrequencyDomainCharts(pressureArray, voltageArray, flowArray, gasArray, tempArray);
            UpdateSDomainChart(pressureArray, voltageArray, flowArray, gasArray, tempArray);
            UpdateZDomainChart(pressureArray, voltageArray, flowArray, gasArray, tempArray);

            // 3. Paksa refresh chart (SOLUSI PLOT TIDAK BERUBAH)
            SDomain.Invalidate();
            ZDomain.Invalidate();
        }


        // =======================================================
        // FUNGSI UPDATE CHART S-DOMAIN DENGAN PENGARSIRAN
        // =======================================================

        private void UpdateSDomainChart(double[] pData, double[] vData, double[] fData, double[] gData, double[] tData)
        {
            SDomain.Series.Clear();
            SDomain.ChartAreas[0].AxisX.StripLines.Clear();

            // ----------------------------------------------
            // 1. Atur Sumbu dan Pengarsiran (Strip Line)
            // ----------------------------------------------
            var chartArea = SDomain.ChartAreas[0];

            // Atur batas sumbu agar konsisten
            chartArea.AxisX.Minimum = -20;
            chartArea.AxisX.Maximum = 5;
            chartArea.AxisX.Interval = 5;
            chartArea.AxisY.Minimum = -15;
            chartArea.AxisY.Maximum = 15;
            chartArea.AxisY.Interval = 5;
            chartArea.AxisX.Title = "Real Axis (σ)";
            chartArea.AxisY.Title = "Imaginary Axis (jω)";

            // Tambahkan Sumbu Imajiner (Garis σ=0)
            Series imagAxis = new Series("jω Axis")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.Black,
                BorderWidth = 1,
                IsVisibleInLegend = false
            };
            imagAxis.Points.AddXY(0, chartArea.AxisY.Minimum);
            imagAxis.Points.AddXY(0, chartArea.AxisY.Maximum);
            SDomain.Series.Add(imagAxis);

            // Tambahkan Sumbu Riil (Garis jω=0)
            Series realAxis = new Series("σ Axis")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.Black,
                BorderWidth = 1,
                IsVisibleInLegend = false
            };
            realAxis.Points.AddXY(chartArea.AxisX.Minimum, 0);
            realAxis.Points.AddXY(chartArea.AxisX.Maximum, 0);
            SDomain.Series.Add(realAxis);

            // ** Arsir Daerah Tidak Stabil (RHP: Real > 0) **
            StripLine unstableArea = new StripLine()
            {
                Interval = 0,
                IntervalOffset = 0, // Dimulai dari Real = 0
                StripWidth = chartArea.AxisX.Maximum - 0, // Lebar hingga batas kanan
                BackColor = Color.FromArgb(100, Color.OrangeRed), // Warna merah transparan
                Text = "Unstable Area (RHP)",
                TextAlignment = StringAlignment.Far,
                TextLineAlignment = StringAlignment.Far
            };
            chartArea.AxisX.StripLines.Add(unstableArea);

            // ** Arsir Daerah Stabil (LHP: Real < 0) **
            StripLine stableArea = new StripLine()
            {
                Interval = 0,
                IntervalOffset = chartArea.AxisX.Minimum, // Dimulai dari batas kiri
                StripWidth = 0 - chartArea.AxisX.Minimum, // Lebar hingga Real = 0
                BackColor = Color.FromArgb(100, Color.LightGreen), // Warna hijau transparan
                Text = "Stable Area (LHP)",
                TextAlignment = StringAlignment.Near,
                TextLineAlignment = StringAlignment.Far
            };
            chartArea.AxisX.StripLines.Add(stableArea);


            // ----------------------------------------------
            // 2. Definisikan Series Poles dan Zeros
            // ----------------------------------------------
            Series poleSeries = new Series("Poles (x)")
            {
                ChartType = SeriesChartType.Point,
                MarkerStyle = MarkerStyle.Cross,
                MarkerSize = 12,
                Color = Color.Red,
                BorderWidth = 3
            };
            SDomain.Series.Add(poleSeries);

            Series zeroSeries = new Series("Zeros (o)")
            {
                ChartType = SeriesChartType.Point,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 10,
                Color = Color.Blue,
                BorderWidth = 2
            };
            SDomain.Series.Add(zeroSeries);

            // ----------------------------------------------
            // 3. Perhitungan Poles dan Zeros (Logika Fisika)
            // ----------------------------------------------

            double N_T = Average(tData) / 100.0; // Suhu
            double N_P = Average(pData) / 20.0;  // Tekanan
            double N_Q = Average(fData) / 200.0; // Laju Alir
            double N_V = Average(vData) / 30.0;  // Voltage/Current
            double N_G = Average(gData) / 10000.0; // Gas H2

            // Pengamanan
            if (N_T < 0.1) N_T = 0.1;
            if (N_P < 0.1) N_P = 0.1;
            if (N_Q < 0.1) N_Q = 0.1;
            if (N_V < 0.1) N_V = 0.1;
            if (N_G < 0.1) N_G = 0.1;

            // POLES (Kutub): HARUS di LHP (Real < 0) untuk sistem stabil
            // Time Constant (τ) = 1/|Pole|

            // P_1: Respon Termal (Lambat, Real mendekati 0)
            double P_termal = -(0.5 + N_T * 0.5);

            // P_2,3: Dinamika Elektrokimia/Konsentrasi (Lebih cepat, bisa teredam)
            double P_elektro_real = -(2.0 + N_Q * 1.0); // Real negatif
            double P_elektro_imag = 5.0 + N_V * 2.0;    // Imajinari non-nol

            double[] poleReal = { P_termal, P_elektro_real, P_elektro_real };
            double[] poleImag = { 0.0, P_elektro_imag, -P_elektro_imag };

            // ZEROS (Nol): Bisa di mana saja
            // Z_1: Kinetika Aktivasi
            double Z_aktivasi = -(2.0 + N_G * 0.5);

            // Z_2,3: Efek Tekanan/Laju Alir
            double Z_pressure_real = -(1.0 + N_P * 0.5);
            double Z_pressure_imag = 1.5 + N_Q * 0.5;

            double[] zeroReal = { Z_aktivasi, Z_pressure_real, Z_pressure_real };
            double[] zeroImag = { 0.0, Z_pressure_imag, -Z_pressure_imag };

            // 4. Tambahkan Points ke Series (dengan pengaman)
            for (int i = 0; i < poleReal.Length; i++)
            {
                if (!double.IsNaN(poleReal[i]) && !double.IsInfinity(poleReal[i]) &&
                    !double.IsNaN(poleImag[i]) && !double.IsInfinity(poleImag[i]))
                {
                    poleSeries.Points.AddXY(poleReal[i], poleImag[i]);
                }
            }

            for (int i = 0; i < zeroReal.Length; i++)
            {
                if (!double.IsNaN(zeroReal[i]) && !double.IsInfinity(zeroReal[i]) &&
                   !double.IsNaN(zeroImag[i]) && !double.IsInfinity(zeroImag[i]))
                {
                    zeroSeries.Points.AddXY(zeroReal[i], zeroImag[i]);
                }
            }
        }

        // =======================================================
        // FUNGSI UPDATE CHART Z-DOMAIN
        // =======================================================
        private void UpdateZDomainChart(double[] pData, double[] vData, double[] fData, double[] gData, double[] tData)
        {
            ZDomain.Series.Clear();
            ZDomain.ChartAreas[0].AxisX.StripLines.Clear();

            // ----------------------------------------------
            // 1. Definisikan Series (Poles, Zeros, Lingkaran Satuan)
            // ----------------------------------------------
            Series poleSeries = new Series("Poles (x)")
            {
                ChartType = SeriesChartType.Point,
                MarkerStyle = MarkerStyle.Cross,
                MarkerSize = 12,
                Color = Color.Red,
                BorderWidth = 3
            };
            ZDomain.Series.Add(poleSeries);

            Series zeroSeries = new Series("Zeros (o)")
            {
                ChartType = SeriesChartType.Point,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 10,
                Color = Color.Blue,
                BorderWidth = 2
            };
            ZDomain.Series.Add(zeroSeries);

            Series unitCircle = new Series("Unit Circle")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.Black,
                BorderWidth = 1,
                BorderDashStyle = ChartDashStyle.Dash,
                LegendText = "Stability Boundary",
                IsVisibleInLegend = true
            };
            ZDomain.Series.Add(unitCircle);

            // ----------------------------------------------
            // 2. Pengaturan Tampilan Chart Z-Plane
            // ----------------------------------------------
            var chartArea = ZDomain.ChartAreas[0];
            chartArea.AxisX.Minimum = -1.5;
            chartArea.AxisX.Maximum = 1.5;
            chartArea.AxisY.Minimum = -1.5;
            chartArea.AxisY.Maximum = 1.5;
            chartArea.AxisX.Interval = 0.5;
            chartArea.AxisY.Interval = 0.5;

            // Tambahkan Sumbu Riil dan Imajiner
            Series imagAxis = new Series("j Axis") { ChartType = SeriesChartType.Line, Color = Color.Black, BorderWidth = 1, IsVisibleInLegend = false };
            imagAxis.Points.AddXY(0, chartArea.AxisY.Minimum); imagAxis.Points.AddXY(0, chartArea.AxisY.Maximum);
            ZDomain.Series.Add(imagAxis);

            Series realAxis = new Series("Real Axis") { ChartType = SeriesChartType.Line, Color = Color.Black, BorderWidth = 1, IsVisibleInLegend = false };
            realAxis.Points.AddXY(chartArea.AxisX.Minimum, 0); realAxis.Points.AddXY(chartArea.AxisX.Maximum, 0);
            ZDomain.Series.Add(realAxis);

            // Gambar Lingkaran Satuan
            for (int i = 0; i <= 360; i += 5)
            {
                double angle = i * Math.PI / 180.0;
                unitCircle.Points.AddXY(Math.Cos(angle), Math.Sin(angle));
            }


            // ----------------------------------------------
            // 3. Konversi Poles dan Zeros dari S-Domain ke Z-Domain (z = e^(sT))
            // ----------------------------------------------
            double T = dt;

            // Re-hitung Poles/Zeros S-Domain (Gunakan logika yang sama seperti di UpdateSDomainChart)
            double N_T = Average(tData) / 100.0;
            double N_P = Average(pData) / 20.0;
            double N_Q = Average(fData) / 200.0;
            double N_V = Average(vData) / 30.0;
            double N_G = Average(gData) / 10000.0;

            if (N_T < 0.1) N_T = 0.1;
            if (N_P < 0.1) N_P = 0.1;
            if (N_Q < 0.1) N_Q = 0.1;
            if (N_V < 0.1) N_V = 0.1;
            if (N_G < 0.1) N_G = 0.1;

            double P_termal = -(0.5 + N_T * 0.5);
            double P_elektro_real = -(2.0 + N_Q * 1.0);
            double P_elektro_imag = 5.0 + N_V * 2.0;
            double[] sPoleReal = { P_termal, P_elektro_real, P_elektro_real };
            double[] sPoleImag = { 0.0, P_elektro_imag, -P_elektro_imag };

            double Z_aktivasi = -(2.0 + N_G * 0.5);
            double Z_pressure_real = -(1.0 + N_P * 0.5);
            double Z_pressure_imag = 1.5 + N_Q * 0.5;
            double[] sZeroReal = { Z_aktivasi, Z_pressure_real, Z_pressure_real };
            double[] sZeroImag = { 0.0, Z_pressure_imag, -Z_pressure_imag };

            // Konversi dan tambahkan Poles ke Z-Domain
            for (int i = 0; i < sPoleReal.Length; i++)
            {
                double magnitude = Math.Exp(sPoleReal[i] * T);
                double angle = sPoleImag[i] * T;
                double zReal = magnitude * Math.Cos(angle);
                double zImag = magnitude * Math.Sin(angle);

                if (!double.IsNaN(zReal) && !double.IsInfinity(zReal) &&
                    !double.IsNaN(zImag) && !double.IsInfinity(zImag))
                {
                    poleSeries.Points.AddXY(zReal, zImag);
                }
            }

            // Konversi dan tambahkan Zeros ke Z-Domain
            for (int i = 0; i < sZeroReal.Length; i++)
            {
                double magnitude = Math.Exp(sZeroReal[i] * T);
                double angle = sZeroImag[i] * T;
                double zReal = magnitude * Math.Cos(angle);
                double zImag = magnitude * Math.Sin(angle);

                if (!double.IsNaN(zReal) && !double.IsInfinity(zReal) &&
                    !double.IsNaN(zImag) && !double.IsInfinity(zImag))
                {
                    zeroSeries.Points.AddXY(zReal, zImag);
                }
            }
        }


        // =======================================================
        // FUNGSI PENDUKUNG (Average, FFT)
        // =======================================================

        private void UpdateFrequencyDomainCharts(double[] pData, double[] vData, double[] fData, double[] gData, double[] tData)
        {
            UpdateFreqChart(FreqDomainPressure, SimpleFFT(pData));
            UpdateFreqChart(FreqDomainVoltage, SimpleFFT(vData));
            UpdateFreqChart(FreqDomainFlow, SimpleFFT(fData));
            UpdateFreqChart(FreqDomainGas, SimpleFFT(gData));
            UpdateFreqChart(FreqDomainTemp, SimpleFFT(tData));
        }

        private void UpdateFreqChart(Chart chart, double[] magnitudes)
        {
            chart.Series[0].Points.Clear();
            chart.Series[0].ChartType = SeriesChartType.Column;

            double maxFreqToShow = 10.0;

            int n_original = magnitudes.Length * 2;
            double freqStep = SAMPLING_FREQ / n_original;

            int binsToPlot = (int)(maxFreqToShow / freqStep);

            if (binsToPlot > magnitudes.Length)
                binsToPlot = magnitudes.Length;

            for (int i = 1; i < binsToPlot; i++)
            {
                double frequency = i * freqStep;

                if (!double.IsNaN(magnitudes[i]) && !double.IsInfinity(magnitudes[i]))
                {
                    chart.Series[0].Points.AddXY(frequency, magnitudes[i]);
                }
            }

            chart.ChartAreas[0].AxisX.Minimum = 0;
            chart.ChartAreas[0].AxisX.Maximum = maxFreqToShow;
            chart.ChartAreas[0].AxisX.Interval = 1.0;
        }

        private double[] SimpleFFT(double[] data)
        {
            int n = data.Length;
            if (n == 0) return new double[0];

            double[] magnitudes = new double[n / 2];

            for (int k = 0; k < n / 2; k++)
            {
                double realSum = 0;
                double imagSum = 0;

                for (int t = 0; t < n; t++)
                {
                    double angle = -2.0 * Math.PI * t * k / n;
                    realSum += data[t] * Math.Cos(angle);
                    imagSum += data[t] * Math.Sin(angle);
                }
                magnitudes[k] = Math.Sqrt(realSum * realSum + imagSum * imagSum) / n;
            }
            return magnitudes;
        }

        private double Average(double[] data)
        {
            if (data == null || data.Length == 0) return 0;

            double sum = 0;
            int count = 0;
            foreach (double value in data)
            {
                if (!double.IsNaN(value) && !double.IsInfinity(value))
                {
                    sum += value;
                    count++;
                }
            }
            return count > 0 ? sum / count : 0.0;
        }
    }
}