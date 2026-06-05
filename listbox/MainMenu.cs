using LICENTA_VASILE_ISAI_FARCAS;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LICENTA_VASILE_ISAI_FARCAS
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
            ThemeManager.Apply(this);
            panel10.Visible = false;
            panel11.Visible = false;
            panel26.Visible = false;

            // Sidebar and social strip use a slightly darker shade
            panel1.BackColor = ThemeManager.Sidebar;
            panel3.BackColor = ThemeManager.Sidebar;
            label2.ForeColor = ThemeManager.Text;
            label3.ForeColor = ThemeManager.Muted;
           
        }

        private void button_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }

        private void pictureBox_Instagram_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://www.instagram.com/vasilefarcass/") { UseShellExecute = true });
        }

        private void pictureBox_Facebook_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://www.facebook.com/vasilefarcass/") { UseShellExecute = true });
        }
        #region Show/Unshow Options
        private void button_Stock_Click(object sender, EventArgs e)
        {
            panel10.Visible = true;
            panel11.Visible = false;
            panel26.Visible = false;
        }
        private void button_Shop_Click(object sender, EventArgs e)
        {
            panel11.Visible = true;
            panel10.Visible = false;
            panel26.Visible = false;
        }

        private void button_Employee_Click(object sender, EventArgs e)
        {
            panel26.Visible = true;
            panel10.Visible = false;
            panel11.Visible = false;
        }
        #endregion
        private void panel26_MouseEnter(object sender, EventArgs e)
        {
            panel26.Visible = true;
        }

        private void panel26_MouseLeave(object sender, EventArgs e)
        {
            panel26.Visible = false;
        }

        private void Add_Item_Form_Click(object sender, EventArgs e)
        {
            Add_Item_Form f1 = new Add_Item_Form();
            f1.Show();
        }

        private void button_Modify_Delete_Item_Click(object sender, EventArgs e)
        {
            Check_Stock_Form f1 = new Check_Stock_Form();
            f1.Show();
        }

        private void button_Add_Shop_Click(object sender, EventArgs e)
        {
            Store_Add_Form f1 = new Store_Add_Form();
            f1.Show();
        }

        private void button_Modify_Delete_Shop_Click(object sender, EventArgs e)
        {
            Store_Modify_Delete_Form f1 = new Store_Modify_Delete_Form();
            f1.Show();
        }

        private void button_Add_Employee_Click(object sender, EventArgs e)
        {
            Add_Employee_Form f1 = new Add_Employee_Form();
            f1.Show();
        }

        private void button_Modify_Delete_Employee_Click(object sender, EventArgs e)
        {
            Modify_Delete_Employee_Form f1 = new Modify_Delete_Employee_Form();
            f1.Show();
        }

        private void button_ModifyStock_Click(object sender, EventArgs e)
        {
            Check_Stock_Form f1 = new Check_Stock_Form();
            f1.Show();
        }

        private void button_EditItem_Click(object sender, EventArgs e)
        {
            Item_Modify_Delete f1 = new Item_Modify_Delete();
            f1.Show();
        }
    }
}
