using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ururu_vpn_client
{
    public partial class SubscriptionForms : Form
    {
        public string SubscriptionUrl { get; private set; }

        public SubscriptionForms(string currentUrl)
        {
            InitializeComponent();
            txtUrl.Text = currentUrl;

            this.AcceptButton = btnAccept;
            this.CancelButton = btnCancel;
        }

        private void SubscriptionForms_Load(object sender, EventArgs e)
        {

        }

        private void btnPaste_Click(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
            {
                string text = Clipboard.GetText().Trim();
                if (text.Length > 0 && text.Length <= 250)
                    txtUrl.Text = text;
            }
            else
            {
                MessageBox.Show("В буфере обмена нет текста");
            }
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();

            SubscriptionUrl = url;
            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Введите корректную ссылку УруруVPN (начинается с http:// или https://");
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
