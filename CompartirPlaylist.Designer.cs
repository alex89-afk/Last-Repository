namespace S_UADYFI_new_Last_design
{
    partial class CompartirPlaylist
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtPlaylistSelect = new System.Windows.Forms.TextBox();
            this.cmbCompartir = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCompartir = new System.Windows.Forms.Button();
            this.btnCancelarCompartir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(67, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Playlist:";
            // 
            // txtPlaylistSelect
            // 
            this.txtPlaylistSelect.Location = new System.Drawing.Point(116, 50);
            this.txtPlaylistSelect.Name = "txtPlaylistSelect";
            this.txtPlaylistSelect.ReadOnly = true;
            this.txtPlaylistSelect.Size = new System.Drawing.Size(223, 20);
            this.txtPlaylistSelect.TabIndex = 1;
            // 
            // cmbCompartir
            // 
            this.cmbCompartir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCompartir.FormattingEnabled = true;
            this.cmbCompartir.Location = new System.Drawing.Point(116, 104);
            this.cmbCompartir.Name = "cmbCompartir";
            this.cmbCompartir.Size = new System.Drawing.Size(223, 21);
            this.cmbCompartir.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(35, 107);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Compartir con:";
            // 
            // btnCompartir
            // 
            this.btnCompartir.Location = new System.Drawing.Point(97, 176);
            this.btnCompartir.Name = "btnCompartir";
            this.btnCompartir.Size = new System.Drawing.Size(94, 38);
            this.btnCompartir.TabIndex = 4;
            this.btnCompartir.Text = "Compartir";
            this.btnCompartir.UseVisualStyleBackColor = true;
            this.btnCompartir.Click += new System.EventHandler(this.btnCompartir_Click);
            // 
            // btnCancelarCompartir
            // 
            this.btnCancelarCompartir.Location = new System.Drawing.Point(226, 176);
            this.btnCancelarCompartir.Name = "btnCancelarCompartir";
            this.btnCancelarCompartir.Size = new System.Drawing.Size(95, 38);
            this.btnCancelarCompartir.TabIndex = 5;
            this.btnCancelarCompartir.Text = "Cancelar";
            this.btnCancelarCompartir.UseVisualStyleBackColor = true;
            this.btnCancelarCompartir.Click += new System.EventHandler(this.btnCancelarCompartir_Click);
            // 
            // CompartirPlaylist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(435, 317);
            this.Controls.Add(this.btnCancelarCompartir);
            this.Controls.Add(this.btnCompartir);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbCompartir);
            this.Controls.Add(this.txtPlaylistSelect);
            this.Controls.Add(this.label1);
            this.Name = "CompartirPlaylist";
            this.Text = "CompartirPlaylist";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPlaylistSelect;
        private System.Windows.Forms.ComboBox cmbCompartir;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCompartir;
        private System.Windows.Forms.Button btnCancelarCompartir;
    }
}