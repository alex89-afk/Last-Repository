namespace S_UADYFI_new_Last_design
{
    partial class GestionarPlaylists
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
            this.cmbPlaylists = new System.Windows.Forms.ComboBox();
            this.dgvPlaylists = new System.Windows.Forms.DataGridView();
            this.coverDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.cancionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.artistaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.albumDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.generoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.trackBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.btnEditarPlaylist = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.crearPlaylistToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.añadirAlbumToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.opcionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stpCrearPlaylist = new System.Windows.Forms.ToolStripMenuItem();
            this.stpAlbum = new System.Windows.Forms.ToolStripMenuItem();
            this.crearNuevousuarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usuarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stpCompartidas = new System.Windows.Forms.ToolStripMenuItem();
            this.stpCerrarSesion = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCompartir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlaylists)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBindingSource)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbPlaylists
            // 
            this.cmbPlaylists.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPlaylists.FormattingEnabled = true;
            this.cmbPlaylists.Location = new System.Drawing.Point(85, 93);
            this.cmbPlaylists.Margin = new System.Windows.Forms.Padding(2);
            this.cmbPlaylists.Name = "cmbPlaylists";
            this.cmbPlaylists.Size = new System.Drawing.Size(241, 21);
            this.cmbPlaylists.TabIndex = 0;
            this.cmbPlaylists.SelectedIndexChanged += new System.EventHandler(this.cmbPlaylists_SelectedIndexChanged);
            // 
            // dgvPlaylists
            // 
            this.dgvPlaylists.AutoGenerateColumns = false;
            this.dgvPlaylists.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlaylists.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.coverDataGridViewTextBoxColumn,
            this.cancionDataGridViewTextBoxColumn,
            this.artistaDataGridViewTextBoxColumn,
            this.albumDataGridViewTextBoxColumn,
            this.generoDataGridViewTextBoxColumn,
            this.idDataGridViewTextBoxColumn});
            this.dgvPlaylists.DataSource = this.trackBindingSource;
            this.dgvPlaylists.Location = new System.Drawing.Point(70, 136);
            this.dgvPlaylists.Margin = new System.Windows.Forms.Padding(2);
            this.dgvPlaylists.Name = "dgvPlaylists";
            this.dgvPlaylists.ReadOnly = true;
            this.dgvPlaylists.RowHeadersWidth = 51;
            this.dgvPlaylists.RowTemplate.Height = 60;
            this.dgvPlaylists.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPlaylists.Size = new System.Drawing.Size(456, 272);
            this.dgvPlaylists.TabIndex = 1;
            this.dgvPlaylists.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPlaylists_CellContentClick);
            // 
            // coverDataGridViewTextBoxColumn
            // 
            this.coverDataGridViewTextBoxColumn.DataPropertyName = "Cover";
            this.coverDataGridViewTextBoxColumn.HeaderText = "Cover";
            this.coverDataGridViewTextBoxColumn.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.coverDataGridViewTextBoxColumn.Name = "coverDataGridViewTextBoxColumn";
            this.coverDataGridViewTextBoxColumn.ReadOnly = true;
            this.coverDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.coverDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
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
            // btnEditarPlaylist
            // 
            this.btnEditarPlaylist.Location = new System.Drawing.Point(70, 430);
            this.btnEditarPlaylist.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditarPlaylist.Name = "btnEditarPlaylist";
            this.btnEditarPlaylist.Size = new System.Drawing.Size(87, 39);
            this.btnEditarPlaylist.TabIndex = 2;
            this.btnEditarPlaylist.Text = "Editar Playlist";
            this.btnEditarPlaylist.UseVisualStyleBackColor = true;
            this.btnEditarPlaylist.Click += new System.EventHandler(this.btnEditarPlaylist_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.crearPlaylistToolStripMenuItem,
            this.añadirAlbumToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(149, 48);
            // 
            // crearPlaylistToolStripMenuItem
            // 
            this.crearPlaylistToolStripMenuItem.Name = "crearPlaylistToolStripMenuItem";
            this.crearPlaylistToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            this.crearPlaylistToolStripMenuItem.Text = "&Crear Playlist";
            // 
            // añadirAlbumToolStripMenuItem
            // 
            this.añadirAlbumToolStripMenuItem.Name = "añadirAlbumToolStripMenuItem";
            this.añadirAlbumToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            this.añadirAlbumToolStripMenuItem.Text = "&Añadir Album";
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(61, 4);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.opcionesToolStripMenuItem,
            this.usuarioToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(647, 24);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // opcionesToolStripMenuItem
            // 
            this.opcionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stpCrearPlaylist,
            this.stpAlbum,
            this.crearNuevousuarioToolStripMenuItem});
            this.opcionesToolStripMenuItem.Name = "opcionesToolStripMenuItem";
            this.opcionesToolStripMenuItem.Size = new System.Drawing.Size(69, 20);
            this.opcionesToolStripMenuItem.Text = "&Opciones";
            // 
            // stpCrearPlaylist
            // 
            this.stpCrearPlaylist.Name = "stpCrearPlaylist";
            this.stpCrearPlaylist.Size = new System.Drawing.Size(180, 22);
            this.stpCrearPlaylist.Text = "&Crear playlist";
            this.stpCrearPlaylist.Click += new System.EventHandler(this.stpCrearPlaylist_Click);
            // 
            // stpAlbum
            // 
            this.stpAlbum.Name = "stpAlbum";
            this.stpAlbum.Size = new System.Drawing.Size(180, 22);
            this.stpAlbum.Text = "&Añadir album";
            this.stpAlbum.Click += new System.EventHandler(this.stpAlbum_Click);
            // 
            // crearNuevousuarioToolStripMenuItem
            // 
            this.crearNuevousuarioToolStripMenuItem.Name = "crearNuevousuarioToolStripMenuItem";
            this.crearNuevousuarioToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.crearNuevousuarioToolStripMenuItem.Text = "Crear nuevo &usuario";
            // 
            // usuarioToolStripMenuItem
            // 
            this.usuarioToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stpCompartidas,
            this.stpCerrarSesion});
            this.usuarioToolStripMenuItem.Name = "usuarioToolStripMenuItem";
            this.usuarioToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.usuarioToolStripMenuItem.Text = "&Usuario";
            // 
            // stpCompartidas
            // 
            this.stpCompartidas.Name = "stpCompartidas";
            this.stpCompartidas.Size = new System.Drawing.Size(231, 22);
            this.stpCompartidas.Text = "&Playlist compartidas conmigo";
            this.stpCompartidas.Click += new System.EventHandler(this.stpCompartidas_Click);
            // 
            // stpCerrarSesion
            // 
            this.stpCerrarSesion.Name = "stpCerrarSesion";
            this.stpCerrarSesion.Size = new System.Drawing.Size(231, 22);
            this.stpCerrarSesion.Text = "&Cerrar sesión";
            this.stpCerrarSesion.Click += new System.EventHandler(this.stpCerrarSesion_Click);
            // 
            // btnCompartir
            // 
            this.btnCompartir.Location = new System.Drawing.Point(163, 430);
            this.btnCompartir.Name = "btnCompartir";
            this.btnCompartir.Size = new System.Drawing.Size(79, 39);
            this.btnCompartir.TabIndex = 7;
            this.btnCompartir.Text = "Compartir Playlist";
            this.btnCompartir.UseVisualStyleBackColor = true;
            this.btnCompartir.Click += new System.EventHandler(this.btnCompartir_Click);
            // 
            // GestionarPlaylists
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::S_UADYFI_new_Last_design.Properties.Resources.LOGO_FIUADY;
            this.ClientSize = new System.Drawing.Size(647, 486);
            this.Controls.Add(this.btnCompartir);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.btnEditarPlaylist);
            this.Controls.Add(this.dgvPlaylists);
            this.Controls.Add(this.cmbPlaylists);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "GestionarPlaylists";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "S-UADYFI";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlaylists)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBindingSource)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbPlaylists;
        private System.Windows.Forms.DataGridView dgvPlaylists;
        private System.Windows.Forms.Button btnEditarPlaylist;
        private System.Windows.Forms.BindingSource trackBindingSource;
        private System.Windows.Forms.DataGridViewImageColumn coverDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cancionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn artistaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn albumDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn generoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem crearPlaylistToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem añadirAlbumToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem opcionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stpCrearPlaylist;
        private System.Windows.Forms.ToolStripMenuItem stpAlbum;
        private System.Windows.Forms.ToolStripMenuItem usuarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stpCompartidas;
        private System.Windows.Forms.ToolStripMenuItem stpCerrarSesion;
        private System.Windows.Forms.Button btnCompartir;
        private System.Windows.Forms.ToolStripMenuItem crearNuevousuarioToolStripMenuItem;
    }
}