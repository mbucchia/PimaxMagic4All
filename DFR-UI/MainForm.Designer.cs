
namespace DFR_UI
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.log = new System.Windows.Forms.TextBox();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.appLabel = new System.Windows.Forms.Label();
            this.reattach = new System.Windows.Forms.Button();
            this.openXrLayerToggle = new System.Windows.Forms.Button();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.labelMode = new System.Windows.Forms.Label();
            this.frOff = new System.Windows.Forms.RadioButton();
            this.frMaximum = new System.Windows.Forms.RadioButton();
            this.frBalanced = new System.Windows.Forms.RadioButton();
            this.frMinimum = new System.Windows.Forms.RadioButton();
            this.frDebug = new System.Windows.Forms.RadioButton();
            this.invertYAxis = new System.Windows.Forms.CheckBox();
            this.forceFixed = new System.Windows.Forms.CheckBox();
            this.recordToggle = new System.Windows.Forms.Button();
            this.frameTimeLabel = new System.Windows.Forms.Label();
            this.updateButton = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.flowLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.log, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.flowLayoutPanel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.flowLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 56.18375F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 43.81625F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(533, 333);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // log
            // 
            this.log.Dock = System.Windows.Forms.DockStyle.Fill;
            this.log.Location = new System.Drawing.Point(3, 212);
            this.log.Multiline = true;
            this.log.Name = "log";
            this.log.ReadOnly = true;
            this.log.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.log.Size = new System.Drawing.Size(527, 118);
            this.log.TabIndex = 2;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.appLabel);
            this.flowLayoutPanel1.Controls.Add(this.reattach);
            this.flowLayoutPanel1.Controls.Add(this.openXrLayerToggle);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(2, 2);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(529, 46);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // appLabel
            // 
            this.appLabel.Location = new System.Drawing.Point(6, 3);
            this.appLabel.Margin = new System.Windows.Forms.Padding(6, 3, 3, 0);
            this.appLabel.Name = "appLabel";
            this.appLabel.Size = new System.Drawing.Size(300, 43);
            this.appLabel.TabIndex = 0;
            this.appLabel.Text = "No VR application is running";
            this.appLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // reattach
            // 
            this.reattach.Enabled = false;
            this.reattach.Location = new System.Drawing.Point(312, 3);
            this.reattach.Name = "reattach";
            this.reattach.Size = new System.Drawing.Size(130, 42);
            this.reattach.TabIndex = 1;
            this.reattach.Text = "Try Re-Attach";
            this.reattach.UseVisualStyleBackColor = true;
            this.reattach.Click += new System.EventHandler(this.reattach_Click);
            //
            // openXrLayerToggle
            //
            this.openXrLayerToggle.Location = new System.Drawing.Point(448, 3);
            this.openXrLayerToggle.Name = "openXrLayerToggle";
            this.openXrLayerToggle.Size = new System.Drawing.Size(130, 42);
            this.openXrLayerToggle.TabIndex = 2;
            this.openXrLayerToggle.Text = "Enable OpenXR support";
            this.openXrLayerToggle.UseVisualStyleBackColor = true;
            this.openXrLayerToggle.Click += new System.EventHandler(this.openXrLayerToggle_Click);
            //
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.Controls.Add(this.labelMode);
            this.flowLayoutPanel2.Controls.Add(this.frOff);
            this.flowLayoutPanel2.Controls.Add(this.frMaximum);
            this.flowLayoutPanel2.Controls.Add(this.frBalanced);
            this.flowLayoutPanel2.Controls.Add(this.frMinimum);
            this.flowLayoutPanel2.Controls.Add(this.frDebug);
            this.flowLayoutPanel2.Controls.Add(this.invertYAxis);
            this.flowLayoutPanel2.Controls.Add(this.forceFixed);
            this.flowLayoutPanel2.Controls.Add(this.recordToggle);
            this.flowLayoutPanel2.Controls.Add(this.frameTimeLabel);
            this.flowLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(2, 52);
            this.flowLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(529, 155);
            this.flowLayoutPanel2.TabIndex = 1;
            // 
            // labelMode
            // 
            this.labelMode.AutoSize = true;
            this.labelMode.Enabled = false;
            this.flowLayoutPanel2.SetFlowBreak(this.labelMode, true);
            this.labelMode.Location = new System.Drawing.Point(2, 4);
            this.labelMode.Margin = new System.Windows.Forms.Padding(2, 4, 2, 0);
            this.labelMode.Name = "labelMode";
            this.labelMode.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.labelMode.Size = new System.Drawing.Size(136, 19);
            this.labelMode.TabIndex = 0;
            this.labelMode.Text = "Foveated Rendering mode:";
            // 
            // frOff
            // 
            this.frOff.Enabled = false;
            this.frOff.Location = new System.Drawing.Point(10, 25);
            this.frOff.Margin = new System.Windows.Forms.Padding(10, 2, 2, 2);
            this.frOff.Name = "frOff";
            this.frOff.Size = new System.Drawing.Size(74, 16);
            this.frOff.TabIndex = 1;
            this.frOff.TabStop = true;
            this.frOff.Text = "Off";
            this.frOff.UseVisualStyleBackColor = true;
            this.frOff.CheckedChanged += new System.EventHandler(this.frOff_CheckedChanged);
            // 
            // frMaximum
            // 
            this.frMaximum.Enabled = false;
            this.frMaximum.Location = new System.Drawing.Point(88, 25);
            this.frMaximum.Margin = new System.Windows.Forms.Padding(2);
            this.frMaximum.Name = "frMaximum";
            this.frMaximum.Size = new System.Drawing.Size(74, 16);
            this.frMaximum.TabIndex = 2;
            this.frMaximum.TabStop = true;
            this.frMaximum.Text = "Maximum";
            this.frMaximum.UseVisualStyleBackColor = true;
            this.frMaximum.CheckedChanged += new System.EventHandler(this.frMaximum_CheckedChanged);
            // 
            // frBalanced
            // 
            this.frBalanced.Enabled = false;
            this.frBalanced.Location = new System.Drawing.Point(166, 25);
            this.frBalanced.Margin = new System.Windows.Forms.Padding(2);
            this.frBalanced.Name = "frBalanced";
            this.frBalanced.Size = new System.Drawing.Size(74, 16);
            this.frBalanced.TabIndex = 3;
            this.frBalanced.TabStop = true;
            this.frBalanced.Text = "Balanced";
            this.frBalanced.UseVisualStyleBackColor = true;
            this.frBalanced.CheckedChanged += new System.EventHandler(this.frBalanced_CheckedChanged);
            // 
            // frMinimum
            // 
            this.frMinimum.Enabled = false;
            this.frMinimum.Location = new System.Drawing.Point(244, 25);
            this.frMinimum.Margin = new System.Windows.Forms.Padding(2);
            this.frMinimum.Name = "frMinimum";
            this.frMinimum.Size = new System.Drawing.Size(74, 16);
            this.frMinimum.TabIndex = 4;
            this.frMinimum.TabStop = true;
            this.frMinimum.Text = "Minimum";
            this.frMinimum.UseVisualStyleBackColor = true;
            this.frMinimum.CheckedChanged += new System.EventHandler(this.frMinimum_CheckedChanged);
            // 
            // frDebug
            // 
            this.frDebug.AutoSize = true;
            this.frDebug.Enabled = false;
            this.frDebug.Location = new System.Drawing.Point(322, 25);
            this.frDebug.Margin = new System.Windows.Forms.Padding(2);
            this.frDebug.Name = "frDebug";
            this.frDebug.Padding = new System.Windows.Forms.Padding(33, 0, 0, 0);
            this.frDebug.Size = new System.Drawing.Size(120, 17);
            this.frDebug.TabIndex = 5;
            this.frDebug.TabStop = true;
            this.frDebug.Text = "Debug Mode";
            this.frDebug.UseVisualStyleBackColor = true;
            this.frDebug.CheckedChanged += new System.EventHandler(this.frDebug_CheckedChanged);
            // 
            // invertYAxis
            // 
            this.invertYAxis.AutoSize = true;
            this.invertYAxis.Enabled = false;
            this.flowLayoutPanel2.SetFlowBreak(this.invertYAxis, true);
            this.invertYAxis.Location = new System.Drawing.Point(10, 52);
            this.invertYAxis.Margin = new System.Windows.Forms.Padding(10, 8, 3, 3);
            this.invertYAxis.Name = "invertYAxis";
            this.invertYAxis.Size = new System.Drawing.Size(317, 17);
            this.invertYAxis.TabIndex = 6;
            this.invertYAxis.Text = "Invert vertical axis (corrects eye tracking in some applications)";
            this.invertYAxis.UseVisualStyleBackColor = true;
            this.invertYAxis.CheckedChanged += new System.EventHandler(this.invertYAxis_CheckedChanged);
            // 
            // forceFixed
            // 
            this.forceFixed.AutoSize = true;
            this.forceFixed.Enabled = false;
            this.flowLayoutPanel2.SetFlowBreak(this.forceFixed, true);
            this.forceFixed.Location = new System.Drawing.Point(10, 80);
            this.forceFixed.Margin = new System.Windows.Forms.Padding(10, 8, 3, 3);
            this.forceFixed.Name = "forceFixed";
            this.forceFixed.Size = new System.Drawing.Size(202, 17);
            this.forceFixed.TabIndex = 7;
            this.forceFixed.Text = "Ignore eye tracking (when supported)";
            this.forceFixed.UseVisualStyleBackColor = true;
            this.forceFixed.CheckedChanged += new System.EventHandler(this.forceFixed_CheckedChanged);
            // 
            // recordToggle
            // 
            this.recordToggle.Enabled = false;
            this.recordToggle.Location = new System.Drawing.Point(10, 108);
            this.recordToggle.Margin = new System.Windows.Forms.Padding(10, 8, 3, 0);
            this.recordToggle.Name = "recordToggle";
            this.recordToggle.Size = new System.Drawing.Size(110, 26);
            this.recordToggle.TabIndex = 8;
            this.recordToggle.Text = "Record to CSV...";
            this.recordToggle.UseVisualStyleBackColor = true;
            this.recordToggle.Click += new System.EventHandler(this.recordToggle_Click);
            // 
            // frameTimeLabel
            // 
            this.frameTimeLabel.AutoSize = true;
            this.flowLayoutPanel2.SetFlowBreak(this.frameTimeLabel, true);
            this.frameTimeLabel.Location = new System.Drawing.Point(129, 108);
            this.frameTimeLabel.Margin = new System.Windows.Forms.Padding(6, 8, 3, 0);
            this.frameTimeLabel.Name = "frameTimeLabel";
            this.frameTimeLabel.Size = new System.Drawing.Size(0, 13);
            this.frameTimeLabel.TabIndex = 9;
            // 
            // updateButton
            // 
            this.updateButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.updateButton.Location = new System.Drawing.Point(389, 122);
            this.updateButton.Name = "updateButton";
            this.updateButton.Size = new System.Drawing.Size(134, 26);
            this.updateButton.TabIndex = 1;
            this.updateButton.UseVisualStyleBackColor = true;
            this.updateButton.Visible = false;
            this.updateButton.Click += new System.EventHandler(this.updateButton_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(533, 333);
            this.Controls.Add(this.updateButton);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "PimaxMagic4All - Foveated Rendering Utility";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel2.ResumeLayout(false);
            this.flowLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.Label labelMode;
        private System.Windows.Forms.RadioButton frOff;
        private System.Windows.Forms.RadioButton frMaximum;
        private System.Windows.Forms.RadioButton frBalanced;
        private System.Windows.Forms.RadioButton frMinimum;
        private System.Windows.Forms.RadioButton frDebug;
        private System.Windows.Forms.Label appLabel;
        private System.Windows.Forms.Button reattach;
        private System.Windows.Forms.Button openXrLayerToggle;
        private System.Windows.Forms.TextBox log;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.CheckBox forceFixed;
        private System.Windows.Forms.Button recordToggle;
        private System.Windows.Forms.Label frameTimeLabel;
        private System.Windows.Forms.Button updateButton;
        private System.Windows.Forms.CheckBox invertYAxis;
    }
}

