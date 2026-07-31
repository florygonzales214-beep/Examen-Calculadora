namespace Examen_Calculadora
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.textMaria = new System.Windows.Forms.TextBox();
            this.text5449 = new System.Windows.Forms.TextBox();
            this.textUsuario = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textMaria
            // 
            this.textMaria.Location = new System.Drawing.Point(173, 12);
            this.textMaria.Name = "textMaria";
            this.textMaria.Size = new System.Drawing.Size(100, 20);
            this.textMaria.TabIndex = 0;
            this.textMaria.Text = "Usuario";
            // 
            // text5449
            // 
            this.text5449.Enabled = false;
            this.text5449.Location = new System.Drawing.Point(377, 12);
            this.text5449.Name = "text5449";
            this.text5449.Size = new System.Drawing.Size(100, 20);
            this.text5449.TabIndex = 1;
            this.text5449.Text = "Contraseña";
            // 
            // textUsuario
            // 
            this.textUsuario.Location = new System.Drawing.Point(294, 80);
            this.textUsuario.Name = "textUsuario";
            this.textUsuario.Size = new System.Drawing.Size(75, 23);
            this.textUsuario.TabIndex = 2;
            this.textUsuario.Text = "ingresar";
            this.textUsuario.UseVisualStyleBackColor = true;
            this.textUsuario.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textUsuario);
            this.Controls.Add(this.text5449);
            this.Controls.Add(this.textMaria);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textMaria;
        private System.Windows.Forms.TextBox text5449;
        private System.Windows.Forms.Button textUsuario;
    }
}

