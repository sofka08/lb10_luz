namespace lb10_luz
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
            this.btnConvert = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.txtTemp = new System.Windows.Forms.TextBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.rbFahrenheit = new System.Windows.Forms.RadioButton();
            this.rbCelsius = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // btnConvert
            // 
            this.btnConvert.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnConvert.Font = new System.Drawing.Font("Century Gothic", 8.8F);
            this.btnConvert.Location = new System.Drawing.Point(35, 146);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(290, 35);
            this.btnConvert.TabIndex = 34;
            this.btnConvert.Text = "Перевести";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Century Gothic", 9.8F);
            this.label11.Location = new System.Drawing.Point(31, 63);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(287, 21);
            this.label11.TabIndex = 33;
            this.label11.Text = "Введите значение температуры:";
            // 
            // txtTemp
            // 
            this.txtTemp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTemp.Font = new System.Drawing.Font("Century Gothic", 10.8F);
            this.txtTemp.Location = new System.Drawing.Point(35, 99);
            this.txtTemp.Name = "txtTemp";
            this.txtTemp.Size = new System.Drawing.Size(290, 30);
            this.txtTemp.TabIndex = 32;
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.BackColor = System.Drawing.Color.Transparent;
            this.lblResult.Font = new System.Drawing.Font("Century Gothic", 9.8F);
            this.lblResult.Location = new System.Drawing.Point(31, 202);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(94, 21);
            this.lblResult.TabIndex = 31;
            this.lblResult.Text = "Результат:";
            // 
            // rbFahrenheit
            // 
            this.rbFahrenheit.AutoSize = true;
            this.rbFahrenheit.BackColor = System.Drawing.Color.Transparent;
            this.rbFahrenheit.Font = new System.Drawing.Font("Century Gothic", 7.2F);
            this.rbFahrenheit.ForeColor = System.Drawing.Color.Black;
            this.rbFahrenheit.Location = new System.Drawing.Point(331, 108);
            this.rbFahrenheit.Name = "rbFahrenheit";
            this.rbFahrenheit.Size = new System.Drawing.Size(125, 21);
            this.rbFahrenheit.TabIndex = 36;
            this.rbFahrenheit.Text = "Фаренгейты (°F)";
            this.rbFahrenheit.UseVisualStyleBackColor = false;
            // 
            // rbCelsius
            // 
            this.rbCelsius.AutoSize = true;
            this.rbCelsius.BackColor = System.Drawing.Color.Transparent;
            this.rbCelsius.Checked = true;
            this.rbCelsius.Font = new System.Drawing.Font("Century Gothic", 7.2F);
            this.rbCelsius.ForeColor = System.Drawing.Color.Black;
            this.rbCelsius.Location = new System.Drawing.Point(331, 88);
            this.rbCelsius.Name = "rbCelsius";
            this.rbCelsius.Size = new System.Drawing.Size(106, 21);
            this.rbCelsius.TabIndex = 37;
            this.rbCelsius.TabStop = true;
            this.rbCelsius.Text = "Цельсии (°C)";
            this.rbCelsius.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AcceptButton = this.btnConvert;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::lb10_luz.Properties.Resources.es;
            this.ClientSize = new System.Drawing.Size(496, 271);
            this.Controls.Add(this.rbCelsius);
            this.Controls.Add(this.rbFahrenheit);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtTemp);
            this.Controls.Add(this.lblResult);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtTemp;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.RadioButton rbFahrenheit;
        private System.Windows.Forms.RadioButton rbCelsius;
    }
}

