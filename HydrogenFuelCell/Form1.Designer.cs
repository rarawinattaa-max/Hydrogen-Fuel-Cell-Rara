namespace HydrogenFuelCell
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea7 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea8 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea9 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea10 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea11 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea12 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.TimeDomainPressure = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.FreqDomainPressure = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.TimeDomainVoltage = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.FreqDomainVoltage = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.TimeDomainFlow = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.FreqDomainFlow = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.TimeDomainGas = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.FreqDomainGas = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.TimeDomainTemp = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.FreqDomainTemp = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.SDomain = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.ZDomain = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.trackBarFPressure = new System.Windows.Forms.TrackBar();
            this.trackBarAPressure = new System.Windows.Forms.TrackBar();
            this.trackBarIVoltage = new System.Windows.Forms.TrackBar();
            this.trackBarPFlow = new System.Windows.Forms.TrackBar();
            this.trackBarH2Gas = new System.Windows.Forms.TrackBar();
            this.trackBarTemp = new System.Windows.Forms.TrackBar();
            this.btnRunSimulation = new System.Windows.Forms.Button();
            this.lblPressureName = new System.Windows.Forms.Label();
            this.lblPressureFormula = new System.Windows.Forms.Label();
            this.lblVoltageName = new System.Windows.Forms.Label();
            this.lblVoltageFormula = new System.Windows.Forms.Label();
            this.lblFlowName = new System.Windows.Forms.Label();
            this.lblFlowFormula = new System.Windows.Forms.Label();
            this.lblGasName = new System.Windows.Forms.Label();
            this.lblGasFormula = new System.Windows.Forms.Label();
            this.lblTempName = new System.Windows.Forms.Label();
            this.lblTempFormula = new System.Windows.Forms.Label();
            this.pictureBox3DModel = new System.Windows.Forms.PictureBox();
            this.lblInfoPressure = new System.Windows.Forms.Label();
            this.lblInfoVoltage = new System.Windows.Forms.Label();
            this.lblInfoFlow = new System.Windows.Forms.Label();
            this.lblInfoGas = new System.Windows.Forms.Label();
            this.lblInfoTemp = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.simulationTimer = new System.Windows.Forms.Timer(this.components);
            this.analysisTimer = new System.Windows.Forms.Timer(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.TimeDomainPressure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FreqDomainPressure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TimeDomainVoltage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FreqDomainVoltage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TimeDomainFlow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FreqDomainFlow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TimeDomainGas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FreqDomainGas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TimeDomainTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FreqDomainTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SDomain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ZDomain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarFPressure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarAPressure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarIVoltage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarPFlow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarH2Gas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3DModel)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // TimeDomainPressure
            // 
            chartArea1.Name = "ChartArea1";
            this.TimeDomainPressure.ChartAreas.Add(chartArea1);
            this.TimeDomainPressure.Location = new System.Drawing.Point(444, 11);
            this.TimeDomainPressure.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TimeDomainPressure.Name = "TimeDomainPressure";
            this.TimeDomainPressure.Size = new System.Drawing.Size(450, 231);
            this.TimeDomainPressure.TabIndex = 0;
            // 
            // FreqDomainPressure
            // 
            chartArea2.Name = "ChartArea1";
            this.FreqDomainPressure.ChartAreas.Add(chartArea2);
            this.FreqDomainPressure.Location = new System.Drawing.Point(903, 11);
            this.FreqDomainPressure.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.FreqDomainPressure.Name = "FreqDomainPressure";
            this.FreqDomainPressure.Size = new System.Drawing.Size(450, 231);
            this.FreqDomainPressure.TabIndex = 1;
            // 
            // TimeDomainVoltage
            // 
            chartArea3.Name = "ChartArea1";
            this.TimeDomainVoltage.ChartAreas.Add(chartArea3);
            this.TimeDomainVoltage.Location = new System.Drawing.Point(444, 282);
            this.TimeDomainVoltage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TimeDomainVoltage.Name = "TimeDomainVoltage";
            this.TimeDomainVoltage.Size = new System.Drawing.Size(450, 231);
            this.TimeDomainVoltage.TabIndex = 2;
            // 
            // FreqDomainVoltage
            // 
            chartArea4.Name = "ChartArea1";
            this.FreqDomainVoltage.ChartAreas.Add(chartArea4);
            this.FreqDomainVoltage.Location = new System.Drawing.Point(903, 282);
            this.FreqDomainVoltage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.FreqDomainVoltage.Name = "FreqDomainVoltage";
            this.FreqDomainVoltage.Size = new System.Drawing.Size(450, 231);
            this.FreqDomainVoltage.TabIndex = 3;
            // 
            // TimeDomainFlow
            // 
            chartArea5.Name = "ChartArea1";
            this.TimeDomainFlow.ChartAreas.Add(chartArea5);
            this.TimeDomainFlow.Location = new System.Drawing.Point(444, 553);
            this.TimeDomainFlow.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TimeDomainFlow.Name = "TimeDomainFlow";
            this.TimeDomainFlow.Size = new System.Drawing.Size(450, 231);
            this.TimeDomainFlow.TabIndex = 4;
            // 
            // FreqDomainFlow
            // 
            chartArea6.Name = "ChartArea1";
            this.FreqDomainFlow.ChartAreas.Add(chartArea6);
            this.FreqDomainFlow.Location = new System.Drawing.Point(903, 553);
            this.FreqDomainFlow.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.FreqDomainFlow.Name = "FreqDomainFlow";
            this.FreqDomainFlow.Size = new System.Drawing.Size(450, 231);
            this.FreqDomainFlow.TabIndex = 5;
            // 
            // TimeDomainGas
            // 
            chartArea7.Name = "ChartArea1";
            this.TimeDomainGas.ChartAreas.Add(chartArea7);
            this.TimeDomainGas.Location = new System.Drawing.Point(444, 824);
            this.TimeDomainGas.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TimeDomainGas.Name = "TimeDomainGas";
            this.TimeDomainGas.Size = new System.Drawing.Size(450, 231);
            this.TimeDomainGas.TabIndex = 6;
            // 
            // FreqDomainGas
            // 
            chartArea8.Name = "ChartArea1";
            this.FreqDomainGas.ChartAreas.Add(chartArea8);
            this.FreqDomainGas.Location = new System.Drawing.Point(903, 824);
            this.FreqDomainGas.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.FreqDomainGas.Name = "FreqDomainGas";
            this.FreqDomainGas.Size = new System.Drawing.Size(450, 231);
            this.FreqDomainGas.TabIndex = 7;
            // 
            // TimeDomainTemp
            // 
            chartArea9.Name = "ChartArea1";
            this.TimeDomainTemp.ChartAreas.Add(chartArea9);
            this.TimeDomainTemp.Location = new System.Drawing.Point(444, 1095);
            this.TimeDomainTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TimeDomainTemp.Name = "TimeDomainTemp";
            this.TimeDomainTemp.Size = new System.Drawing.Size(450, 231);
            this.TimeDomainTemp.TabIndex = 8;
            // 
            // FreqDomainTemp
            // 
            chartArea10.Name = "ChartArea1";
            this.FreqDomainTemp.ChartAreas.Add(chartArea10);
            this.FreqDomainTemp.Location = new System.Drawing.Point(903, 1095);
            this.FreqDomainTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.FreqDomainTemp.Name = "FreqDomainTemp";
            this.FreqDomainTemp.Size = new System.Drawing.Size(450, 231);
            this.FreqDomainTemp.TabIndex = 9;
            // 
            // SDomain
            // 
            chartArea11.Name = "ChartArea1";
            this.SDomain.ChartAreas.Add(chartArea11);
            this.SDomain.Location = new System.Drawing.Point(1371, 282);
            this.SDomain.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.SDomain.Name = "SDomain";
            this.SDomain.Size = new System.Drawing.Size(658, 502);
            this.SDomain.TabIndex = 10;
            // 
            // ZDomain
            // 
            chartArea12.Name = "ChartArea1";
            this.ZDomain.ChartAreas.Add(chartArea12);
            this.ZDomain.Location = new System.Drawing.Point(1371, 824);
            this.ZDomain.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ZDomain.Name = "ZDomain";
            this.ZDomain.Size = new System.Drawing.Size(654, 502);
            this.ZDomain.TabIndex = 11;
            // 
            // trackBarFPressure
            // 
            this.trackBarFPressure.LargeChange = 10;
            this.trackBarFPressure.Location = new System.Drawing.Point(12, 413);
            this.trackBarFPressure.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.trackBarFPressure.Maximum = 100;
            this.trackBarFPressure.Name = "trackBarFPressure";
            this.trackBarFPressure.Size = new System.Drawing.Size(180, 69);
            this.trackBarFPressure.TabIndex = 12;
            this.trackBarFPressure.TickFrequency = 10;
            // 
            // trackBarAPressure
            // 
            this.trackBarAPressure.LargeChange = 10;
            this.trackBarAPressure.Location = new System.Drawing.Point(201, 413);
            this.trackBarAPressure.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.trackBarAPressure.Maximum = 100;
            this.trackBarAPressure.Name = "trackBarAPressure";
            this.trackBarAPressure.Size = new System.Drawing.Size(180, 69);
            this.trackBarAPressure.TabIndex = 13;
            this.trackBarAPressure.TickFrequency = 10;
            // 
            // trackBarIVoltage
            // 
            this.trackBarIVoltage.LargeChange = 10;
            this.trackBarIVoltage.Location = new System.Drawing.Point(12, 570);
            this.trackBarIVoltage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.trackBarIVoltage.Maximum = 100;
            this.trackBarIVoltage.Name = "trackBarIVoltage";
            this.trackBarIVoltage.Size = new System.Drawing.Size(369, 69);
            this.trackBarIVoltage.TabIndex = 14;
            this.trackBarIVoltage.TickFrequency = 10;
            // 
            // trackBarPFlow
            // 
            this.trackBarPFlow.LargeChange = 10;
            this.trackBarPFlow.Location = new System.Drawing.Point(12, 727);
            this.trackBarPFlow.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.trackBarPFlow.Maximum = 100;
            this.trackBarPFlow.Name = "trackBarPFlow";
            this.trackBarPFlow.Size = new System.Drawing.Size(369, 69);
            this.trackBarPFlow.TabIndex = 15;
            this.trackBarPFlow.TickFrequency = 10;
            // 
            // trackBarH2Gas
            // 
            this.trackBarH2Gas.LargeChange = 10;
            this.trackBarH2Gas.Location = new System.Drawing.Point(12, 884);
            this.trackBarH2Gas.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.trackBarH2Gas.Maximum = 100;
            this.trackBarH2Gas.Name = "trackBarH2Gas";
            this.trackBarH2Gas.Size = new System.Drawing.Size(369, 69);
            this.trackBarH2Gas.TabIndex = 16;
            this.trackBarH2Gas.TickFrequency = 10;
            // 
            // trackBarTemp
            // 
            this.trackBarTemp.LargeChange = 10;
            this.trackBarTemp.Location = new System.Drawing.Point(12, 1041);
            this.trackBarTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.trackBarTemp.Maximum = 100;
            this.trackBarTemp.Name = "trackBarTemp";
            this.trackBarTemp.Size = new System.Drawing.Size(369, 69);
            this.trackBarTemp.TabIndex = 17;
            this.trackBarTemp.TickFrequency = 10;
            // 
            // btnRunSimulation
            // 
            this.btnRunSimulation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRunSimulation.Location = new System.Drawing.Point(12, 182);
            this.btnRunSimulation.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRunSimulation.Name = "btnRunSimulation";
            this.btnRunSimulation.Size = new System.Drawing.Size(405, 62);
            this.btnRunSimulation.TabIndex = 18;
            this.btnRunSimulation.Text = "Run Simulation";
            this.btnRunSimulation.UseVisualStyleBackColor = true;
            this.btnRunSimulation.Click += new System.EventHandler(this.btnRunSimulation_Click);
            // 
            // lblPressureName
            // 
            this.lblPressureName.AutoSize = true;
            this.lblPressureName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPressureName.Location = new System.Drawing.Point(12, 362);
            this.lblPressureName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPressureName.Name = "lblPressureName";
            this.lblPressureName.Size = new System.Drawing.Size(244, 25);
            this.lblPressureName.TabIndex = 19;
            this.lblPressureName.Text = "Pressure (MPX5010DP)";
            // 
            // lblPressureFormula
            // 
            this.lblPressureFormula.AutoSize = true;
            this.lblPressureFormula.Location = new System.Drawing.Point(12, 388);
            this.lblPressureFormula.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPressureFormula.Name = "lblPressureFormula";
            this.lblPressureFormula.Size = new System.Drawing.Size(257, 20);
            this.lblPressureFormula.TabIndex = 20;
            this.lblPressureFormula.Text = "Rumus: Vout = Vs * (0.09*P + 0.04)";
            // 
            // lblVoltageName
            // 
            this.lblVoltageName.AutoSize = true;
            this.lblVoltageName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVoltageName.Location = new System.Drawing.Point(12, 519);
            this.lblVoltageName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVoltageName.Name = "lblVoltageName";
            this.lblVoltageName.Size = new System.Drawing.Size(180, 25);
            this.lblVoltageName.TabIndex = 21;
            this.lblVoltageName.Text = "Voltage (INA226)";
            // 
            // lblVoltageFormula
            // 
            this.lblVoltageFormula.AutoSize = true;
            this.lblVoltageFormula.Location = new System.Drawing.Point(12, 545);
            this.lblVoltageFormula.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVoltageFormula.Name = "lblVoltageFormula";
            this.lblVoltageFormula.Size = new System.Drawing.Size(205, 20);
            this.lblVoltageFormula.TabIndex = 22;
            this.lblVoltageFormula.Text = "Rumus: V = E - I * r_internal";
            // 
            // lblFlowName
            // 
            this.lblFlowName.AutoSize = true;
            this.lblFlowName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFlowName.Location = new System.Drawing.Point(12, 676);
            this.lblFlowName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFlowName.Name = "lblFlowName";
            this.lblFlowName.Size = new System.Drawing.Size(195, 25);
            this.lblFlowName.TabIndex = 23;
            this.lblFlowName.Text = "Flow (AWM720P1)";
            // 
            // lblFlowFormula
            // 
            this.lblFlowFormula.AutoSize = true;
            this.lblFlowFormula.Location = new System.Drawing.Point(12, 702);
            this.lblFlowFormula.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFlowFormula.Name = "lblFlowFormula";
            this.lblFlowFormula.Size = new System.Drawing.Size(179, 20);
            this.lblFlowFormula.TabIndex = 24;
            this.lblFlowFormula.Text = "Rumus: Q = K * sqrt(ΔP)";
            // 
            // lblGasName
            // 
            this.lblGasName.AutoSize = true;
            this.lblGasName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGasName.Location = new System.Drawing.Point(12, 833);
            this.lblGasName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGasName.Name = "lblGasName";
            this.lblGasName.Size = new System.Drawing.Size(166, 25);
            this.lblGasName.TabIndex = 25;
            this.lblGasName.Text = "Gas (TGS6812)";
            // 
            // lblGasFormula
            // 
            this.lblGasFormula.AutoSize = true;
            this.lblGasFormula.Location = new System.Drawing.Point(12, 859);
            this.lblGasFormula.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGasFormula.Name = "lblGasFormula";
            this.lblGasFormula.Size = new System.Drawing.Size(225, 20);
            this.lblGasFormula.TabIndex = 26;
            this.lblGasFormula.Text = "Rumus: Vgas = a * ln(CH2) + b";
            // 
            // lblTempName
            // 
            this.lblTempName.AutoSize = true;
            this.lblTempName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTempName.Location = new System.Drawing.Point(12, 990);
            this.lblTempName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTempName.Name = "lblTempName";
            this.lblTempName.Size = new System.Drawing.Size(221, 25);
            this.lblTempName.TabIndex = 27;
            this.lblTempName.Text = "Temperature (PT100)";
            // 
            // lblTempFormula
            // 
            this.lblTempFormula.AutoSize = true;
            this.lblTempFormula.Location = new System.Drawing.Point(12, 1016);
            this.lblTempFormula.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTempFormula.Name = "lblTempFormula";
            this.lblTempFormula.Size = new System.Drawing.Size(172, 20);
            this.lblTempFormula.TabIndex = 28;
            this.lblTempFormula.Text = "Rumus: R = R0(1 + aT)";
            // 
            // pictureBox3DModel
            // 
            this.pictureBox3DModel.BackColor = System.Drawing.SystemColors.ControlDark;
            this.pictureBox3DModel.Location = new System.Drawing.Point(1371, 11);
            this.pictureBox3DModel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox3DModel.Name = "pictureBox3DModel";
            this.pictureBox3DModel.Size = new System.Drawing.Size(296, 231);
            this.pictureBox3DModel.TabIndex = 29;
            this.pictureBox3DModel.TabStop = false;
            // 
            // lblInfoPressure
            // 
            this.lblInfoPressure.AutoSize = true;
            this.lblInfoPressure.Location = new System.Drawing.Point(444, 247);
            this.lblInfoPressure.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInfoPressure.Name = "lblInfoPressure";
            this.lblInfoPressure.Size = new System.Drawing.Size(450, 20);
            this.lblInfoPressure.TabIndex = 30;
            this.lblInfoPressure.Text = "Freq. Max (MPX5010DP): ~1000 Hz | Freq. Sampling: 2000 Hz";
            // 
            // lblInfoVoltage
            // 
            this.lblInfoVoltage.AutoSize = true;
            this.lblInfoVoltage.Location = new System.Drawing.Point(444, 518);
            this.lblInfoVoltage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInfoVoltage.Name = "lblInfoVoltage";
            this.lblInfoVoltage.Size = new System.Drawing.Size(409, 20);
            this.lblInfoVoltage.TabIndex = 31;
            this.lblInfoVoltage.Text = "Freq. Max (INA226): ~7.1 kHz | Freq. Sampling: 14.2 kHz";
            // 
            // lblInfoFlow
            // 
            this.lblInfoFlow.AutoSize = true;
            this.lblInfoFlow.Location = new System.Drawing.Point(444, 788);
            this.lblInfoFlow.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInfoFlow.Name = "lblInfoFlow";
            this.lblInfoFlow.Size = new System.Drawing.Size(425, 20);
            this.lblInfoFlow.TabIndex = 32;
            this.lblInfoFlow.Text = "Freq. Max (AWM720P1): ~167 Hz | Freq. Sampling: 334 Hz";
            // 
            // lblInfoGas
            // 
            this.lblInfoGas.AutoSize = true;
            this.lblInfoGas.Location = new System.Drawing.Point(444, 1059);
            this.lblInfoGas.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInfoGas.Name = "lblInfoGas";
            this.lblInfoGas.Size = new System.Drawing.Size(377, 20);
            this.lblInfoGas.TabIndex = 33;
            this.lblInfoGas.Text = "Freq. Max (TGS6812): < 1 Hz | Freq. Sampling: 2 Hz";
            // 
            // lblInfoTemp
            // 
            this.lblInfoTemp.AutoSize = true;
            this.lblInfoTemp.Location = new System.Drawing.Point(444, 1330);
            this.lblInfoTemp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInfoTemp.Name = "lblInfoTemp";
            this.lblInfoTemp.Size = new System.Drawing.Size(354, 20);
            this.lblInfoTemp.TabIndex = 34;
            this.lblInfoTemp.Text = "Freq. Max (PT100): < 1 Hz | Freq. Sampling: 2 Hz";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 456);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 20);
            this.label1.TabIndex = 35;
            this.label1.Text = "Gaya (F)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(196, 456);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 20);
            this.label2.TabIndex = 36;
            this.label2.Text = "L. Penampang (A)";
            // 
            // simulationTimer
            // 
            this.simulationTimer.Enabled = true;
            this.simulationTimer.Interval = 50;
            this.simulationTimer.Tick += new System.EventHandler(this.simulationTimer_Tick);
            // 
            // analysisTimer
            // 
            this.analysisTimer.Enabled = true;
            this.analysisTimer.Interval = 1000;
            this.analysisTimer.Tick += new System.EventHandler(this.analysisTimer_Tick);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.textBox7);
            this.panel1.Controls.Add(this.textBox6);
            this.panel1.Controls.Add(this.textBox5);
            this.panel1.Controls.Add(this.textBox4);
            this.panel1.Controls.Add(this.textBox3);
            this.panel1.Controls.Add(this.textBox2);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.ZDomain);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.TimeDomainPressure);
            this.panel1.Controls.Add(this.lblInfoTemp);
            this.panel1.Controls.Add(this.FreqDomainPressure);
            this.panel1.Controls.Add(this.lblInfoGas);
            this.panel1.Controls.Add(this.TimeDomainVoltage);
            this.panel1.Controls.Add(this.lblInfoFlow);
            this.panel1.Controls.Add(this.FreqDomainVoltage);
            this.panel1.Controls.Add(this.lblInfoVoltage);
            this.panel1.Controls.Add(this.TimeDomainFlow);
            this.panel1.Controls.Add(this.lblInfoPressure);
            this.panel1.Controls.Add(this.FreqDomainFlow);
            this.panel1.Controls.Add(this.pictureBox3DModel);
            this.panel1.Controls.Add(this.TimeDomainGas);
            this.panel1.Controls.Add(this.lblTempFormula);
            this.panel1.Controls.Add(this.FreqDomainGas);
            this.panel1.Controls.Add(this.lblTempName);
            this.panel1.Controls.Add(this.TimeDomainTemp);
            this.panel1.Controls.Add(this.lblGasFormula);
            this.panel1.Controls.Add(this.FreqDomainTemp);
            this.panel1.Controls.Add(this.lblGasName);
            this.panel1.Controls.Add(this.SDomain);
            this.panel1.Controls.Add(this.lblFlowFormula);
            this.panel1.Controls.Add(this.trackBarFPressure);
            this.panel1.Controls.Add(this.lblFlowName);
            this.panel1.Controls.Add(this.trackBarAPressure);
            this.panel1.Controls.Add(this.lblVoltageFormula);
            this.panel1.Controls.Add(this.trackBarIVoltage);
            this.panel1.Controls.Add(this.lblVoltageName);
            this.panel1.Controls.Add(this.trackBarPFlow);
            this.panel1.Controls.Add(this.lblPressureFormula);
            this.panel1.Controls.Add(this.trackBarH2Gas);
            this.panel1.Controls.Add(this.lblPressureName);
            this.panel1.Controls.Add(this.trackBarTemp);
            this.panel1.Controls.Add(this.btnRunSimulation);
            this.panel1.Location = new System.Drawing.Point(-2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1891, 980);
            this.panel1.TabIndex = 37;
            // 
            // textBox7
            // 
            this.textBox7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox7.Location = new System.Drawing.Point(17, 85);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(401, 35);
            this.textBox7.TabIndex = 43;
            this.textBox7.Text = "(Sistem Pengolahan Sinyal)";
            this.textBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox6
            // 
            this.textBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox6.Location = new System.Drawing.Point(16, 47);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(401, 39);
            this.textBox6.TabIndex = 42;
            this.textBox6.Text = "Efficiency Monitoring";
            this.textBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox5
            // 
            this.textBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox5.Location = new System.Drawing.Point(16, 11);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(401, 39);
            this.textBox5.TabIndex = 41;
            this.textBox5.Text = "Hydrogen Fuel Cell";
            this.textBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox4
            // 
            this.textBox4.Font = new System.Drawing.Font("MS Reference Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox4.Location = new System.Drawing.Point(1685, 183);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(337, 27);
            this.textBox4.TabIndex = 40;
            this.textBox4.Text = "Vfc = V0 +Vsin (ωt + α)";
            this.textBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox3
            // 
            this.textBox3.Font = new System.Drawing.Font("MS Reference Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox3.Location = new System.Drawing.Point(1685, 128);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(341, 32);
            this.textBox3.TabIndex = 39;
            this.textBox3.Text = "Rumus Respon Sinyal";
            this.textBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("MS Reference Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(1688, 77);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(337, 27);
            this.textBox2.TabIndex = 38;
            this.textBox2.Text = "Vcell = ENernst - Vakt - Vohm - Vkons";
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("MS Reference Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(1685, 11);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(341, 42);
            this.textBox1.TabIndex = 37;
            this.textBox1.Text = "Rumus Sistem";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1050);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Hydrogen Fuel Cell Monitoring System Simulation";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.TimeDomainPressure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FreqDomainPressure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TimeDomainVoltage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FreqDomainVoltage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TimeDomainFlow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FreqDomainFlow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TimeDomainGas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FreqDomainGas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TimeDomainTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FreqDomainTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SDomain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ZDomain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarFPressure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarAPressure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarIVoltage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarPFlow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarH2Gas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3DModel)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        // Chart Components
        private System.Windows.Forms.DataVisualization.Charting.Chart TimeDomainPressure;
        private System.Windows.Forms.DataVisualization.Charting.Chart FreqDomainPressure;
        private System.Windows.Forms.DataVisualization.Charting.Chart TimeDomainVoltage;
        private System.Windows.Forms.DataVisualization.Charting.Chart FreqDomainVoltage;
        private System.Windows.Forms.DataVisualization.Charting.Chart TimeDomainFlow;
        private System.Windows.Forms.DataVisualization.Charting.Chart FreqDomainFlow;
        private System.Windows.Forms.DataVisualization.Charting.Chart TimeDomainGas;
        private System.Windows.Forms.DataVisualization.Charting.Chart FreqDomainGas;
        private System.Windows.Forms.DataVisualization.Charting.Chart TimeDomainTemp;
        private System.Windows.Forms.DataVisualization.Charting.Chart FreqDomainTemp;
        private System.Windows.Forms.DataVisualization.Charting.Chart SDomain;
        private System.Windows.Forms.DataVisualization.Charting.Chart ZDomain;
        // TrackBar Components
        private System.Windows.Forms.TrackBar trackBarFPressure;
        private System.Windows.Forms.TrackBar trackBarAPressure;
        private System.Windows.Forms.TrackBar trackBarIVoltage;
        private System.Windows.Forms.TrackBar trackBarPFlow;
        private System.Windows.Forms.TrackBar trackBarH2Gas;
        private System.Windows.Forms.TrackBar trackBarTemp;
        // Button Component
        private System.Windows.Forms.Button btnRunSimulation;
        private System.Windows.Forms.Label lblPressureName;
        private System.Windows.Forms.Label lblPressureFormula;
        private System.Windows.Forms.Label lblVoltageName;
        private System.Windows.Forms.Label lblVoltageFormula;
        private System.Windows.Forms.Label lblFlowName;
        private System.Windows.Forms.Label lblFlowFormula;
        private System.Windows.Forms.Label lblGasName;
        private System.Windows.Forms.Label lblGasFormula;
        private System.Windows.Forms.Label lblTempName;
        private System.Windows.Forms.Label lblTempFormula;
        private System.Windows.Forms.PictureBox pictureBox3DModel;
        private System.Windows.Forms.Label lblInfoPressure;
        private System.Windows.Forms.Label lblInfoVoltage;
        private System.Windows.Forms.Label lblInfoFlow;
        private System.Windows.Forms.Label lblInfoGas;
        private System.Windows.Forms.Label lblInfoTemp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Timer simulationTimer;
        private System.Windows.Forms.Timer analysisTimer;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.TextBox textBox7;
    }
}
