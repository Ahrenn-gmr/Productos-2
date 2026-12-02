/*
 * Creado por SharpDevelop.
 * Usuario: ahren
 * Fecha: 02/12/2026
 * Hora: 07:22 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace Productos
{
	partial class CRUDS_cs
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.btnProductos = new System.Windows.Forms.Button();
			this.btnCerrSes = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// btnProductos
			// 
			this.btnProductos.Location = new System.Drawing.Point(12, 130);
			this.btnProductos.Name = "btnProductos";
			this.btnProductos.Size = new System.Drawing.Size(261, 252);
			this.btnProductos.TabIndex = 0;
			this.btnProductos.Text = "Productos";
			this.btnProductos.UseVisualStyleBackColor = true;
			this.btnProductos.Click += new System.EventHandler(this.BtnProductosClick);
			// 
			// btnCerrSes
			// 
			this.btnCerrSes.Location = new System.Drawing.Point(414, 130);
			this.btnCerrSes.Name = "btnCerrSes";
			this.btnCerrSes.Size = new System.Drawing.Size(261, 252);
			this.btnCerrSes.TabIndex = 2;
			this.btnCerrSes.Text = "Cerrar Sesion";
			this.btnCerrSes.UseVisualStyleBackColor = true;
			this.btnCerrSes.Click += new System.EventHandler(this.BtnCerrSesClick);
			// 
			// CRUDS_cs
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(687, 487);
			this.Controls.Add(this.btnCerrSes);
			this.Controls.Add(this.btnProductos);
			this.Name = "CRUDS_cs";
			this.Text = "CRUDS_cs";
			this.ResumeLayout(false);
		}
		private System.Windows.Forms.Button btnCerrSes;
		private System.Windows.Forms.Button btnProductos;
	}
}
