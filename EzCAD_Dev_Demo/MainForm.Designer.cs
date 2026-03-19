namespace EzCAD_Dev_Demo
{
    partial class Main_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main_Form));
            this.Config_gBox = new System.Windows.Forms.GroupBox();
            this.Label_Set = new System.Windows.Forms.Label();
            this.TextBox_Set = new System.Windows.Forms.TextBox();
            this.LabelFront = new System.Windows.Forms.Label();
            this.TextBox_Front = new System.Windows.Forms.TextBox();
            this.Get_Btn = new System.Windows.Forms.Button();
            this.TextBox_Get = new System.Windows.Forms.TextBox();
            this.Redline_btn = new System.Windows.Forms.Button();
            this.Preview_btn = new System.Windows.Forms.Button();
            this.Mark_btn = new System.Windows.Forms.Button();
            this.LabelChg = new System.Windows.Forms.Label();
            this.TextBox_Chg = new System.Windows.Forms.TextBox();
            this.Cancel_btn = new System.Windows.Forms.Button();
            this.PictureBox = new System.Windows.Forms.PictureBox();
            this.LabelFile = new System.Windows.Forms.Label();
            this.OpenFilebtn = new System.Windows.Forms.Button();
            this.FileNametBox = new System.Windows.Forms.TextBox();
            this.Config_gBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // Config_gBox
            // 
            this.Config_gBox.Controls.Add(this.Label_Set);
            this.Config_gBox.Controls.Add(this.TextBox_Set);
            this.Config_gBox.Controls.Add(this.LabelFront);
            this.Config_gBox.Controls.Add(this.TextBox_Front);
            this.Config_gBox.Controls.Add(this.Get_Btn);
            this.Config_gBox.Controls.Add(this.TextBox_Get);
            this.Config_gBox.Controls.Add(this.Redline_btn);
            this.Config_gBox.Controls.Add(this.Preview_btn);
            this.Config_gBox.Controls.Add(this.Mark_btn);
            this.Config_gBox.Controls.Add(this.LabelChg);
            this.Config_gBox.Controls.Add(this.TextBox_Chg);
            this.Config_gBox.Controls.Add(this.Cancel_btn);
            this.Config_gBox.Controls.Add(this.PictureBox);
            this.Config_gBox.Controls.Add(this.LabelFile);
            this.Config_gBox.Controls.Add(this.OpenFilebtn);
            this.Config_gBox.Controls.Add(this.FileNametBox);
            this.Config_gBox.Location = new System.Drawing.Point(10, 9);
            this.Config_gBox.Name = "Config_gBox";
            this.Config_gBox.Size = new System.Drawing.Size(814, 749);
            this.Config_gBox.TabIndex = 220;
            this.Config_gBox.TabStop = false;
            this.Config_gBox.Text = "参数配置";
            // 
            // Label_Set
            // 
            this.Label_Set.AutoSize = true;
            this.Label_Set.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Set.Location = new System.Drawing.Point(27, 173);
            this.Label_Set.Name = "Label_Set";
            this.Label_Set.Size = new System.Drawing.Size(137, 27);
            this.Label_Set.TabIndex = 233;
            this.Label_Set.Text = "要镭雕的数据:";
            // 
            // TextBox_Set
            // 
            this.TextBox_Set.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.TextBox_Set.Location = new System.Drawing.Point(170, 170);
            this.TextBox_Set.Name = "TextBox_Set";
            this.TextBox_Set.ReadOnly = true;
            this.TextBox_Set.Size = new System.Drawing.Size(611, 34);
            this.TextBox_Set.TabIndex = 232;
            this.TextBox_Set.Text = "变动数据或生成预览时自动更新";
            // 
            // LabelFront
            // 
            this.LabelFront.AutoSize = true;
            this.LabelFront.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelFront.Location = new System.Drawing.Point(27, 90);
            this.LabelFront.Name = "LabelFront";
            this.LabelFront.Size = new System.Drawing.Size(137, 27);
            this.LabelFront.TabIndex = 231;
            this.LabelFront.Text = "前缀固定文本:";
            // 
            // TextBox_Front
            // 
            this.TextBox_Front.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.TextBox_Front.Location = new System.Drawing.Point(170, 87);
            this.TextBox_Front.Name = "TextBox_Front";
            this.TextBox_Front.Size = new System.Drawing.Size(611, 34);
            this.TextBox_Front.TabIndex = 230;
            this.TextBox_Front.Text = "Foxwell ";
            this.TextBox_Front.TextChanged += new System.EventHandler(this.TextBox_Front_TextChanged);
            // 
            // Get_Btn
            // 
            this.Get_Btn.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Get_Btn.Location = new System.Drawing.Point(630, 622);
            this.Get_Btn.Name = "Get_Btn";
            this.Get_Btn.Size = new System.Drawing.Size(151, 34);
            this.Get_Btn.TabIndex = 229;
            this.Get_Btn.Tag = "0";
            this.Get_Btn.Text = "回读字符";
            this.Get_Btn.UseVisualStyleBackColor = true;
            this.Get_Btn.Click += new System.EventHandler(this.Get_Btn_Click);
            // 
            // TextBox_Get
            // 
            this.TextBox_Get.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.TextBox_Get.Location = new System.Drawing.Point(32, 623);
            this.TextBox_Get.Name = "TextBox_Get";
            this.TextBox_Get.ReadOnly = true;
            this.TextBox_Get.Size = new System.Drawing.Size(592, 34);
            this.TextBox_Get.TabIndex = 228;
            this.TextBox_Get.Text = "点击回读按钮更新";
            // 
            // Redline_btn
            // 
            this.Redline_btn.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Redline_btn.Location = new System.Drawing.Point(468, 217);
            this.Redline_btn.Name = "Redline_btn";
            this.Redline_btn.Size = new System.Drawing.Size(166, 54);
            this.Redline_btn.TabIndex = 227;
            this.Redline_btn.Tag = "0";
            this.Redline_btn.Text = "红光对标";
            this.Redline_btn.UseVisualStyleBackColor = true;
            this.Redline_btn.Click += new System.EventHandler(this.Redline_btn_Click);
            // 
            // Preview_btn
            // 
            this.Preview_btn.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Preview_btn.Location = new System.Drawing.Point(115, 217);
            this.Preview_btn.Name = "Preview_btn";
            this.Preview_btn.Size = new System.Drawing.Size(166, 54);
            this.Preview_btn.TabIndex = 226;
            this.Preview_btn.Tag = "0";
            this.Preview_btn.Text = "生成预览";
            this.Preview_btn.UseVisualStyleBackColor = true;
            this.Preview_btn.Click += new System.EventHandler(this.Preview_btn_Click);
            // 
            // Mark_btn
            // 
            this.Mark_btn.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Mark_btn.Location = new System.Drawing.Point(115, 681);
            this.Mark_btn.Name = "Mark_btn";
            this.Mark_btn.Size = new System.Drawing.Size(166, 54);
            this.Mark_btn.TabIndex = 225;
            this.Mark_btn.Tag = "0";
            this.Mark_btn.Text = "启动雕刻";
            this.Mark_btn.UseVisualStyleBackColor = true;
            this.Mark_btn.Click += new System.EventHandler(this.Mark_btn_Click);
            // 
            // LabelChg
            // 
            this.LabelChg.AutoSize = true;
            this.LabelChg.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelChg.Location = new System.Drawing.Point(27, 130);
            this.LabelChg.Name = "LabelChg";
            this.LabelChg.Size = new System.Drawing.Size(137, 27);
            this.LabelChg.TabIndex = 224;
            this.LabelChg.Text = "要变动的文本:";
            // 
            // TextBox_Chg
            // 
            this.TextBox_Chg.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.TextBox_Chg.Location = new System.Drawing.Point(170, 127);
            this.TextBox_Chg.Name = "TextBox_Chg";
            this.TextBox_Chg.Size = new System.Drawing.Size(611, 34);
            this.TextBox_Chg.TabIndex = 223;
            this.TextBox_Chg.Text = "ChangeText";
            this.TextBox_Chg.TextChanged += new System.EventHandler(this.TextBox_Chg_TextChanged);
            // 
            // Cancel_btn
            // 
            this.Cancel_btn.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Cancel_btn.Location = new System.Drawing.Point(468, 681);
            this.Cancel_btn.Name = "Cancel_btn";
            this.Cancel_btn.Size = new System.Drawing.Size(166, 54);
            this.Cancel_btn.TabIndex = 222;
            this.Cancel_btn.Tag = "0";
            this.Cancel_btn.Text = "取消雕刻";
            this.Cancel_btn.UseVisualStyleBackColor = true;
            this.Cancel_btn.Click += new System.EventHandler(this.Cancel_btn_Click);
            // 
            // PictureBox
            // 
            this.PictureBox.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.PictureBox.Location = new System.Drawing.Point(32, 286);
            this.PictureBox.Name = "PictureBox";
            this.PictureBox.Size = new System.Drawing.Size(749, 320);
            this.PictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.PictureBox.TabIndex = 33;
            this.PictureBox.TabStop = false;
            // 
            // LabelFile
            // 
            this.LabelFile.AutoSize = true;
            this.LabelFile.Location = new System.Drawing.Point(27, 33);
            this.LabelFile.Name = "LabelFile";
            this.LabelFile.Size = new System.Drawing.Size(89, 12);
            this.LabelFile.TabIndex = 32;
            this.LabelFile.Text = "选择丝印文件：";
            // 
            // OpenFilebtn
            // 
            this.OpenFilebtn.Font = new System.Drawing.Font("黑体", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.OpenFilebtn.Location = new System.Drawing.Point(749, 52);
            this.OpenFilebtn.Name = "OpenFilebtn";
            this.OpenFilebtn.Size = new System.Drawing.Size(32, 21);
            this.OpenFilebtn.TabIndex = 1;
            this.OpenFilebtn.Text = "...";
            this.OpenFilebtn.UseVisualStyleBackColor = true;
            this.OpenFilebtn.Click += new System.EventHandler(this.OpenFilebtn_Click);
            // 
            // FileNametBox
            // 
            this.FileNametBox.Location = new System.Drawing.Point(21, 52);
            this.FileNametBox.Name = "FileNametBox";
            this.FileNametBox.Size = new System.Drawing.Size(722, 21);
            this.FileNametBox.TabIndex = 0;
            // 
            // Main_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(836, 770);
            this.Controls.Add(this.Config_gBox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Main_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EzCad Dev Demo";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ScinanLaserForm_FormClosed);
            this.Load += new System.EventHandler(this.Form_Load);
            this.Config_gBox.ResumeLayout(false);
            this.Config_gBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox Config_gBox;
        private System.Windows.Forms.Label LabelFile;
        private System.Windows.Forms.Button OpenFilebtn;
        private System.Windows.Forms.TextBox FileNametBox;
        public System.Windows.Forms.PictureBox PictureBox;
        private System.Windows.Forms.TextBox TextBox_Chg;
        private System.Windows.Forms.Button Cancel_btn;
        private System.Windows.Forms.Label LabelChg;
        private System.Windows.Forms.Button Redline_btn;
        private System.Windows.Forms.Button Preview_btn;
        private System.Windows.Forms.Button Mark_btn;
        private System.Windows.Forms.Button Get_Btn;
        private System.Windows.Forms.TextBox TextBox_Get;
        private System.Windows.Forms.Label LabelFront;
        private System.Windows.Forms.TextBox TextBox_Front;
        private System.Windows.Forms.Label Label_Set;
        private System.Windows.Forms.TextBox TextBox_Set;
    }
}