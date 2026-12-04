namespace WinFormsApp1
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
            btnAdd = new Button();
            btnServe = new Button();
            btnUndo = new Button();
            lstQueue = new ListBox();
            txtName = new TextBox();
            txtId = new TextBox();
            cmbService = new ComboBox();
            lblName = new Label();
            label1 = new Label();
            label2 = new Label();
            btnSearch = new Button();
            cmbPriority = new ComboBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.MenuBar;
            btnAdd.Location = new Point(567, 19);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(149, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnServe
            // 
            btnServe.Location = new Point(567, 70);
            btnServe.Name = "btnServe";
            btnServe.Size = new Size(149, 29);
            btnServe.TabIndex = 1;
            btnServe.Text = "Serve Next";
            btnServe.UseVisualStyleBackColor = true;
            btnServe.Click += btnServe_Click;
            // 
            // btnUndo
            // 
            btnUndo.Location = new Point(567, 118);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(149, 29);
            btnUndo.TabIndex = 2;
            btnUndo.Text = "Undo";
            btnUndo.UseVisualStyleBackColor = true;
            btnUndo.Click += btnUndo_Click;
            // 
            // lstQueue
            // 
            lstQueue.BackColor = SystemColors.MenuBar;
            lstQueue.FormattingEnabled = true;
            lstQueue.Location = new Point(213, 291);
            lstQueue.Name = "lstQueue";
            lstQueue.Size = new Size(355, 124);
            lstQueue.TabIndex = 4;
            // 
            // txtName
            // 
            txtName.BackColor = SystemColors.Window;
            txtName.Location = new Point(199, 16);
            txtName.Name = "txtName";
            txtName.Size = new Size(151, 27);
            txtName.TabIndex = 5;
            txtName.TextChanged += textBox1_TextChanged;
            // 
            // txtId
            // 
            txtId.Location = new Point(199, 67);
            txtId.Name = "txtId";
            txtId.Size = new Size(151, 27);
            txtId.TabIndex = 6;
            // 
            // cmbService
            // 
            cmbService.FormattingEnabled = true;
            cmbService.Items.AddRange(new object[] { "Registration", "Payment", "Certificates" });
            cmbService.Location = new Point(199, 115);
            cmbService.Name = "cmbService";
            cmbService.Size = new Size(151, 28);
            cmbService.TabIndex = 3;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = SystemColors.InactiveCaption;
            lblName.Location = new Point(51, 19);
            lblName.Name = "lblName";
            lblName.Size = new Size(49, 20);
            lblName.TabIndex = 7;
            lblName.Text = "Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Location = new Point(44, 123);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 8;
            label1.Text = "Service";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaption;
            label2.Location = new Point(51, 74);
            label2.Name = "label2";
            label2.Size = new Size(24, 20);
            label2.TabIndex = 9;
            label2.Text = "ID";
            label2.Click += label2_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(567, 166);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(149, 29);
            btnSearch.TabIndex = 10;
            btnSearch.Text = "saarch";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // cmbPriority
            // 
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Items.AddRange(new object[] { "1 2 3 " });
            cmbPriority.Location = new Point(199, 166);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(151, 28);
            cmbPriority.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ActiveCaption;
            label3.Location = new Point(44, 175);
            label3.Name = "label3";
            label3.Size = new Size(60, 20);
            label3.TabIndex = 12;
            label3.Text = "Priority ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(cmbPriority);
            Controls.Add(btnSearch);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblName);
            Controls.Add(txtId);
            Controls.Add(txtName);
            Controls.Add(lstQueue);
            Controls.Add(cmbService);
            Controls.Add(btnUndo);
            Controls.Add(btnServe);
            Controls.Add(btnAdd);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Button btnServe;
        private Button btnUndo;
        private ListBox lstQueue;
        private TextBox txtName;
        private TextBox txtId;
        private ComboBox cmbService;
        private Label lblName;
        private Label label1;
        private Label label2;
        private Button btnSearch;
        private ComboBox cmbPriority;
        private Label label3;
    }
}
