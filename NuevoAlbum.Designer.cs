namespace S_UADYFI_new_Last_design
{
    partial class NuevoAlbum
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
            this.lblNombreAlbum = new System.Windows.Forms.Label();
            this.lblArtista = new System.Windows.Forms.Label();
            this.txtNombreAlbum = new System.Windows.Forms.TextBox();
            this.btnSubirPortada = new System.Windows.Forms.Button();
            this.txtArtista = new System.Windows.Forms.TextBox();
            this.lblGenero = new System.Windows.Forms.Label();
            this.txtGenero = new System.Windows.Forms.TextBox();
            this.btnGuardarAlbum = new System.Windows.Forms.Button();
            this.lblCancion = new System.Windows.Forms.Label();
            this.txtCancion = new System.Windows.Forms.TextBox();
            this.btnAgregarCancion = new System.Windows.Forms.Button();
            this.dgvCancionesAlbum = new System.Windows.Forms.DataGridView();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.pbPortada = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCancionesAlbum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPortada)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNombreAlbum
            // 
            this.lblNombreAlbum.AutoSize = true;
            this.lblNombreAlbum.Location = new System.Drawing.Point(49, 40);
            this.lblNombreAlbum.Name = "lblNombreAlbum";
            this.lblNombreAlbum.Size = new System.Drawing.Size(81, 13);
            this.lblNombreAlbum.TabIndex = 0;
            this.lblNombreAlbum.Text = "Titulo del album";
            // 
            // lblArtista
            // 
            this.lblArtista.AutoSize = true;
            this.lblArtista.Location = new System.Drawing.Point(52, 79);
            this.lblArtista.Name = "lblArtista";
            this.lblArtista.Size = new System.Drawing.Size(36, 13);
            this.lblArtista.TabIndex = 1;
            this.lblArtista.Text = "Artista";
            // 
            // txtNombreAlbum
            // 
            this.txtNombreAlbum.Location = new System.Drawing.Point(176, 40);
            this.txtNombreAlbum.Name = "txtNombreAlbum";
            this.txtNombreAlbum.Size = new System.Drawing.Size(156, 20);
            this.txtNombreAlbum.TabIndex = 2;
            // 
            // btnSubirPortada
            // 
            this.btnSubirPortada.Location = new System.Drawing.Point(526, 94);
            this.btnSubirPortada.Name = "btnSubirPortada";
            this.btnSubirPortada.Size = new System.Drawing.Size(83, 41);
            this.btnSubirPortada.TabIndex = 7;
            this.btnSubirPortada.Text = "Subir portada";
            this.btnSubirPortada.UseVisualStyleBackColor = true;
            this.btnSubirPortada.Click += new System.EventHandler(this.btnSubirPortada_Click);
            // 
            // txtArtista
            // 
            this.txtArtista.Location = new System.Drawing.Point(137, 79);
            this.txtArtista.Name = "txtArtista";
            this.txtArtista.Size = new System.Drawing.Size(195, 20);
            this.txtArtista.TabIndex = 8;
            // 
            // lblGenero
            // 
            this.lblGenero.AutoSize = true;
            this.lblGenero.Location = new System.Drawing.Point(52, 122);
            this.lblGenero.Name = "lblGenero";
            this.lblGenero.Size = new System.Drawing.Size(42, 13);
            this.lblGenero.TabIndex = 9;
            this.lblGenero.Text = "Genero";
            // 
            // txtGenero
            // 
            this.txtGenero.Location = new System.Drawing.Point(137, 122);
            this.txtGenero.Name = "txtGenero";
            this.txtGenero.Size = new System.Drawing.Size(195, 20);
            this.txtGenero.TabIndex = 10;
            // 
            // btnGuardarAlbum
            // 
            this.btnGuardarAlbum.Location = new System.Drawing.Point(318, 163);
            this.btnGuardarAlbum.Name = "btnGuardarAlbum";
            this.btnGuardarAlbum.Size = new System.Drawing.Size(81, 46);
            this.btnGuardarAlbum.TabIndex = 12;
            this.btnGuardarAlbum.Text = "Guardar Album";
            this.btnGuardarAlbum.UseVisualStyleBackColor = true;
            this.btnGuardarAlbum.Click += new System.EventHandler(this.btnGuardarAlbum_Click);
            // 
            // lblCancion
            // 
            this.lblCancion.AutoSize = true;
            this.lblCancion.Location = new System.Drawing.Point(55, 273);
            this.lblCancion.Name = "lblCancion";
            this.lblCancion.Size = new System.Drawing.Size(46, 13);
            this.lblCancion.TabIndex = 13;
            this.lblCancion.Text = "Cancion";
            // 
            // txtCancion
            // 
            this.txtCancion.Enabled = false;
            this.txtCancion.Location = new System.Drawing.Point(107, 266);
            this.txtCancion.Name = "txtCancion";
            this.txtCancion.Size = new System.Drawing.Size(197, 20);
            this.txtCancion.TabIndex = 14;
            // 
            // btnAgregarCancion
            // 
            this.btnAgregarCancion.Enabled = false;
            this.btnAgregarCancion.Location = new System.Drawing.Point(223, 314);
            this.btnAgregarCancion.Name = "btnAgregarCancion";
            this.btnAgregarCancion.Size = new System.Drawing.Size(81, 44);
            this.btnAgregarCancion.TabIndex = 15;
            this.btnAgregarCancion.Text = "Agregar Cancion";
            this.btnAgregarCancion.UseVisualStyleBackColor = true;
            this.btnAgregarCancion.Click += new System.EventHandler(this.btnAgregarCancion_Click);
            // 
            // dgvCancionesAlbum
            // 
            this.dgvCancionesAlbum.AllowUserToAddRows = false;
            this.dgvCancionesAlbum.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCancionesAlbum.Enabled = false;
            this.dgvCancionesAlbum.Location = new System.Drawing.Point(340, 254);
            this.dgvCancionesAlbum.Name = "dgvCancionesAlbum";
            this.dgvCancionesAlbum.ReadOnly = true;
            this.dgvCancionesAlbum.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCancionesAlbum.Size = new System.Drawing.Size(178, 184);
            this.dgvCancionesAlbum.TabIndex = 16;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(673, 495);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(97, 43);
            this.btnCerrar.TabIndex = 17;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // pbPortada
            // 
            this.pbPortada.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPortada.Location = new System.Drawing.Point(399, 42);
            this.pbPortada.Name = "pbPortada";
            this.pbPortada.Size = new System.Drawing.Size(110, 93);
            this.pbPortada.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPortada.TabIndex = 11;
            this.pbPortada.TabStop = false;
            // 
            // NuevoAlbum
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 550);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.dgvCancionesAlbum);
            this.Controls.Add(this.btnAgregarCancion);
            this.Controls.Add(this.txtCancion);
            this.Controls.Add(this.lblCancion);
            this.Controls.Add(this.btnGuardarAlbum);
            this.Controls.Add(this.pbPortada);
            this.Controls.Add(this.txtGenero);
            this.Controls.Add(this.lblGenero);
            this.Controls.Add(this.txtArtista);
            this.Controls.Add(this.btnSubirPortada);
            this.Controls.Add(this.txtNombreAlbum);
            this.Controls.Add(this.lblArtista);
            this.Controls.Add(this.lblNombreAlbum);
            this.Name = "NuevoAlbum";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NuevoAlbum";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCancionesAlbum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPortada)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNombreAlbum;
        private System.Windows.Forms.Label lblArtista;
        private System.Windows.Forms.TextBox txtNombreAlbum;
        private System.Windows.Forms.Button btnSubirPortada;
        private System.Windows.Forms.TextBox txtArtista;
        private System.Windows.Forms.Label lblGenero;
        private System.Windows.Forms.TextBox txtGenero;
        private System.Windows.Forms.PictureBox pbPortada;
        private System.Windows.Forms.Button btnGuardarAlbum;
        private System.Windows.Forms.Label lblCancion;
        private System.Windows.Forms.TextBox txtCancion;
        private System.Windows.Forms.Button btnAgregarCancion;
        private System.Windows.Forms.DataGridView dgvCancionesAlbum;
        private System.Windows.Forms.Button btnCerrar;
    }
}