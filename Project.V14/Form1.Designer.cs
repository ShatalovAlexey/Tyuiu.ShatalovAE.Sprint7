namespace Project.V14
{
    partial class Form1
    {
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
            dataGridViewRoutes_SAE = new DataGridView();
            flowLayoutPanelInput_SAE = new FlowLayoutPanel();
            textBoxNumber_SAE = new TextBox();
            textBoxTransportType_SAE = new TextBox();
            textBoxTravelMinutes_SAE = new TextBox();
            buttonAddRoute_SAE = new Button();
            buttonEditRoute_SAE = new Button();
            textBoxSearch_SAE = new TextBox();
            textBoxFilter_SAE = new TextBox();
            panelStats_SAE = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRoutes_SAE).BeginInit();
            flowLayoutPanelInput_SAE.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewRoutes_SAE
            // 
            dataGridViewRoutes_SAE.AllowUserToAddRows = false;
            dataGridViewRoutes_SAE.AllowUserToDeleteRows = false;
            dataGridViewRoutes_SAE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRoutes_SAE.Dock = DockStyle.Fill;
            dataGridViewRoutes_SAE.Location = new Point(0, 68);
            dataGridViewRoutes_SAE.MultiSelect = false;
            dataGridViewRoutes_SAE.Name = "dataGridViewRoutes_SAE";
            dataGridViewRoutes_SAE.ReadOnly = true;
            dataGridViewRoutes_SAE.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRoutes_SAE.Size = new Size(1221, 296);
            dataGridViewRoutes_SAE.TabIndex = 0;
            // 
            // flowLayoutPanelInput_SAE
            // 
            flowLayoutPanelInput_SAE.Controls.Add(textBoxNumber_SAE);
            flowLayoutPanelInput_SAE.Controls.Add(textBoxTransportType_SAE);
            flowLayoutPanelInput_SAE.Controls.Add(textBoxTravelMinutes_SAE);
            flowLayoutPanelInput_SAE.Controls.Add(buttonAddRoute_SAE);
            flowLayoutPanelInput_SAE.Controls.Add(buttonEditRoute_SAE);
            flowLayoutPanelInput_SAE.Controls.Add(textBoxSearch_SAE);
            flowLayoutPanelInput_SAE.Controls.Add(textBoxFilter_SAE);
            flowLayoutPanelInput_SAE.Dock = DockStyle.Top;
            flowLayoutPanelInput_SAE.Location = new Point(0, 0);
            flowLayoutPanelInput_SAE.Name = "flowLayoutPanelInput_SAE";
            flowLayoutPanelInput_SAE.Size = new Size(1221, 68);
            flowLayoutPanelInput_SAE.TabIndex = 1;
            // 
            // textBoxNumber_SAE
            // 
            textBoxNumber_SAE.Location = new Point(3, 3);
            textBoxNumber_SAE.Name = "textBoxNumber_SAE";
            textBoxNumber_SAE.PlaceholderText = "Номер маршрута";
            textBoxNumber_SAE.Size = new Size(100, 23);
            textBoxNumber_SAE.TabIndex = 0;
            // 
            // textBoxTransportType_SAE
            // 
            textBoxTransportType_SAE.Location = new Point(109, 3);
            textBoxTransportType_SAE.Name = "textBoxTransportType_SAE";
            textBoxTransportType_SAE.PlaceholderText = "Вид транспорта";
            textBoxTransportType_SAE.Size = new Size(100, 23);
            textBoxTransportType_SAE.TabIndex = 1;
            textBoxTransportType_SAE.TextChanged += textBoxTransportType_SAE_TextChanged;
            // 
            // textBoxTravelMinutes_SAE
            // 
            textBoxTravelMinutes_SAE.Location = new Point(215, 3);
            textBoxTravelMinutes_SAE.Name = "textBoxTravelMinutes_SAE";
            textBoxTravelMinutes_SAE.PlaceholderText = "Время, мин";
            textBoxTravelMinutes_SAE.Size = new Size(100, 23);
            textBoxTravelMinutes_SAE.TabIndex = 2;
            textBoxTravelMinutes_SAE.TextChanged += textBoxTravelMinutes_SAE_TextChanged;
            // 
            // buttonAddRoute_SAE
            // 
            buttonAddRoute_SAE.Location = new Point(321, 3);
            buttonAddRoute_SAE.Name = "buttonAddRoute_SAE";
            buttonAddRoute_SAE.Size = new Size(75, 23);
            buttonAddRoute_SAE.TabIndex = 3;
            buttonAddRoute_SAE.Text = "Добавить";
            buttonAddRoute_SAE.UseVisualStyleBackColor = true;
            buttonAddRoute_SAE.Click += buttonAddRoute_SAE_Click;
            // 
            // buttonEditRoute_SAE
            // 
            buttonEditRoute_SAE.Location = new Point(402, 3);
            buttonEditRoute_SAE.Name = "buttonEditRoute_SAE";
            buttonEditRoute_SAE.Size = new Size(75, 23);
            buttonEditRoute_SAE.TabIndex = 2;
            buttonEditRoute_SAE.Text = "Изменить";
            buttonEditRoute_SAE.UseVisualStyleBackColor = true;
            buttonEditRoute_SAE.Click += buttonEditRoute_SAE_Click;
            // 
            // textBoxSearch_SAE
            // 
            textBoxSearch_SAE.Location = new Point(483, 3);
            textBoxSearch_SAE.Name = "textBoxSearch_SAE";
            textBoxSearch_SAE.PlaceholderText = "Поиск по номеру";
            textBoxSearch_SAE.Size = new Size(100, 23);
            textBoxSearch_SAE.TabIndex = 6;
            textBoxSearch_SAE.TextChanged += textBoxSearch_SAE_TextChanged;
            // 
            // textBoxFilter_SAE
            // 
            textBoxFilter_SAE.Location = new Point(589, 3);
            textBoxFilter_SAE.Name = "textBoxFilter_SAE";
            textBoxFilter_SAE.PlaceholderText = "Вид транспорта";
            textBoxFilter_SAE.Size = new Size(100, 23);
            textBoxFilter_SAE.TabIndex = 7;
            textBoxFilter_SAE.TextChanged += textBoxFilter_SAE_TextChanged;
            // 
            // panelStats_SAE
            // 
            panelStats_SAE.Dock = DockStyle.Bottom;
            panelStats_SAE.Location = new Point(0, 364);
            panelStats_SAE.Name = "panelStats_SAE";
            panelStats_SAE.Size = new Size(1221, 155);
            panelStats_SAE.TabIndex = 2;
            panelStats_SAE.Paint += panelStats_SAE_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1221, 519);
            Controls.Add(dataGridViewRoutes_SAE);
            Controls.Add(flowLayoutPanelInput_SAE);
            Controls.Add(panelStats_SAE);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewRoutes_SAE).EndInit();
            flowLayoutPanelInput_SAE.ResumeLayout(false);
            flowLayoutPanelInput_SAE.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewRoutes_SAE;
        private FlowLayoutPanel flowLayoutPanelInput_SAE;
        private TextBox textBoxNumber_SAE;
        private TextBox textBoxTransportType_SAE;
        private TextBox textBoxTravelMinutes_SAE;
        private Button buttonAddRoute_SAE;
        private Button buttonEditRoute_SAE;
        private TextBox textBoxSearch_SAE;
        private TextBox textBoxFilter_SAE;
        private Panel panelStats_SAE;
    }
}
