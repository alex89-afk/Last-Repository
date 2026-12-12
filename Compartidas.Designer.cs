namespace S_UADYFI_new_Last_design
{
    partial class Compartidas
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
            this.components = new System.ComponentModel.Container();
            this.cmbCompartidas = new System.Windows.Forms.ComboBox();
            this.dgvCanciones = new System.Windows.Forms.DataGridView();
            this.btnGuardarPlaylistCompleta = new System.Windows.Forms.Button();
            this.btnGuardarSeleccionadas = new System.Windows.Forms.Button();
            this.cmbMisPlaylist = new System.Windows.Forms.ComboBox();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.coverDataGridViewImageColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.cancionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.artistaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.albumDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.generoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.trackBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbCompartidas
            // 
            this.cmbCompartidas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCompartidas.FormattingEnabled = true;
            this.cmbCompartidas.Location = new System.Drawing.Point(66, 50);
            this.cmbCompartidas.Name = "cmbCompartidas";
            this.cmbCompartidas.Size = new System.Drawing.Size(236, 21);
            this.cmbCompartidas.TabIndex = 0;
            this.cmbCompartidas.SelectedIndexChanged += new System.EventHandler(this.cmbCompartidas_SelectedIndexChanged);
            // 
            // dgvCanciones
            // 
            this.dgvCanciones.AutoGenerateColumns = false;
            this.dgvCanciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCanciones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.coverDataGridViewImageColumn,
            this.cancionDataGridViewTextBoxColumn,
            this.artistaDataGridViewTextBoxColumn,
            this.albumDataGridViewTextBoxColumn,
            this.generoDataGridViewTextBoxColumn,
            this.idDataGridViewTextBoxColumn});
            this.dgvCanciones.DataSource = this.trackBindingSource;
            this.dgvCanciones.Location = new System.Drawing.Point(66, 93);
            this.dgvCanciones.MultiSelect = false;
            this.dgvCanciones.Name = "dgvCanciones";
            this.dgvCanciones.ReadOnly = true;
            this.dgvCanciones.RowTemplate.Height = 55;
            this.dgvCanciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCanciones.Size = new System.Drawing.Size(355, 247);
            this.dgvCanciones.TabIndex = 1;
            // 
            // btnGuardarPlaylistCompleta
            // 
            this.btnGuardarPlaylistCompleta.Location = new System.Drawing.Point(66, 360);
            this.btnGuardarPlaylistCompleta.Name = "btnGuardarPlaylistCompleta";
            this.btnGuardarPlaylistCompleta.Size = new System.Drawing.Size(92, 46);
            this.btnGuardarPlaylistCompleta.TabIndex = 2;
            this.btnGuardarPlaylistCompleta.Text = "Guardar toda la playlist";
            this.btnGuardarPlaylistCompleta.UseVisualStyleBackColor = true;
            this.btnGuardarPlaylistCompleta.Click += new System.EventHandler(this.btnGuardarPlaylistCompleta_Click);
            // 
            // btnGuardarSeleccionadas
            // 
            this.btnGuardarSeleccionadas.Location = new System.Drawing.Point(560, 205);
            this.btnGuardarSeleccionadas.Name = "btnGuardarSeleccionadas";
            this.btnGuardarSeleccionadas.Size = new System.Drawing.Size(101, 50);
            this.btnGuardarSeleccionadas.TabIndex = 3;
            this.btnGuardarSeleccionadas.Text = "Guardar canciones seleccionadas";
            this.btnGuardarSeleccionadas.UseVisualStyleBackColor = true;
            this.btnGuardarSeleccionadas.Click += new System.EventHandler(this.btnGuardarSeleccionadas_Click);
            // 
            // cmbMisPlaylist
            // 
            this.cmbMisPlaylist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMisPlaylist.FormattingEnabled = true;
            this.cmbMisPlaylist.Location = new System.Drawing.Point(490, 168);
            this.cmbMisPlaylist.Name = "cmbMisPlaylist";
            this.cmbMisPlaylist.Size = new System.Drawing.Size(215, 21);
            this.cmbMisPlaylist.TabIndex = 4;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(692, 406);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(87, 32);
            this.btnCerrar.TabIndex = 5;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(66, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Playlist recibidas:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(490, 134);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Mis playlist:";
            // 
            // coverDataGridViewImageColumn
            // 
            this.coverDataGridViewImageColumn.DataPropertyName = "Cover";
            this.coverDataGridViewImageColumn.HeaderText = "Cover";
            this.coverDataGridViewImageColumn.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.coverDataGridViewImageColumn.Name = "coverDataGridViewImageColumn";
            this.coverDataGridViewImageColumn.ReadOnly = true;
            // 
            // cancionDataGridViewTextBoxColumn
            // 
            this.cancionDataGridViewTextBoxColumn.DataPropertyName = "Cancion";
            this.cancionDataGridViewTextBoxColumn.HeaderText = "Cancion";
            this.cancionDataGridViewTextBoxColumn.Name = "cancionDataGridViewTextBoxColumn";
            this.cancionDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // artistaDataGridViewTextBoxColumn
            // 
            this.artistaDataGridViewTextBoxColumn.DataPropertyName = "Artista";
            this.artistaDataGridViewTextBoxColumn.HeaderText = "Artista";
            this.artistaDataGridViewTextBoxColumn.Name = "artistaDataGridViewTextBoxColumn";
            this.artistaDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // albumDataGridViewTextBoxColumn
            // 
            this.albumDataGridViewTextBoxColumn.DataPropertyName = "Album";
            this.albumDataGridViewTextBoxColumn.HeaderText = "Album";
            this.albumDataGridViewTextBoxColumn.Name = "albumDataGridViewTextBoxColumn";
            this.albumDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // generoDataGridViewTextBoxColumn
            // 
            this.generoDataGridViewTextBoxColumn.DataPropertyName = "Genero";
            this.generoDataGridViewTextBoxColumn.HeaderText = "Genero";
            this.generoDataGridViewTextBoxColumn.Name = "generoDataGridViewTextBoxColumn";
            this.generoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            this.idDataGridViewTextBoxColumn.HeaderText = "Id";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
            this.idDataGridViewTextBoxColumn.Visible = false;
            // 
            // trackBindingSource
            // 
            this.trackBindingSource.DataSource = typeof(S_UADYFI_new_Last_design.Track);
            // 
            // Compartidas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.cmbMisPlaylist);
            this.Controls.Add(this.btnGuardarSeleccionadas);
            this.Controls.Add(this.btnGuardarPlaylistCompleta);
            this.Controls.Add(this.dgvCanciones);
            this.Controls.Add(this.cmbCompartidas);
            this.Name = "Compartidas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Compartidas";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbCompartidas;
        private System.Windows.Forms.DataGridView dgvCanciones;
        private System.Windows.Forms.Button btnGuardarPlaylistCompleta;
        private System.Windows.Forms.Button btnGuardarSeleccionadas;
        private System.Windows.Forms.ComboBox cmbMisPlaylist;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.BindingSource trackBindingSource;
        private System.Windows.Forms.DataGridViewImageColumn coverDataGridViewImageColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cancionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn artistaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn albumDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn generoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
    }
}