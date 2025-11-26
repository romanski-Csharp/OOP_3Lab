namespace OOP_3Lab
{
    partial class MainForm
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
            CircleButton = new Button();
            SquareButton = new Button();
            RhombButton = new Button();
            DescriptionLabel = new Label();
            SuspendLayout();
            // 
            // CircleButton
            // 
            CircleButton.Location = new Point(26, 267);
            CircleButton.Name = "CircleButton";
            CircleButton.Size = new Size(209, 49);
            CircleButton.TabIndex = 0;
            CircleButton.Text = "Circle";
            CircleButton.UseVisualStyleBackColor = true;
            CircleButton.Click += CircleButton_Click;
            // 
            // SquareButton
            // 
            SquareButton.Location = new Point(26, 179);
            SquareButton.Name = "SquareButton";
            SquareButton.Size = new Size(209, 49);
            SquareButton.TabIndex = 1;
            SquareButton.Text = "Square";
            SquareButton.UseVisualStyleBackColor = true;
            SquareButton.Click += SquareButton_Click;
            // 
            // RhombButton
            // 
            RhombButton.Location = new Point(26, 80);
            RhombButton.Name = "RhombButton";
            RhombButton.Size = new Size(209, 49);
            RhombButton.TabIndex = 2;
            RhombButton.Text = "Rhomb";
            RhombButton.UseVisualStyleBackColor = true;
            RhombButton.Click += RhombButton_Click;
            // 
            // DescriptionLabel
            // 
            DescriptionLabel.AutoSize = true;
            DescriptionLabel.Font = new Font("Segoe UI", 14F);
            DescriptionLabel.Location = new Point(26, 21);
            DescriptionLabel.Name = "DescriptionLabel";
            DescriptionLabel.Size = new Size(341, 32);
            DescriptionLabel.TabIndex = 3;
            DescriptionLabel.Text = "Choose which figure to move: ";
            DescriptionLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DescriptionLabel);
            Controls.Add(RhombButton);
            Controls.Add(SquareButton);
            Controls.Add(CircleButton);
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button CircleButton;
        private Button SquareButton;
        private Button RhombButton;
        private Label DescriptionLabel;
    }
}
