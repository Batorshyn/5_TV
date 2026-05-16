namespace _5_TV
{
    public partial class frmTV : Form
    {
        public frmTV()
        {
            InitializeComponent();
        }

        private void rbtInter_CheckedChanged(object sender, EventArgs e)
        {
            pctUT1.Visible = false;
            pctInter.Visible = true;
            pct1p1.Visible = false;
            pctSTB.Visible = false;
            lblCanal.Text = "Зараз в ефірі 'Ранок з Інтером'";
        }

        private void rbtUT1_CheckedChanged(object sender, EventArgs e)
        {
            pctUT1.Visible = true;
            pctInter.Visible = false;
            pct1p1.Visible = false;
            pctSTB.Visible = false;
            lblCanal.Text = "Зараз в ефірі 'Ранок з УТ1'";
        }

        private void rbt1p1_CheckedChanged(object sender, EventArgs e)
        {
            pctUT1.Visible = false;
            pctInter.Visible = false;
            pct1p1.Visible = true;
            pctSTB.Visible = false;
            lblCanal.Text = "Зараз в ефірі 'Ранок з 1+1'";
        }

        private void rbtSTB_CheckedChanged(object sender, EventArgs e)
        {
            pctUT1.Visible = false;
            pctInter.Visible = false;
            pct1p1.Visible = false;
            pctSTB.Visible = true;
            lblCanal.Text = "Зараз в ефірі 'Ранок з СТБ'";
        }

        private void btExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
