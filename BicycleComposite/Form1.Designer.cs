namespace BicycleComposite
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
            treeComponents = new TreeView();
            txtPreview = new MaskedTextBox();
            lblTotal = new Label();
            btnLoadDemo = new Button();
            btnAddAssembly = new Button();
            btnAddPart = new Button();
            btnRemove = new Button();
            SuspendLayout();
            // 
            // treeComponents
            // 
            treeComponents.Location = new Point(769, 82);
            treeComponents.Name = "treeComponents";
            treeComponents.Size = new Size(307, 232);
            treeComponents.TabIndex = 0;
            // 
            // txtPreview
            // 
            txtPreview.Location = new Point(603, 82);
            txtPreview.Name = "txtPreview";
            txtPreview.Size = new Size(125, 27);
            txtPreview.TabIndex = 1;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(769, 333);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(50, 20);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "label1";
            // 
            // btnLoadDemo
            // 
            btnLoadDemo.Location = new Point(452, 139);
            btnLoadDemo.Name = "btnLoadDemo";
            btnLoadDemo.Size = new Size(124, 29);
            btnLoadDemo.TabIndex = 3;
            btnLoadDemo.Text = "Демо";
            btnLoadDemo.UseVisualStyleBackColor = true;
            btnLoadDemo.Click += btnLoadDemo_Click;
            // 
            // btnAddAssembly
            // 
            btnAddAssembly.Location = new Point(452, 185);
            btnAddAssembly.Name = "btnAddAssembly";
            btnAddAssembly.Size = new Size(124, 29);
            btnAddAssembly.TabIndex = 4;
            btnAddAssembly.Text = "Додати збірку";
            btnAddAssembly.UseVisualStyleBackColor = true;
            // 
            // btnAddPart
            // 
            btnAddPart.Location = new Point(452, 231);
            btnAddPart.Name = "btnAddPart";
            btnAddPart.Size = new Size(124, 29);
            btnAddPart.TabIndex = 5;
            btnAddPart.Text = "Додати деталь";
            btnAddPart.UseVisualStyleBackColor = true;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(452, 285);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(124, 29);
            btnRemove.TabIndex = 6;
            btnRemove.Text = "Видалити";
            btnRemove.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1360, 467);
            Controls.Add(btnRemove);
            Controls.Add(btnAddPart);
            Controls.Add(btnAddAssembly);
            Controls.Add(btnLoadDemo);
            Controls.Add(lblTotal);
            Controls.Add(txtPreview);
            Controls.Add(treeComponents);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TreeView treeComponents;
        private MaskedTextBox txtPreview;
        private Label lblTotal;
        private Button btnLoadDemo;
        private Button btnAddAssembly;
        private Button btnAddPart;
        private Button btnRemove;
    }
}
