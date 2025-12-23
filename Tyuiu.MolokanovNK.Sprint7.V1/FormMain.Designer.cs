
namespace Tyuiu.MolokanovNK.Sprint7.V1
{
    partial class FormMain_MNK
    {
        private const ContentAlignment middleCenter = ContentAlignment.MiddleCenter;

        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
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

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panelSearchCar_MNK = new Panel();
            buttonGuide_MNK = new Button();
            buttonHelp_MNK = new Button();
            buttonSearch_MNK = new Button();
            textBoxSearch_MNK = new TextBox();
            labelSearch_MNK = new Label();
            panelControl_MNK = new Panel();
            buttonChart_MNK = new Button();
            buttonEdit_MNK = new Button();
            buttonAdd_MNK = new Button();
            buttonSave_MNK = new Button();
            buttonLoad_MNK = new Button();
            buttonDelete_MNK = new Button();
            labelControl_MNK = new Label();
            panelStats_MNK = new Panel();
            labelTotalPower_MNK = new Label();
            labelMaxPower_MNK = new Label();
            labelMinPower_MNK = new Label();
            labelAvgPower_MNK = new Label();
            labelCount_MNK = new Label();
            labelStatistics_MNK = new Label();
            chartStats_MNK = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridViewCars_MNK = new DataGridView();
            columnNumber_MNK = new DataGridViewTextBoxColumn();
            columnBrand_MNK = new DataGridViewTextBoxColumn();
            columnPower_MNK = new DataGridViewTextBoxColumn();
            columnColor_MNK = new DataGridViewTextBoxColumn();
            panelFilter_MNK = new Panel();
            buttonSort_MNK = new Button();
            buttonDoneFilter_MNK = new Button();
            buttonReset_MNK = new Button();
            labelFilter_MNK = new Label();
            comboBoxFilter_MNK = new ComboBox();
            statusStrip_MNK = new StatusStrip();
            toolStripStatusLabel_MNK = new ToolStripStatusLabel();
            comboBoxSort_MNK = new ComboBox();
            labelSort_MNK = new Label();
            openFileDialog_MNK = new OpenFileDialog();
            saveFileDialog_MNK = new SaveFileDialog();
            toolTipButton_MNK = new ToolTip(components);
            panelSearchCar_MNK.SuspendLayout();
            panelControl_MNK.SuspendLayout();
            panelStats_MNK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartStats_MNK).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCars_MNK).BeginInit();
            panelFilter_MNK.SuspendLayout();
            statusStrip_MNK.SuspendLayout();
            SuspendLayout();
            // 
            // panelSearchCar_MNK
            // 
            panelSearchCar_MNK.BackColor = SystemColors.ButtonFace;
            panelSearchCar_MNK.Controls.Add(buttonGuide_MNK);
            panelSearchCar_MNK.Controls.Add(buttonHelp_MNK);
            panelSearchCar_MNK.Controls.Add(buttonSearch_MNK);
            panelSearchCar_MNK.Controls.Add(textBoxSearch_MNK);
            panelSearchCar_MNK.Controls.Add(labelSearch_MNK);
            panelSearchCar_MNK.Dock = DockStyle.Top;
            panelSearchCar_MNK.Location = new Point(0, 0);
            panelSearchCar_MNK.Name = "panelSearchCar_MNK";
            panelSearchCar_MNK.Size = new Size(1018, 60);
            panelSearchCar_MNK.TabIndex = 0;
            // 
            // buttonGuide_MNK
            // 
            buttonGuide_MNK.BackColor = SystemColors.ButtonFace;
            buttonGuide_MNK.Dock = DockStyle.Right;
            buttonGuide_MNK.Image = Properties.Resources.information;
            buttonGuide_MNK.Location = new Point(868, 0);
            buttonGuide_MNK.Name = "buttonGuide_MNK";
            buttonGuide_MNK.Size = new Size(75, 60);
            buttonGuide_MNK.TabIndex = 10;
            toolTipButton_MNK.SetToolTip(buttonGuide_MNK, "О программе");
            buttonGuide_MNK.UseVisualStyleBackColor = false;
            buttonGuide_MNK.Click += buttonGuide_MNK_Click;
            // 
            // buttonHelp_MNK
            // 
            buttonHelp_MNK.BackColor = SystemColors.ButtonFace;
            buttonHelp_MNK.Dock = DockStyle.Right;
            buttonHelp_MNK.Image = Properties.Resources.help;
            buttonHelp_MNK.Location = new Point(943, 0);
            buttonHelp_MNK.Name = "buttonHelp_MNK";
            buttonHelp_MNK.Size = new Size(75, 60);
            buttonHelp_MNK.TabIndex = 9;
            toolTipButton_MNK.SetToolTip(buttonHelp_MNK, "Справка");
            buttonHelp_MNK.UseVisualStyleBackColor = false;
            buttonHelp_MNK.Click += buttonHelp_MNK_Click;
            // 
            // buttonSearch_MNK
            // 
            buttonSearch_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            buttonSearch_MNK.Location = new Point(464, 6);
            buttonSearch_MNK.Name = "buttonSearch_MNK";
            buttonSearch_MNK.Size = new Size(75, 23);
            buttonSearch_MNK.TabIndex = 2;
            buttonSearch_MNK.Text = "Найти";
            toolTipButton_MNK.SetToolTip(buttonSearch_MNK, "Поиск по всем полям");
            buttonSearch_MNK.UseVisualStyleBackColor = true;
            buttonSearch_MNK.Click += buttonSearch_MNK_Click;
            // 
            // textBoxSearch_MNK
            // 
            textBoxSearch_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSearch_MNK.Location = new Point(124, 6);
            textBoxSearch_MNK.Multiline = true;
            textBoxSearch_MNK.Name = "textBoxSearch_MNK";
            textBoxSearch_MNK.Size = new Size(334, 23);
            textBoxSearch_MNK.TabIndex = 1;
            // 
            // labelSearch_MNK
            // 
            labelSearch_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            labelSearch_MNK.AutoSize = true;
            labelSearch_MNK.Location = new Point(12, 9);
            labelSearch_MNK.Name = "labelSearch_MNK";
            labelSearch_MNK.Size = new Size(115, 15);
            labelSearch_MNK.TabIndex = 0;
            labelSearch_MNK.Text = "Поиск автомобиля:";
            // 
            // panelControl_MNK
            // 
            panelControl_MNK.BorderStyle = BorderStyle.FixedSingle;
            panelControl_MNK.Controls.Add(buttonChart_MNK);
            panelControl_MNK.Controls.Add(buttonEdit_MNK);
            panelControl_MNK.Controls.Add(buttonAdd_MNK);
            panelControl_MNK.Controls.Add(buttonSave_MNK);
            panelControl_MNK.Controls.Add(buttonLoad_MNK);
            panelControl_MNK.Controls.Add(buttonDelete_MNK);
            panelControl_MNK.Controls.Add(labelControl_MNK);
            panelControl_MNK.Dock = DockStyle.Left;
            panelControl_MNK.Location = new Point(0, 60);
            panelControl_MNK.Name = "panelControl_MNK";
            panelControl_MNK.Size = new Size(250, 454);
            panelControl_MNK.TabIndex = 1;
            // 
            // buttonChart_MNK
            // 
            buttonChart_MNK.BackColor = SystemColors.ButtonFace;
            buttonChart_MNK.Image = Properties.Resources.chart_bar1;
            buttonChart_MNK.Location = new Point(0, 312);
            buttonChart_MNK.Name = "buttonChart_MNK";
            buttonChart_MNK.Size = new Size(75, 55);
            buttonChart_MNK.TabIndex = 9;
            toolTipButton_MNK.SetToolTip(buttonChart_MNK, "Заполнить график");
            buttonChart_MNK.UseVisualStyleBackColor = false;
            buttonChart_MNK.Click += buttonChart_MNK_Click;
            // 
            // buttonEdit_MNK
            // 
            buttonEdit_MNK.BackColor = SystemColors.ButtonFace;
            buttonEdit_MNK.Image = Properties.Resources.pencil;
            buttonEdit_MNK.Location = new Point(0, 92);
            buttonEdit_MNK.Name = "buttonEdit_MNK";
            buttonEdit_MNK.Size = new Size(75, 52);
            buttonEdit_MNK.TabIndex = 8;
            toolTipButton_MNK.SetToolTip(buttonEdit_MNK, "Редактирование");
            buttonEdit_MNK.UseVisualStyleBackColor = false;
            buttonEdit_MNK.Click += buttonEdit_MNK_Click;
            // 
            // buttonAdd_MNK
            // 
            buttonAdd_MNK.BackColor = SystemColors.ButtonFace;
            buttonAdd_MNK.Image = Properties.Resources.add;
            buttonAdd_MNK.Location = new Point(0, 39);
            buttonAdd_MNK.Name = "buttonAdd_MNK";
            buttonAdd_MNK.Size = new Size(75, 52);
            buttonAdd_MNK.TabIndex = 7;
            toolTipButton_MNK.SetToolTip(buttonAdd_MNK, "Добавить автомобиль");
            buttonAdd_MNK.UseVisualStyleBackColor = false;
            buttonAdd_MNK.Click += buttonAdd_MNK_Click;
            // 
            // buttonSave_MNK
            // 
            buttonSave_MNK.BackColor = SystemColors.ButtonFace;
            buttonSave_MNK.Image = Properties.Resources.disk;
            buttonSave_MNK.Location = new Point(0, 254);
            buttonSave_MNK.Name = "buttonSave_MNK";
            buttonSave_MNK.Size = new Size(75, 52);
            buttonSave_MNK.TabIndex = 5;
            toolTipButton_MNK.SetToolTip(buttonSave_MNK, "Сохранить в CSV");
            buttonSave_MNK.UseVisualStyleBackColor = false;
            buttonSave_MNK.Click += buttonSave_MNK_Click;
            // 
            // buttonLoad_MNK
            // 
            buttonLoad_MNK.BackColor = SystemColors.ButtonFace;
            buttonLoad_MNK.Image = Properties.Resources.folder;
            buttonLoad_MNK.Location = new Point(0, 201);
            buttonLoad_MNK.Name = "buttonLoad_MNK";
            buttonLoad_MNK.Size = new Size(75, 52);
            buttonLoad_MNK.TabIndex = 4;
            toolTipButton_MNK.SetToolTip(buttonLoad_MNK, "Открыть CSV файл");
            buttonLoad_MNK.UseVisualStyleBackColor = false;
            buttonLoad_MNK.Click += buttonOpenFile_MNK_Click;
            // 
            // buttonDelete_MNK
            // 
            buttonDelete_MNK.BackColor = SystemColors.ButtonFace;
            buttonDelete_MNK.Image = Properties.Resources.cross;
            buttonDelete_MNK.Location = new Point(0, 146);
            buttonDelete_MNK.Name = "buttonDelete_MNK";
            buttonDelete_MNK.Size = new Size(75, 52);
            buttonDelete_MNK.TabIndex = 3;
            toolTipButton_MNK.SetToolTip(buttonDelete_MNK, "Удалить выбранный");
            buttonDelete_MNK.UseVisualStyleBackColor = false;
            buttonDelete_MNK.Click += buttonDelete_MNK_Click;
            // 
            // labelControl_MNK
            // 
            labelControl_MNK.AutoSize = true;
            labelControl_MNK.BackColor = Color.LightBlue;
            labelControl_MNK.Dock = DockStyle.Top;
            labelControl_MNK.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelControl_MNK.Location = new Point(0, 0);
            labelControl_MNK.Name = "labelControl_MNK";
            labelControl_MNK.Size = new Size(196, 20);
            labelControl_MNK.TabIndex = 0;
            labelControl_MNK.Text = "УПРАВЛЕНИЕ ДАННЫМИ";
            labelControl_MNK.Click += labelControl_MNK_Click;
            // 
            // panelStats_MNK
            // 
            panelStats_MNK.BorderStyle = BorderStyle.FixedSingle;
            panelStats_MNK.Controls.Add(labelTotalPower_MNK);
            panelStats_MNK.Controls.Add(labelMaxPower_MNK);
            panelStats_MNK.Controls.Add(labelMinPower_MNK);
            panelStats_MNK.Controls.Add(labelAvgPower_MNK);
            panelStats_MNK.Controls.Add(labelCount_MNK);
            panelStats_MNK.Controls.Add(labelStatistics_MNK);
            panelStats_MNK.Dock = DockStyle.Right;
            panelStats_MNK.Location = new Point(718, 60);
            panelStats_MNK.Name = "panelStats_MNK";
            panelStats_MNK.Size = new Size(300, 454);
            panelStats_MNK.TabIndex = 2;
            panelStats_MNK.Paint += panelStats_MNK_Paint;
            // 
            // labelTotalPower_MNK
            // 
            labelTotalPower_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            labelTotalPower_MNK.AutoSize = true;
            labelTotalPower_MNK.Location = new Point(3, 165);
            labelTotalPower_MNK.Name = "labelTotalPower_MNK";
            labelTotalPower_MNK.Size = new Size(110, 15);
            labelTotalPower_MNK.TabIndex = 5;
            labelTotalPower_MNK.Text = "Общая мощность:";
            // 
            // labelMaxPower_MNK
            // 
            labelMaxPower_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            labelMaxPower_MNK.AutoSize = true;
            labelMaxPower_MNK.Location = new Point(3, 140);
            labelMaxPower_MNK.Name = "labelMaxPower_MNK";
            labelMaxPower_MNK.Size = new Size(93, 15);
            labelMaxPower_MNK.TabIndex = 4;
            labelMaxPower_MNK.Text = "Максимальная:";
            // 
            // labelMinPower_MNK
            // 
            labelMinPower_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            labelMinPower_MNK.AutoSize = true;
            labelMinPower_MNK.Location = new Point(3, 111);
            labelMinPower_MNK.Name = "labelMinPower_MNK";
            labelMinPower_MNK.Size = new Size(89, 15);
            labelMinPower_MNK.TabIndex = 3;
            labelMinPower_MNK.Text = "Минимальная:";
            // 
            // labelAvgPower_MNK
            // 
            labelAvgPower_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            labelAvgPower_MNK.AutoSize = true;
            labelAvgPower_MNK.Location = new Point(3, 82);
            labelAvgPower_MNK.Name = "labelAvgPower_MNK";
            labelAvgPower_MNK.Size = new Size(117, 15);
            labelAvgPower_MNK.TabIndex = 2;
            labelAvgPower_MNK.Text = "Средняя мощность:";
            // 
            // labelCount_MNK
            // 
            labelCount_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            labelCount_MNK.AutoSize = true;
            labelCount_MNK.Location = new Point(3, 55);
            labelCount_MNK.Name = "labelCount_MNK";
            labelCount_MNK.Size = new Size(102, 15);
            labelCount_MNK.TabIndex = 1;
            labelCount_MNK.Text = "Количество авто:";
            // 
            // labelStatistics_MNK
            // 
            labelStatistics_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            labelStatistics_MNK.AutoSize = true;
            labelStatistics_MNK.BackColor = Color.LightGreen;
            labelStatistics_MNK.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelStatistics_MNK.Location = new Point(0, 0);
            labelStatistics_MNK.Name = "labelStatistics_MNK";
            labelStatistics_MNK.Size = new Size(108, 20);
            labelStatistics_MNK.TabIndex = 0;
            labelStatistics_MNK.Text = "СТАТИСТИКА";
            // 
            // chartStats_MNK
            // 
            chartArea1.Name = "ChartArea1";
            chartStats_MNK.ChartAreas.Add(chartArea1);
            chartStats_MNK.Dock = DockStyle.Bottom;
            legend1.Name = "Legend1";
            chartStats_MNK.Legends.Add(legend1);
            chartStats_MNK.Location = new Point(250, 336);
            chartStats_MNK.Name = "chartStats_MNK";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartStats_MNK.Series.Add(series1);
            chartStats_MNK.Size = new Size(468, 178);
            chartStats_MNK.TabIndex = 3;
            chartStats_MNK.Text = "Характеристики машин";
            chartStats_MNK.Click += chartStats_MNK_Click;
            // 
            // dataGridViewCars_MNK
            // 
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCars_MNK.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCars_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.SteelBlue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridViewCars_MNK.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewCars_MNK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCars_MNK.Columns.AddRange(new DataGridViewColumn[] { columnNumber_MNK, columnBrand_MNK, columnPower_MNK, columnColor_MNK });
            dataGridViewCars_MNK.GridColor = Color.LightGray;
            dataGridViewCars_MNK.Location = new Point(250, 60);
            dataGridViewCars_MNK.Name = "dataGridViewCars_MNK";
            dataGridViewCars_MNK.ReadOnly = true;
            dataGridViewCars_MNK.RowHeadersVisible = false;
            dataGridViewCars_MNK.Size = new Size(468, 277);
            dataGridViewCars_MNK.TabIndex = 4;
            dataGridViewCars_MNK.CellContentClick += dataGridViewCars_MNK_CellContentClick;
            // 
            // columnNumber_MNK
            // 
            columnNumber_MNK.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnNumber_MNK.HeaderText = "Номер";
            columnNumber_MNK.Name = "columnNumber_MNK";
            columnNumber_MNK.ReadOnly = true;
            // 
            // columnBrand_MNK
            // 
            columnBrand_MNK.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnBrand_MNK.HeaderText = "Марка";
            columnBrand_MNK.Name = "columnBrand_MNK";
            columnBrand_MNK.ReadOnly = true;
            // 
            // columnPower_MNK
            // 
            columnPower_MNK.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnPower_MNK.HeaderText = "Мощность";
            columnPower_MNK.Name = "columnPower_MNK";
            columnPower_MNK.ReadOnly = true;
            // 
            // columnColor_MNK
            // 
            columnColor_MNK.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            columnColor_MNK.HeaderText = "Цвет";
            columnColor_MNK.Name = "columnColor_MNK";
            columnColor_MNK.ReadOnly = true;
            // 
            // panelFilter_MNK
            // 
            panelFilter_MNK.BorderStyle = BorderStyle.FixedSingle;
            panelFilter_MNK.Controls.Add(buttonSort_MNK);
            panelFilter_MNK.Controls.Add(buttonDoneFilter_MNK);
            panelFilter_MNK.Controls.Add(buttonReset_MNK);
            panelFilter_MNK.Controls.Add(labelFilter_MNK);
            panelFilter_MNK.Controls.Add(comboBoxFilter_MNK);
            panelFilter_MNK.Controls.Add(statusStrip_MNK);
            panelFilter_MNK.Controls.Add(comboBoxSort_MNK);
            panelFilter_MNK.Controls.Add(labelSort_MNK);
            panelFilter_MNK.Dock = DockStyle.Bottom;
            panelFilter_MNK.Location = new Point(250, 211);
            panelFilter_MNK.Name = "panelFilter_MNK";
            panelFilter_MNK.Size = new Size(468, 125);
            panelFilter_MNK.TabIndex = 5;
            panelFilter_MNK.Paint += panelFilter_MNK_Paint;
            // 
            // buttonSort_MNK
            // 
            buttonSort_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            buttonSort_MNK.Location = new Point(290, 18);
            buttonSort_MNK.Name = "buttonSort_MNK";
            buttonSort_MNK.Size = new Size(153, 23);
            buttonSort_MNK.TabIndex = 8;
            buttonSort_MNK.Text = "Выполнить сортировку";
            buttonSort_MNK.UseVisualStyleBackColor = true;
            buttonSort_MNK.Click += buttonSort_MNK_Click;
            // 
            // buttonDoneFilter_MNK
            // 
            buttonDoneFilter_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDoneFilter_MNK.Location = new Point(290, 73);
            buttonDoneFilter_MNK.Name = "buttonDoneFilter_MNK";
            buttonDoneFilter_MNK.Size = new Size(153, 23);
            buttonDoneFilter_MNK.TabIndex = 7;
            buttonDoneFilter_MNK.Text = "Выполнить фильтрацию";
            buttonDoneFilter_MNK.UseVisualStyleBackColor = true;
            buttonDoneFilter_MNK.Click += buttonDoneFilter_MNK_Click;
            // 
            // buttonReset_MNK
            // 
            buttonReset_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            buttonReset_MNK.Location = new Point(290, 44);
            buttonReset_MNK.Name = "buttonReset_MNK";
            buttonReset_MNK.Size = new Size(154, 23);
            buttonReset_MNK.TabIndex = 6;
            buttonReset_MNK.Text = "Сбросить фильтры";
            buttonReset_MNK.UseVisualStyleBackColor = true;
            buttonReset_MNK.Click += buttonReset_MNK_Click;
            // 
            // labelFilter_MNK
            // 
            labelFilter_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            labelFilter_MNK.AutoSize = true;
            labelFilter_MNK.Location = new Point(4, 55);
            labelFilter_MNK.Name = "labelFilter_MNK";
            labelFilter_MNK.Size = new Size(69, 15);
            labelFilter_MNK.TabIndex = 5;
            labelFilter_MNK.Text = "Фильрация";
            labelFilter_MNK.Click += labelFilter_MNK_Click;
            // 
            // comboBoxFilter_MNK
            // 
            comboBoxFilter_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxFilter_MNK.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilter_MNK.FormattingEnabled = true;
            comboBoxFilter_MNK.Items.AddRange(new object[] { "Все", "Toyota ", "BMW", "Mercedes ", "Audi", "Honda", "Ford", "Chevrolet", "Volkswagen ", "Hyundai ", "Kia" });
            comboBoxFilter_MNK.Location = new Point(3, 73);
            comboBoxFilter_MNK.Name = "comboBoxFilter_MNK";
            comboBoxFilter_MNK.Size = new Size(150, 23);
            comboBoxFilter_MNK.TabIndex = 4;
            comboBoxFilter_MNK.SelectedIndexChanged += comboBoxFilter_MNK_SelectedIndexChanged;
            // 
            // statusStrip_MNK
            // 
            statusStrip_MNK.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel_MNK });
            statusStrip_MNK.Location = new Point(0, 99);
            statusStrip_MNK.Name = "statusStrip_MNK";
            statusStrip_MNK.Size = new Size(466, 24);
            statusStrip_MNK.TabIndex = 3;
            statusStrip_MNK.Text = "statusStrip1";
            statusStrip_MNK.ItemClicked += statusStrip_MNK_ItemClicked;
            // 
            // toolStripStatusLabel_MNK
            // 
            toolStripStatusLabel_MNK.BorderSides = ToolStripStatusLabelBorderSides.Right;
            toolStripStatusLabel_MNK.Name = "toolStripStatusLabel_MNK";
            toolStripStatusLabel_MNK.Size = new Size(137, 19);
            toolStripStatusLabel_MNK.Text = "Готово. Автомобилей: ";
            toolStripStatusLabel_MNK.TextAlign = ContentAlignment.MiddleLeft;
            toolStripStatusLabel_MNK.Click += toolStripStatusLabel_MNK_Click;
            // 
            // comboBoxSort_MNK
            // 
            comboBoxSort_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxSort_MNK.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSort_MNK.FormattingEnabled = true;
            comboBoxSort_MNK.Items.AddRange(new object[] { "По номеру (А-Я)", "По номеру (Я-А)", "По марке (А-Я)", "По марке (Я-А)", "По мощности (↑)", "По мощности (↓)", "По цвету (А-Я)", "По цвету (Я-А)" });
            comboBoxSort_MNK.Location = new Point(3, 18);
            comboBoxSort_MNK.Name = "comboBoxSort_MNK";
            comboBoxSort_MNK.Size = new Size(150, 23);
            comboBoxSort_MNK.TabIndex = 1;
            comboBoxSort_MNK.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // labelSort_MNK
            // 
            labelSort_MNK.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            labelSort_MNK.AutoSize = true;
            labelSort_MNK.Location = new Point(4, -1);
            labelSort_MNK.Name = "labelSort_MNK";
            labelSort_MNK.Size = new Size(73, 15);
            labelSort_MNK.TabIndex = 0;
            labelSort_MNK.Text = "Сортировка";
            // 
            // openFileDialog_MNK
            // 
            openFileDialog_MNK.FileName = "openFileDialog1";
            openFileDialog_MNK.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            // 
            // saveFileDialog_MNK
            // 
            saveFileDialog_MNK.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            // 
            // toolTipButton_MNK
            // 
            toolTipButton_MNK.IsBalloon = true;
            toolTipButton_MNK.Popup += toolTipButton_MNK_Popup;
            // 
            // FormMain_MNK
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1018, 514);
            Controls.Add(panelFilter_MNK);
            Controls.Add(dataGridViewCars_MNK);
            Controls.Add(chartStats_MNK);
            Controls.Add(panelStats_MNK);
            Controls.Add(panelControl_MNK);
            Controls.Add(panelSearchCar_MNK);
            MaximizeBox = false;
            Name = "FormMain_MNK";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Авторемонтные мастерские";
            Load += FormMain_Load;
            panelSearchCar_MNK.ResumeLayout(false);
            panelSearchCar_MNK.PerformLayout();
            panelControl_MNK.ResumeLayout(false);
            panelControl_MNK.PerformLayout();
            panelStats_MNK.ResumeLayout(false);
            panelStats_MNK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartStats_MNK).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCars_MNK).EndInit();
            panelFilter_MNK.ResumeLayout(false);
            panelFilter_MNK.PerformLayout();
            statusStrip_MNK.ResumeLayout(false);
            statusStrip_MNK.PerformLayout();
            ResumeLayout(false);
        }

        private void toolTipButton_MNK_Popup(object sender, PopupEventArgs e)
        {
            
        }

        private void chartStats_MNK_Click(object sender, EventArgs e)
        {
            
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            
        }

        private void buttonReset_MNK_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Сбрасываем текстовые поля поиска
                textBoxSearch_MNK.Text = "";
                textBoxSearch_MNK.Text = "";
                textBoxSearch_MNK.Text = "";
                

                // 2. Сбрасываем ComboBox фильтров
                if (comboBoxFilter_MNK != null)
                {
                    comboBoxFilter_MNK.SelectedIndex = -1;
                    comboBoxFilter_MNK.Text = "Все марки";
                }

                if (comboBoxFilter_MNK != null)
                {
                    comboBoxFilter_MNK.SelectedIndex = -1;
                    comboBoxFilter_MNK.Text = "Все цвета";
                }

                if (comboBoxSort_MNK != null)
                {
                    comboBoxSort_MNK.SelectedIndex = -1;
                    comboBoxSort_MNK.Text = "Без сортировки";
                }

                // 3. Перезагружаем исходные данные
                ds.Load(); // Перезагружаем из файла

                // 4. Обновляем таблицу
                dataGridViewCars_MNK.Rows.Clear();
                var cars = ds.GetAll();
                foreach (var car in cars)
                {
                    dataGridViewCars_MNK.Rows.Add(car.Number, car.Brand, car.Power, car.Color);
                }

                // 5. Обновляем статистику
                UpdateStatistics_MNK();

                // 6. Обновляем статус
                toolStripStatusLabel_MNK.Text = $"Сброс выполнен. Автомобилей: {cars.Count}";

                // 7. Оповещаем пользователя
                MessageBox.Show($"Все фильтры сброшены.\nПоказано {cars.Count} автомобилей",
                               "Сброс", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сбросе: {ex.Message}",
                               "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void panelFilter_MNK_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void labelControl_MNK_Click(object sender, EventArgs e)
        {
            
        }

        #endregion

        private Panel panelSearchCar_MNK;
        private TextBox textBoxSearch_MNK;
        private Label labelSearch_MNK;
        private Button buttonSearch_MNK;
        private Panel panelControl_MNK;
        private Label labelControl_MNK;
        private Button buttonEdit_MNK;
        private Button buttonAdd_MNK;
        private Button buttonSave_MNK;
        private Button buttonLoad_MNK;
        private Button buttonDelete_MNK;
        private Panel panelStats_MNK;
        private Label labelTotalPower_MNK;
        private Label labelMaxPower_MNK;
        private Label labelMinPower_MNK;
        private Label labelAvgPower_MNK;
        private Label labelCount_MNK;
        private Label labelStatistics_MNK;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStats_MNK;
        private DataGridView dataGridViewCars_MNK;
        private Panel panelFilter_MNK;
        private ComboBox comboBoxSort_MNK;
        private Label labelSort_MNK;
        private Button buttonApplyFilter_MNK;
        private StatusStrip statusStrip_MNK;
        private ToolStripStatusLabel toolStripStatusLabel_MNK;
        private ComboBox comboBoxFilter_MNK;
        private Label labelFilter_MNK;
        private Button buttonReset_MNK;
        private DataGridViewTextBoxColumn columnNumber_MNK;
        private DataGridViewTextBoxColumn columnBrand_MNK;
        private DataGridViewTextBoxColumn columnPower_MNK;
        private DataGridViewTextBoxColumn columnColor_MNK;
        private OpenFileDialog openFileDialog_MNK;
        private SaveFileDialog saveFileDialog_MNK;
        private Button buttonDoneFilter_MNK;
        private Button buttonSort_MNK;
        private Button buttonHelp_MNK;
        private ToolTip toolTipButton_MNK;
        private Button buttonGuide_MNK;
        private Button buttonChart_MNK;
    }
}
