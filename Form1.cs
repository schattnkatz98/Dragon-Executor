using System;
using Microsoft.Web.WebView2.Core;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Drawing.Drawing2D;
using CloudyApi;

namespace DragonExecutor
{
    public partial class Form1 : Form
    {
        private Point mouseLocation;
        private string luaSrc = string.Empty;

        public Form1()
        {
            InitializeComponent();
            
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            this.MouseDown += Form1_MouseDown;
            this.MouseMove += Form1_MouseMove;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            //Api.UserAgent("dragonExexutor", 1);
            try
            {
                guna2ImageButton1.BringToFront();
                guna2ImageButton2.BringToFront();
                webView21.SendToBack();
                await webView21.EnsureCoreWebView2Async();

                string filePath = Application.StartupPath + "\\Monaco\\index.html";
                webView21.CoreWebView2.Navigate("file:///" + filePath);
                webView21.CoreWebView2.WebMessageReceived += WebView21_WebMessageReceived;

             
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler: " + ex.Message);
                
            }
        }


        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseLocation = new Point(-e.X, -e.Y);
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {

                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouseLocation.X, mouseLocation.Y);
                this.Location = mousePos;

            }
        }
        

        private void WebView21_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string luaSrc = e.TryGetWebMessageAsString();
            //MessageBox.Show("Empfangene Nachricht: " + luaSrc);
            CloudyApi.Api.execute(luaSrc);
        }



        private async void button2_Click(object sender, EventArgs e)
        {
           await webView21.ExecuteScriptAsync("sendCodeToCSharp();");
            
        }


        private void guna2ImageButton2_Click_1(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void guna2ImageButton1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }


        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            // Definiere die Eckenradius
            int cornerRadius = 20;

            // Erstelle einen GraphicsPath für abgerundete Ecken
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, cornerRadius, cornerRadius, 180, 90);  // Oben links
            path.AddArc(this.ClientSize.Width - cornerRadius, 0, cornerRadius, cornerRadius, 270, 90);  // Oben rechts
            path.AddArc(this.ClientSize.Width - cornerRadius, this.ClientSize.Height - cornerRadius, cornerRadius, cornerRadius, 0, 90);  // Unten rechts
            path.AddArc(0, this.ClientSize.Height - cornerRadius, cornerRadius, cornerRadius, 90, 90);  // Unten links
            path.CloseFigure();

            // Definiere den Randstift
            Pen borderPen = new Pen(Color.Red, 2);

            // Zeichne den Rand mit abgerundeten Ecken
            e.Graphics.DrawPath(borderPen, path);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                CloudyApi.Api.inject();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler: " + ex.Message);

            }

        }
    }

    //public class TabData
    //{
    //    public string Id { get; set; }
    //    public string Title { get; set; }
    //    public string Content { get; set; }
    //}


}

