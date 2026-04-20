namespace TOOLKIT_GC_SMART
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
            NotifButton = new Button();
            NotifTextArea = new RichTextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // NotifButton
            // 
            NotifButton.Location = new Point(270, 323);
            NotifButton.Name = "NotifButton";
            NotifButton.Size = new Size(214, 77);
            NotifButton.TabIndex = 0;
            NotifButton.Text = "Wyślij Powiadomienie";
            NotifButton.UseVisualStyleBackColor = true;
            NotifButton.Click += button1_Click;
            // 
            // NotifTextArea
            // 
            NotifTextArea.Location = new Point(29, 119);
            NotifTextArea.Margin = new Padding(4, 5, 4, 5);
            NotifTextArea.Name = "NotifTextArea";
            NotifTextArea.Size = new Size(718, 196);
            NotifTextArea.TabIndex = 1;
            NotifTextArea.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(118, 9);
            label1.Name = "label1";
            label1.Size = new Size(546, 30);
            label1.TabIndex = 2;
            label1.Text = "Wysyłanie powiadomienia do wszystkich użytkowników";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(279, 89);
            label2.Name = "label2";
            label2.Size = new Size(184, 25);
            label2.TabIndex = 3;
            label2.Text = "Treść Powiadomienia :";
            label2.Click += label2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(NotifTextArea);
            Controls.Add(NotifButton);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button NotifButton;
        private RichTextBox NotifTextArea;
        private Label label1;
        private Label label2;
    }
}
