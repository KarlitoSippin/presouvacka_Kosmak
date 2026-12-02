namespace Presouvacka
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
            movesLabel = new Label();
            newGameButton = new Button();
            boardPanel = new Panel();
            SuspendLayout();
            // 
            // movesLabel
            // 
            movesLabel.AutoSize = true;
            movesLabel.Location = new Point(12, 18);
            movesLabel.Name = "movesLabel";
            movesLabel.Size = new Size(43, 15);
            movesLabel.TabIndex = 0;
            movesLabel.Text = "Tahy: 0";
            // 
            // newGameButton
            // 
            newGameButton.Location = new Point(228, 10);
            newGameButton.Name = "newGameButton";
            newGameButton.Size = new Size(100, 30);
            newGameButton.TabIndex = 1;
            newGameButton.Text = "Nová hra";
            newGameButton.UseVisualStyleBackColor = true;
            // 
            // boardPanel
            // 
            boardPanel.Location = new Point(6, 55);
            boardPanel.Name = "boardPanel";
            boardPanel.Size = new Size(328, 328);
            boardPanel.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(boardPanel);
            Controls.Add(newGameButton);
            Controls.Add(movesLabel);
            Cursor = Cursors.Default;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label movesLabel;
        private Button newGameButton;
        private Panel boardPanel;
    }
}
