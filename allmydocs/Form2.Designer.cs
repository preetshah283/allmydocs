namespace AllMyDocsViewer
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.dummyPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.sidePanel = new System.Windows.Forms.Panel();
            this.pdfGroup = new System.Windows.Forms.GroupBox();
            this.btnLoadPdf = new System.Windows.Forms.Button();
            this.txtPdfUrl = new System.Windows.Forms.TextBox();
            this.lblPdf = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.controlPanel = new System.Windows.Forms.Panel();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.webView)).BeginInit();
            this.contentPanel.SuspendLayout();
            this.sidePanel.SuspendLayout();
            this.pdfGroup.SuspendLayout();
            this.controlPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // webView
            // 
            this.webView.AllowExternalDrop = true;
            this.webView.CreationProperties = null;
            this.webView.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webView.Location = new System.Drawing.Point(0, 0);
            this.webView.Name = "webView";
            this.webView.Size = new System.Drawing.Size(800, 450);
            this.webView.TabIndex = 0;
            this.webView.ZoomFactor = 1D;
            this.webView.NavigationStarting += new System.EventHandler<Microsoft.Web.WebView2.Core.CoreWebView2NavigationStartingEventArgs>(this.webView21_NavigationStarting);
            this.webView.NavigationCompleted += new System.EventHandler<Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs>(this.webView21_NavigationCompleted);
            this.webView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.webView_KeyDown);
            // 
            // dummyPanel
            // 
            this.dummyPanel.Location = new System.Drawing.Point(0, 0);
            this.dummyPanel.Name = "dummyPanel";
            this.dummyPanel.Size = new System.Drawing.Size(0, 0);
            this.dummyPanel.TabIndex = 1;
            // 
            // contentPanel
            // 
            this.contentPanel.Controls.Add(this.sidePanel);
            this.contentPanel.Controls.Add(this.controlPanel);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(800, 450);
            this.contentPanel.TabIndex = 3;
            // 
            // sidePanel
            // 
            this.sidePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.sidePanel.Controls.Add(this.pdfGroup);
            this.sidePanel.Controls.Add(this.statusStrip);
            this.sidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidePanel.Location = new System.Drawing.Point(0, 0);
            this.sidePanel.Name = "sidePanel";
            this.sidePanel.Padding = new System.Windows.Forms.Padding(10);
            this.sidePanel.Size = new System.Drawing.Size(250, 410);
            this.sidePanel.TabIndex = 3;
            // 
            // pdfGroup
            // 
            this.pdfGroup.Controls.Add(this.btnLoadPdf);
            this.pdfGroup.Controls.Add(this.txtPdfUrl);
            this.pdfGroup.Controls.Add(this.lblPdf);
            this.pdfGroup.Dock = System.Windows.Forms.DockStyle.Top;
            this.pdfGroup.Location = new System.Drawing.Point(10, 10);
            this.pdfGroup.Name = "pdfGroup";
            this.pdfGroup.Padding = new System.Windows.Forms.Padding(10);
            this.pdfGroup.Size = new System.Drawing.Size(230, 120);
            this.pdfGroup.TabIndex = 1;
            this.pdfGroup.TabStop = false;
            this.pdfGroup.Text = "PdfViewer";
            // 
            // btnLoadPdf
            // 
            this.btnLoadPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadPdf.Location = new System.Drawing.Point(10, 75);
            this.btnLoadPdf.Name = "btnLoadPdf";
            this.btnLoadPdf.Size = new System.Drawing.Size(100, 30);
            this.btnLoadPdf.TabIndex = 2;
            this.btnLoadPdf.Text = "Load PDF";
            this.btnLoadPdf.UseVisualStyleBackColor = true;
            this.btnLoadPdf.Click += new System.EventHandler(this.btnLoadPdf_Click);
            // 
            // txtPdfUrl
            // 
            this.txtPdfUrl.Location = new System.Drawing.Point(10, 45);
            this.txtPdfUrl.Name = "txtPdfUrl";
            this.txtPdfUrl.Size = new System.Drawing.Size(200, 22);
            this.txtPdfUrl.TabIndex = 1;
            this.txtPdfUrl.Text = "https://www.orimi.com/pdf-test.pdf";
            // 
            // lblPdf
            // 
            this.lblPdf.AutoSize = true;
            this.lblPdf.Location = new System.Drawing.Point(10, 25);
            this.lblPdf.Name = "lblPdf";
            this.lblPdf.Size = new System.Drawing.Size(67, 16);
            this.lblPdf.TabIndex = 0;
            this.lblPdf.Text = "PDF URL:";
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Location = new System.Drawing.Point(10, 378);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(230, 22);
            this.statusStrip.TabIndex = 0;
            this.statusStrip.Text = "statusStrip1";
            // 
            // controlPanel
            // 
            this.controlPanel.Controls.Add(this.btnReset);
            this.controlPanel.Controls.Add(this.btnBack);
            this.controlPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.controlPanel.Location = new System.Drawing.Point(0, 410);
            this.controlPanel.Name = "controlPanel";
            this.controlPanel.Size = new System.Drawing.Size(800, 40);
            this.controlPanel.TabIndex = 0;
            // 
            // btnReset
            // 
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Location = new System.Drawing.Point(100, 5);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(80, 30);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "Home";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnBack
            // 
            this.btnBack.Enabled = false;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Location = new System.Drawing.Point(10, 5);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(80, 30);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.dummyPanel);
            this.Controls.Add(this.webView);
            this.Name = "Form2";
            this.Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)(this.webView)).EndInit();
            this.contentPanel.ResumeLayout(false);
            this.sidePanel.ResumeLayout(false);
            this.sidePanel.PerformLayout();
            this.pdfGroup.ResumeLayout(false);
            this.pdfGroup.PerformLayout();
            this.controlPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private System.Windows.Forms.Panel dummyPanel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel controlPanel;
        private System.Windows.Forms.Panel sidePanel;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.GroupBox pdfGroup;
        private System.Windows.Forms.Label lblPdf;
        private System.Windows.Forms.TextBox txtPdfUrl;
        private System.Windows.Forms.Button btnLoadPdf;
    }
}