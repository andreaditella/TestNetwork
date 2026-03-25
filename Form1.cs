using Microsoft.Win32;
using System.Diagnostics;
using System.Net.NetworkInformation;

namespace TestNetwork
{
    public partial class Form1 : Form
    {
        private const string RegPath = @"Software\TestNetwork";
        private const string RegKeyHost = "Host";
        private const string appName = "TestNetwork";

        private System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

        public Form1()
        {
            InitializeComponent();
            LoadHostFromRegistry();

            this.Load += Form1_Load;
            this.FormClosing += Form1_FormClosing;

            timer.Interval = 3000;
            timer.Tick += Timer_Tick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadHostFromRegistry();

            chkStartup.Checked = IsStartupEnabled();

            string msg = GetTimestamp() + " - Applicazione avviata";
            txtLog.AppendText(msg + Environment.NewLine);
            WriteLogToFile(msg);

            if (!string.IsNullOrWhiteSpace(txtServer.Text))
            {
                txtServer.Enabled = false;

                msg = GetTimestamp() + " - " + txtServer.Text + " test avviato";
                txtLog.AppendText(msg + Environment.NewLine);
                WriteLogToFile(msg);

                timer.Start();
                btnStart.Text = "STOP";
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer.Stop();

            string msg = GetTimestamp() + " - Applicazione chiusa";
            WriteLogToFile(msg);
        }

        private void chkStartup_CheckedChanged(object sender, EventArgs e)
        {
            SetStartup(chkStartup.Checked);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtServer.Text))
            {
                if (btnStart.Text == "START")
                {
                    txtServer.Enabled = false;

                    SaveHostToRegistry(txtServer.Text);

                    string msg = GetTimestamp() + " - " + txtServer.Text + " test avviato";
                    txtLog.AppendText(msg + Environment.NewLine);
                    WriteLogToFile(msg);

                    timer.Start();
                    btnStart.Text = "STOP";
                }
                else
                {
                    txtServer.Enabled = true;

                    string msg = GetTimestamp() + " - " + txtServer.Text + " test interrotto";
                    txtLog.AppendText(msg + Environment.NewLine);
                    WriteLogToFile(msg);

                    timer.Stop();
                    btnStart.Text = "START";
                }
            }
            else
            {
                SaveHostToRegistry("");
                MessageBox.Show("Inserisci un ip/host DB2 da controllare!");
            }
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            OpenLogFolder();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            timer.Stop();

            try
            {
                string msg;

                if (IsHostReachable(txtServer.Text))
                    msg = GetTimestamp() + " - Host " + txtServer.Text + " raggiungibile";
                else
                    msg = GetTimestamp() + " - Host " + txtServer.Text + " NON raggiungibile";

                txtLog.AppendText(msg + Environment.NewLine);
                WriteLogToFile(msg);
            }
            finally
            {
                if (btnStart.Text == "STOP")
                    timer.Start();
            }
        }

        private void LoadHostFromRegistry()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegPath))
                {
                    if (key != null)
                    {
                        object value = key.GetValue(RegKeyHost);
                        if (value != null)
                        {
                            txtServer.Text = value.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void SaveHostToRegistry(string host)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RegPath))
                {
                    key.SetValue(RegKeyHost, host);
                }
            }
            catch (Exception ex)
            {

            }
        }

        public bool IsHostReachable(string host, int timeoutMs = 3000)
        {
            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = ping.Send(host, timeoutMs);
                    return reply.Status == IPStatus.Success;
                }
            }
            catch
            {
                return false;
            }
        }

        public void WriteLogToFile(string message)
        {
            try
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    appName
                );

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string filePath = Path.Combine(folder, $"{DateTime.Now:yyyyMMdd}_" + appName + ".log");

                File.AppendAllText(filePath, message + Environment.NewLine);
            }
            catch
            {

            }
        }

        public string GetTimestamp()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public void OpenLogFolder()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                appName
            );

            // Se la cartella non esiste la creo
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            Process.Start(new ProcessStartInfo
            {
                FileName = folder,
                UseShellExecute = true
            });
        }

        public void SetStartup(bool enable)
        {
            string exePath = Application.ExecutablePath;

            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run", true))
            {
                if (enable)
                {
                    key.SetValue(appName, exePath);
                }
                else
                {
                    key.DeleteValue(appName, false);
                }
            }
        }

        public bool IsStartupEnabled()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run", false))
            {
                if (key == null)
                    return false;

                return key.GetValue(appName) != null;
            }
        }

    }
}
