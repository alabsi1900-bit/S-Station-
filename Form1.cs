using System;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;
using Dicom.Network;

namespace AlabsiDicomPrinter
{
    public partial class Form1 : Form
    {
        private bool isRunning = false;

        public Form1()
        {
            InitializeComponent();
            LoadPrinters();
        }

        private void LoadPrinters()
        {
            foreach (string p in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
                comboPrinters.Items.Add(p);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!isRunning)
            {
                int port = int.Parse(txtPort.Text);
                PrinterManager.SelectedPrinter = comboPrinters.Text;

                DicomServer.Create<DicomPrintService>(port);

                Log("Server Started");
                lblStatus.Text = "Running";
                isRunning = true;
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            Log("Server Stopped");
            lblStatus.Text = "Stopped";
            isRunning = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var s = new AppSettings
            {
                AETitle = txtAE.Text,
                Port = txtPort.Text,
                Printer = comboPrinters.Text
            };

            File.WriteAllText("config.json", JsonConvert.SerializeObject(s));
            Log("Saved");
        }

        private void Log(string msg)
        {
            txtLog.AppendText(DateTime.Now + " - " + msg + Environment.NewLine);
        }
    }
}