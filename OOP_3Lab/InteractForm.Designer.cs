namespace OOP_3Lab
{
    partial class InteractForm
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
            MainButton = new Button();
            MoveButton = new Button();
            SuspendLayout();
            // 
            // MainButton
            // 
            MainButton.Location = new Point(602, 21);
            MainButton.Name = "MainButton";
            MainButton.Size = new Size(160, 46);
            MainButton.TabIndex = 0;
            MainButton.Text = "Main";
            MainButton.UseVisualStyleBackColor = true;
            MainButton.Click += MainButton_Click;
            // 
            // MoveButton
            // 
            MoveButton.Location = new Point(25, 21);
            MoveButton.Name = "MoveButton";
            MoveButton.Size = new Size(148, 46);
            MoveButton.TabIndex = 1;
            MoveButton.Text = "Move Right";
            MoveButton.UseVisualStyleBackColor = true;
            MoveButton.Click += MoveButton_Click;
            // 
            // InteractForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(MoveButton);
            Controls.Add(MainButton);
            Name = "InteractForm";
            Text = "InteractForm";
            ResumeLayout(false);
        }

        #endregion

        private Button MainButton;
        private Button MoveButton;
    }
}