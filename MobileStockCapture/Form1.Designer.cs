namespace MobileStockCapture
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
            labelOutput = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textCode = new TextBox();
            textMake = new TextBox();
            textQuantity = new TextBox();
            buttonAdd = new Button();
            buttonDelete = new Button();
            buttonFind = new Button();
            SuspendLayout();
            // 
            // labelOutput
            // 
            labelOutput.AutoSize = true;
            labelOutput.Location = new Point(65, 33);
            labelOutput.Name = "labelOutput";
            labelOutput.Size = new Size(0, 20);
            labelOutput.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(114, 111);
            label2.Name = "label2";
            label2.Size = new Size(95, 20);
            label2.TabIndex = 1;
            label2.Text = "Mobile Code";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(114, 154);
            label3.Name = "label3";
            label3.Size = new Size(45, 20);
            label3.TabIndex = 2;
            label3.Text = "Make";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(114, 198);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 3;
            label4.Text = "Quantity";
            // 
            // textCode
            // 
            textCode.Location = new Point(232, 108);
            textCode.Name = "textCode";
            textCode.Size = new Size(125, 27);
            textCode.TabIndex = 4;
            // 
            // textMake
            // 
            textMake.Location = new Point(232, 151);
            textMake.Name = "textMake";
            textMake.Size = new Size(125, 27);
            textMake.TabIndex = 5;
            // 
            // textQuantity
            // 
            textQuantity.Location = new Point(232, 195);
            textQuantity.Name = "textQuantity";
            textQuantity.Size = new Size(125, 27);
            textQuantity.TabIndex = 6;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(65, 266);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(94, 29);
            buttonAdd.TabIndex = 7;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(205, 266);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 29);
            buttonDelete.TabIndex = 8;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonFind
            // 
            buttonFind.Location = new Point(343, 266);
            buttonFind.Name = "buttonFind";
            buttonFind.Size = new Size(94, 29);
            buttonFind.TabIndex = 9;
            buttonFind.Text = "Find";
            buttonFind.UseVisualStyleBackColor = true;
            buttonFind.Click += buttonFind_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonFind);
            Controls.Add(buttonDelete);
            Controls.Add(buttonAdd);
            Controls.Add(textQuantity);
            Controls.Add(textMake);
            Controls.Add(textCode);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(labelOutput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelOutput;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textCode;
        private TextBox textMake;
        private TextBox textQuantity;
        private Button buttonAdd;
        private Button buttonDelete;
        private Button buttonFind;
    }
}
