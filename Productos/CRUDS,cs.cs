/*
 * Creado por SharpDevelop.
 * Usuario: ahren
 * Fecha: 02/12/2026
 * Hora: 07:22 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Productos
{
	/// <summary>
	/// Description of CRUDS_cs.
	/// </summary>
	public partial class CRUDS_cs : Form
	{
		public CRUDS_cs()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void BtnProductosClick(object sender, EventArgs e)
		{
			PRODUCTOS formProductos = new PRODUCTOS();
            formProductos.Show();
            this.Hide();
		}
		
		void BtnCerrSesClick(object sender, EventArgs e)
		{
			MainForm formMain = new MainForm();
            formMain.Show();
            this.Close();
		}
	}
}
