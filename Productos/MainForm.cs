/*
 * Creado por SharpDevelop.
 * Usuario: ahren
 * Fecha: 02/12/2026
 * Hora: 07:21 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Productos
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		// El checkmark de mantener sesion iniciada es de decoracion jeje 
		void BtnIniciarSesionClick(object sender, EventArgs e)
		{
			string Usuario, Clave;
			Usuario = "cbtis";
			Clave = "cbtis";
			if(txtUsuario.Text == Usuario && txtClave.Text == Clave)
			{
				MessageBox.Show("Bienvenido otra vez, " + txtUsuario.Text, "Sesion iniciada correctamente. ", MessageBoxButtons.OK, MessageBoxIcon.Information);
				CRUDS_cs form2 = new CRUDS_cs();
				form2.Show();
				this.Hide();
			}
			else if(txtUsuario.Text == "" && txtClave.Text == "")
			{
				MessageBox.Show("No pueden haber campos vacios. Escribe algo siquiera jeje", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
			else
			{
				MessageBox.Show("Los datos introducidos no son correctos. Intenta nuevamente.", "Error de Validacion de Informacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtUsuario.Text = "";
				txtClave.Text = "";
				txtUsuario.Focus();
			}
		}
	}
}
