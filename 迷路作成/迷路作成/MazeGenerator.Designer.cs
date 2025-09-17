namespace 迷路作成
{
    partial class MazeGenerator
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
            high = new Button();
            Low = new Button();
            maze = new PictureBox();
            Drop_Image = new Panel();
            label2 = new Label();
            label1 = new Label();
            answer = new Button();
            ((System.ComponentModel.ISupportInitialize)maze).BeginInit();
            Drop_Image.SuspendLayout();
            SuspendLayout();
            // 
            // high
            // 
            high.Location = new Point(1149, 576);
            high.Name = "high";
            high.Size = new Size(377, 93);
            high.TabIndex = 1;
            high.Text = "解像度:高";
            high.UseVisualStyleBackColor = true;
            high.Click += high_Click;
            // 
            // Low
            // 
            Low.Location = new Point(1149, 687);
            Low.Name = "Low";
            Low.Size = new Size(377, 94);
            Low.TabIndex = 2;
            Low.Text = "解像度:低";
            Low.UseVisualStyleBackColor = true;
            // 
            // maze
            // 
            maze.BackColor = SystemColors.ButtonHighlight;
            maze.Location = new Point(81, 55);
            maze.Name = "maze";
            maze.Size = new Size(999, 999);
            maze.TabIndex = 3;
            maze.TabStop = false;
            // 
            // Drop_Image
            // 
            Drop_Image.BackColor = SystemColors.ActiveBorder;
            Drop_Image.Controls.Add(label2);
            Drop_Image.Location = new Point(1149, 55);
            Drop_Image.Name = "Drop_Image";
            Drop_Image.Size = new Size(377, 377);
            Drop_Image.TabIndex = 4;
            Drop_Image.DragDrop += Drop_image_DragDrop;
            Drop_Image.DragEnter += Drop_image_DragEnter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Location = new Point(134, 180);
            label2.Name = "label2";
            label2.Size = new Size(114, 25);
            label2.TabIndex = 0;
            label2.Text = "画像をドロップ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(390, 1071);
            label1.Name = "label1";
            label1.Size = new Size(182, 25);
            label1.TabIndex = 5;
            label1.Text = "ゴールは青、スタートは赤";
            // 
            // answer
            // 
            answer.Location = new Point(1149, 867);
            answer.Name = "answer";
            answer.Size = new Size(377, 187);
            answer.TabIndex = 6;
            answer.Text = "answer";
            answer.UseVisualStyleBackColor = true;
            answer.Click += answer_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1613, 1122);
            Controls.Add(answer);
            Controls.Add(label1);
            Controls.Add(Drop_Image);
            Controls.Add(maze);
            Controls.Add(Low);
            Controls.Add(high);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)maze).EndInit();
            Drop_Image.ResumeLayout(false);
            Drop_Image.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button high;
        private Button Low;
        private PictureBox maze;
        private Panel Drop_Image;
        private Label label1;
        private Button answer;
        private Label label2;
    }
}
