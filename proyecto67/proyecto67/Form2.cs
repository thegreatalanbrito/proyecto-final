/*
 * Created by SharpDevelop.
 * User: CC2_PC46
 * Date: 01/12/2026
 * Time: 07:57 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyecto67
{
	/// <summary>
	/// Description of Form2.
	/// </summary>
	public partial class Form2 : Form
	{
		public Form2()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void Button2Click(object sender, EventArgs e)
		{
			Form3 f3 = new Form3();
			f3.Show();
			this.Hide();
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			Form3 f3 = new Form3();
			f3.Show();
			this.Hide();
		}
	}
}
