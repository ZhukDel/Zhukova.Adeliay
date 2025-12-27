namespace Zhukova.Adeliay
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.Session = new System.Windows.Forms.Button();
            this.Film = new System.Windows.Forms.Button();
            this.hall = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.button1.Location = new System.Drawing.Point(22, 41);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(150, 61);
            this.button1.TabIndex = 0;
            this.button1.Text = "Скалярное значение";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.button2.Location = new System.Drawing.Point(178, 41);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(150, 61);
            this.button2.TabIndex = 1;
            this.button2.Text = "Добавление";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.button3.Location = new System.Drawing.Point(334, 41);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(150, 61);
            this.button3.TabIndex = 2;
            this.button3.Text = "Удаление";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.button4.Location = new System.Drawing.Point(490, 41);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(150, 61);
            this.button4.TabIndex = 3;
            this.button4.Text = "Вывод";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            this.listBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 24;
            this.listBox1.Location = new System.Drawing.Point(22, 122);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(618, 268);
            this.listBox1.TabIndex = 4;
            // 
            // Session
            // 
            this.Session.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.Session.Location = new System.Drawing.Point(646, 170);
            this.Session.Name = "Session";
            this.Session.Size = new System.Drawing.Size(150, 57);
            this.Session.TabIndex = 7;
            this.Session.Text = "Таблица Сеанс";
            this.Session.UseVisualStyleBackColor = true;
            this.Session.Click += new System.EventHandler(this.button5_Click);
            // 
            // Film
            // 
            this.Film.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.Film.Location = new System.Drawing.Point(646, 233);
            this.Film.Name = "Film";
            this.Film.Size = new System.Drawing.Size(150, 66);
            this.Film.TabIndex = 6;
            this.Film.Text = "Таблица фильмы";
            this.Film.UseVisualStyleBackColor = true;
            // 
            // hall
            // 
            this.hall.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.hall.Location = new System.Drawing.Point(646, 305);
            this.hall.Name = "hall";
            this.hall.Size = new System.Drawing.Size(150, 67);
            this.hall.TabIndex = 5;
            this.hall.Text = "Таблица зал";
            this.hall.UseVisualStyleBackColor = true;
            this.hall.Click += new System.EventHandler(this.button7_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Session);
            this.Controls.Add(this.Film);
            this.Controls.Add(this.hall);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button Session;
        private System.Windows.Forms.Button Film;
        private System.Windows.Forms.Button hall;
    }
}

