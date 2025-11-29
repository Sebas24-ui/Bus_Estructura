namespace Bus_Estructura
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
            this.txtIDPasajero = new System.Windows.Forms.TextBox();
            this.btnAgregarPrioritario = new System.Windows.Forms.Button();
            this.btnAgregarRegular = new System.Windows.Forms.Button();
            this.lstPilaPrioridad = new System.Windows.Forms.ListBox();
            this.lstColaRegular = new System.Windows.Forms.ListBox();
            this.btnLlamarSiguiente = new System.Windows.Forms.Button();
            this.lblMensajeSistema = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtIDPasajero
            // 
            this.txtIDPasajero.Location = new System.Drawing.Point(420, 88);
            this.txtIDPasajero.Name = "txtIDPasajero";
            this.txtIDPasajero.Size = new System.Drawing.Size(152, 22);
            this.txtIDPasajero.TabIndex = 0;
            // 
            // btnAgregarPrioritario
            // 
            this.btnAgregarPrioritario.Location = new System.Drawing.Point(161, 150);
            this.btnAgregarPrioritario.Name = "btnAgregarPrioritario";
            this.btnAgregarPrioritario.Size = new System.Drawing.Size(130, 46);
            this.btnAgregarPrioritario.TabIndex = 1;
            this.btnAgregarPrioritario.Text = "Agregar Propietario";
            this.btnAgregarPrioritario.UseVisualStyleBackColor = true;
            this.btnAgregarPrioritario.Click += new System.EventHandler(this.btnAgregarPrioritario_Click);
            // 
            // btnAgregarRegular
            // 
            this.btnAgregarRegular.Location = new System.Drawing.Point(420, 150);
            this.btnAgregarRegular.Name = "btnAgregarRegular";
            this.btnAgregarRegular.Size = new System.Drawing.Size(134, 46);
            this.btnAgregarRegular.TabIndex = 2;
            this.btnAgregarRegular.Text = "Agregar Regular";
            this.btnAgregarRegular.UseVisualStyleBackColor = true;
            this.btnAgregarRegular.Click += new System.EventHandler(this.btnAgregarRegular_Click);
            // 
            // lstPilaPrioridad
            // 
            this.lstPilaPrioridad.FormattingEnabled = true;
            this.lstPilaPrioridad.ItemHeight = 16;
            this.lstPilaPrioridad.Location = new System.Drawing.Point(171, 260);
            this.lstPilaPrioridad.Name = "lstPilaPrioridad";
            this.lstPilaPrioridad.Size = new System.Drawing.Size(120, 84);
            this.lstPilaPrioridad.TabIndex = 3;
            // 
            // lstColaRegular
            // 
            this.lstColaRegular.FormattingEnabled = true;
            this.lstColaRegular.ItemHeight = 16;
            this.lstColaRegular.Location = new System.Drawing.Point(402, 260);
            this.lstColaRegular.Name = "lstColaRegular";
            this.lstColaRegular.Size = new System.Drawing.Size(120, 84);
            this.lstColaRegular.TabIndex = 4;
            // 
            // btnLlamarSiguiente
            // 
            this.btnLlamarSiguiente.Location = new System.Drawing.Point(121, 350);
            this.btnLlamarSiguiente.Name = "btnLlamarSiguiente";
            this.btnLlamarSiguiente.Size = new System.Drawing.Size(139, 60);
            this.btnLlamarSiguiente.TabIndex = 5;
            this.btnLlamarSiguiente.Text = "Llamar siguiente pasajer";
            this.btnLlamarSiguiente.UseVisualStyleBackColor = true;
            this.btnLlamarSiguiente.Click += new System.EventHandler(this.btnLlamarSiguiente_Click);
            // 
            // lblMensajeSistema
            // 
            this.lblMensajeSistema.AutoSize = true;
            this.lblMensajeSistema.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMensajeSistema.Location = new System.Drawing.Point(325, 413);
            this.lblMensajeSistema.Name = "lblMensajeSistema";
            this.lblMensajeSistema.Size = new System.Drawing.Size(0, 31);
            this.lblMensajeSistema.TabIndex = 6;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.Location = new System.Drawing.Point(55, 79);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(311, 31);
            this.Label2.TabIndex = 7;
            this.Label2.Text = "ID/Nombre del Pasajero:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(105, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(699, 31);
            this.label3.TabIndex = 8;
            this.label3.Text = "SISTEMA DE GESTIÓN DE EMBARQUE DE AUTOBÚS";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(105, 428);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 31);
            this.label1.TabIndex = 9;
            this.label1.Text = "Mensaje:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(25, 199);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(266, 31);
            this.label4.TabIndex = 10;
            this.label4.Text = "Estructura de espera";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(328, 52);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(312, 16);
            this.label5.TabIndex = 11;
            this.label5.Text = "Realizado por Sebastian Albacura y Andy Guamba";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1139, 550);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.lblMensajeSistema);
            this.Controls.Add(this.btnLlamarSiguiente);
            this.Controls.Add(this.lstColaRegular);
            this.Controls.Add(this.lstPilaPrioridad);
            this.Controls.Add(this.btnAgregarRegular);
            this.Controls.Add(this.btnAgregarPrioritario);
            this.Controls.Add(this.txtIDPasajero);
            this.Name = "Form1";
            this.Text = "ODS 9 Infraestructura";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtIDPasajero;
        private System.Windows.Forms.Button btnAgregarPrioritario;
        private System.Windows.Forms.Button btnAgregarRegular;
        private System.Windows.Forms.ListBox lstPilaPrioridad;
        private System.Windows.Forms.ListBox lstColaRegular;
        private System.Windows.Forms.Button btnLlamarSiguiente;
        private System.Windows.Forms.Label lblMensajeSistema;
        private System.Windows.Forms.Label Label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}

