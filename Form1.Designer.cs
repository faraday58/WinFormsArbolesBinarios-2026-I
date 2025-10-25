namespace WinFormsArbolesBinarios_2026_I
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
            label1 = new Label();
            txtbInsertNumber = new TextBox();
            ptbTree = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)ptbTree).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(355, 105);
            label1.Name = "label1";
            label1.Size = new Size(141, 25);
            label1.TabIndex = 0;
            label1.Text = "Insertar Número";
            // 
            // txtbInsertNumber
            // 
            txtbInsertNumber.Location = new Point(544, 105);
            txtbInsertNumber.Name = "txtbInsertNumber";
            txtbInsertNumber.Size = new Size(476, 31);
            txtbInsertNumber.TabIndex = 1;
            txtbInsertNumber.KeyPress += txtbInsertNumber_KeyPress;
            // 
            // ptbTree
            // 
            ptbTree.BackColor = Color.White;
            ptbTree.Location = new Point(106, 198);
            ptbTree.Name = "ptbTree";
            ptbTree.Size = new Size(1537, 614);
            ptbTree.TabIndex = 2;
            ptbTree.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1814, 888);
            Controls.Add(ptbTree);
            Controls.Add(txtbInsertNumber);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)ptbTree).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtbInsertNumber;
        private PictureBox ptbTree;
    }
}
