namespace oop14 // Змінено на oop14 згідно з вашим проектом
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            this.comboBoxDrives = new System.Windows.Forms.ComboBox();
            this.txtPath = new System.Windows.Forms.TextBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.lstDirectories = new System.Windows.Forms.ListBox();
            this.lstFiles = new System.Windows.Forms.ListBox();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.pictureBoxPreview = new System.Windows.Forms.PictureBox();
            this.txtContent = new System.Windows.Forms.RichTextBox();

            // Панель для кнопок дій (Лабораторна №28)
            this.pnlActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCreateDir = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnMove = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAttributes = new System.Windows.Forms.Button();
            this.btnSaveFile = new System.Windows.Forms.Button();
            this.btnZip = new System.Windows.Forms.Button();
            this.btnUnzip = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).BeginInit();
            this.pnlActions.SuspendLayout();
            this.SuspendLayout();

            // comboBoxDrives
            this.comboBoxDrives.FormattingEnabled = true;
            this.comboBoxDrives.Location = new System.Drawing.Point(10, 11);
            this.comboBoxDrives.Name = "comboBoxDrives";
            this.comboBoxDrives.Size = new System.Drawing.Size(120, 21);
            this.comboBoxDrives.TabIndex = 0;
            this.comboBoxDrives.SelectedIndexChanged += new System.EventHandler(this.comboBoxDrives_SelectedIndexChanged);

            // btnBack
            this.btnBack.Location = new System.Drawing.Point(135, 10);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(40, 23);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "<";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // txtPath
            this.txtPath.Location = new System.Drawing.Point(180, 11);
            this.txtPath.Name = "txtPath";
            this.txtPath.ReadOnly = true;
            this.txtPath.Size = new System.Drawing.Size(600, 20);
            this.txtPath.TabIndex = 2;

            // lstDirectories (Відображення каталогів)
            this.lstDirectories.FormattingEnabled = true;
            this.lstDirectories.Location = new System.Drawing.Point(10, 45);
            this.lstDirectories.Name = "lstDirectories";
            this.lstDirectories.Size = new System.Drawing.Size(200, 150);
            this.lstDirectories.TabIndex = 3;
            this.lstDirectories.DoubleClick += new System.EventHandler(this.lstDirectories_DoubleClick);

            // lstFiles (Відображення файлів)
            this.lstFiles.FormattingEnabled = true;
            this.lstFiles.Location = new System.Drawing.Point(215, 45);
            this.lstFiles.Name = "lstFiles";
            this.lstFiles.Size = new System.Drawing.Size(200, 150);
            this.lstFiles.TabIndex = 4;
            this.lstFiles.SelectedIndexChanged += new System.EventHandler(this.lstFiles_SelectedIndexChanged);

            // txtFilter
            this.txtFilter.Location = new System.Drawing.Point(420, 45);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(100, 20);
            this.txtFilter.TabIndex = 5;

            // btnFilter
            this.btnFilter.Location = new System.Drawing.Point(525, 43);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(75, 23);
            this.btnFilter.TabIndex = 6;
            this.btnFilter.Text = "Фільтр";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);

            // pnlActions (Панель операцій з ФС)
            this.pnlActions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlActions.Controls.Add(this.btnCreateDir);
            this.pnlActions.Controls.Add(this.btnCopy);
            this.pnlActions.Controls.Add(this.btnMove);
            this.pnlActions.Controls.Add(this.btnDelete);
            this.pnlActions.Controls.Add(this.btnAttributes);
            this.pnlActions.Controls.Add(this.btnSaveFile);
            this.pnlActions.Controls.Add(this.btnZip);
            this.pnlActions.Controls.Add(this.btnUnzip);
            this.pnlActions.Location = new System.Drawing.Point(420, 75);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Padding = new System.Windows.Forms.Padding(5);
            this.pnlActions.Size = new System.Drawing.Size(165, 215);

            // Кнопки дій
            System.Drawing.Size btnSize = new System.Drawing.Size(150, 23);
            this.btnCreateDir.Size = btnSize;
            this.btnCreateDir.Text = "Створити папку";
            this.btnCreateDir.Click += new System.EventHandler(this.btnCreateDir_Click);

            this.btnCopy.Size = btnSize;
            this.btnCopy.Text = "Копіювати";
            this.btnCopy.Click += new System.EventHandler(this.btnCopyFile_Click);

            this.btnMove.Size = btnSize;
            this.btnMove.Text = "Перемістити";
            this.btnMove.Click += new System.EventHandler(this.btnMove_Click);

            this.btnDelete.Size = btnSize;
            this.btnDelete.Text = "Видалити";
            this.btnDelete.BackColor = System.Drawing.Color.MistyRose;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnAttributes.Size = btnSize;
            this.btnAttributes.Text = "Приховати/Показати";
            this.btnAttributes.Click += new System.EventHandler(this.btnToggleHidden_Click);

            this.btnSaveFile.Size = btnSize;
            this.btnSaveFile.Text = "Зберегти зміни";
            this.btnSaveFile.BackColor = System.Drawing.Color.LightCyan;
            this.btnSaveFile.Click += new System.EventHandler(this.btnSaveText_Click);

            this.btnZip.Size = btnSize;
            this.btnZip.Text = "Створити ZIP";
            this.btnZip.Click += new System.EventHandler(this.btnZip_Click);

            this.btnUnzip.Size = btnSize;
            this.btnUnzip.Text = "Розпакувати ZIP";
            this.btnUnzip.Click += new System.EventHandler(this.btnUnzip_Click);

            // lblInfo (Інформація про об'єкти)
            this.lblInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblInfo.Location = new System.Drawing.Point(10, 200);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(405, 90);
            this.lblInfo.TabIndex = 7;

            // pictureBoxPreview
            this.pictureBoxPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxPreview.Location = new System.Drawing.Point(590, 75);
            this.pictureBoxPreview.Name = "pictureBoxPreview";
            this.pictureBoxPreview.Size = new System.Drawing.Size(190, 215);
            this.pictureBoxPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPreview.TabIndex = 8;
            this.pictureBoxPreview.TabStop = false;

            // txtContent (Редактор тексту)
            this.txtContent.Location = new System.Drawing.Point(10, 300);
            this.txtContent.Name = "txtContent";
            this.txtContent.Size = new System.Drawing.Size(770, 150);
            this.txtContent.TabIndex = 9;
            this.txtContent.Text = "";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 460);
            this.Controls.Add(this.pnlActions);
            this.Controls.Add(this.txtContent);
            this.Controls.Add(this.pictureBoxPreview);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.txtFilter);
            this.Controls.Add(this.lstFiles);
            this.Controls.Add(this.lstDirectories);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.txtPath);
            this.Controls.Add(this.comboBoxDrives);
            this.Name = "Form1";
            this.Text = "Лабораторна №28 - Менеджер файлів";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).EndInit();
            this.pnlActions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxDrives;
        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.ListBox lstDirectories;
        private System.Windows.Forms.ListBox lstFiles;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.PictureBox pictureBoxPreview;
        private System.Windows.Forms.RichTextBox txtContent;

        // Панель та кнопки для нових функцій
        private System.Windows.Forms.FlowLayoutPanel pnlActions;
        private System.Windows.Forms.Button btnCreateDir;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnMove;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAttributes;
        private System.Windows.Forms.Button btnSaveFile;
        private System.Windows.Forms.Button btnZip;
        private System.Windows.Forms.Button btnUnzip;
    }
}