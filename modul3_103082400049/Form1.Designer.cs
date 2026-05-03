namespace modul3_103082400049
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
            btnA = new Button();
            btnB = new Button();
            btnC = new Button();
            btnD = new Button();
            labelSoal = new Label();
            labelOutput = new Label();
            SuspendLayout();
            // 
            // btnA
            // 
            btnA.Location = new Point(153, 122);
            btnA.Name = "btnA";
            btnA.Size = new Size(199, 101);
            btnA.TabIndex = 0;
            btnA.Text = "A";
            btnA.UseVisualStyleBackColor = true;
            // 
            // btnB
            // 
            btnB.Location = new Point(448, 122);
            btnB.Name = "btnB";
            btnB.Size = new Size(201, 97);
            btnB.TabIndex = 1;
            btnB.Text = "B";
            btnB.UseVisualStyleBackColor = true;
            btnB.Click += btn_Click;
            // 
            // btnC
            // 
            btnC.Location = new Point(153, 248);
            btnC.Name = "btnC";
            btnC.Size = new Size(201, 97);
            btnC.TabIndex = 2;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = true;
            // 
            // btnD
            // 
            btnD.Location = new Point(448, 248);
            btnD.Name = "btnD";
            btnD.Size = new Size(201, 97);
            btnD.TabIndex = 3;
            btnD.Text = "D";
            btnD.UseVisualStyleBackColor = true;
            btnD.Click += btn_Click;
            // 
            // labelSoal
            // 
            labelSoal.Location = new Point(251, 53);
            labelSoal.Name = "labelSoal";
            labelSoal.Size = new Size(301, 46);
            labelSoal.TabIndex = 4;
            labelSoal.Text = "Apa fungsi utama dari GUI Builder";
            labelSoal.TextAlign = ContentAlignment.MiddleCenter;
            labelSoal.Click += labelSoal_Click;
            // 
            // labelOutput
            // 
            labelOutput.Location = new Point(261, 367);
            labelOutput.Name = "labelOutput";
            labelOutput.Size = new Size(277, 47);
            labelOutput.TabIndex = 5;
            labelOutput.Text = "label2";
            labelOutput.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelOutput);
            Controls.Add(labelSoal);
            Controls.Add(btnD);
            Controls.Add(btnC);
            Controls.Add(btnB);
            Controls.Add(btnA);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnA;
        private Button btnB;
        private Button btnC;
        private Button btnD;
        private Label labelSoal;
        private Label labelOutput;
        private EventHandler labelSoal_Click;
    }
}
