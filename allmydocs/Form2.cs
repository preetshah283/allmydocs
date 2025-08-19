using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

namespace AllMyDocsViewer
{

    public partial class Form2 : Form
    {
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Block Ctrl+S, Ctrl+P combinations globally
            if ((keyData & Keys.Control) == Keys.Control)
            {
                if ((keyData & Keys.S) == Keys.S || (keyData & Keys.P) == Keys.P)
                {
                    return true; // Handled, don't pass to other controls
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        private ToolStripStatusLabel statusLabel;
        public Form2()
        {
            InitializeComponent();
            InitializeWebViewAsync();
            //webView.GotFocus += WebView_GotFocus;
            this.Text = "Secure Document Viewer";
            this.Size = new System.Drawing.Size(1000, 700);
            this.MinimumSize = new System.Drawing.Size(800, 600);                        statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel("Ready");
            statusStrip.Items.Add(statusLabel);
            this.Controls.Add(statusStrip);
            sidePanel.Controls.Add(pdfGroup);

            // Add panels to the form
            this.Controls.Add(contentPanel);
            this.Controls.Add(sidePanel);
            this.Controls.Add(controlPanel);
            this.Controls.Add(statusStrip);

            //this.WindowState = FormWindowState.Maximized;
            //this.MaximizeBox = false;
            //this.MinimizeBox = true;
            //this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // Enforce the maximized state when the user resizes the form.
        }
        //protected override void OnResize(EventArgs e)
        //{
        //    base.OnResize(e);
        //    // If not minimized, enforce a fixed size.
        //    if (this.WindowState != FormWindowState.Minimized)
        //    {
        //        this.Size = new Size(800, 600);
        //    }
        //}
        private async void InitializeWebViewAsync()
        {
            // Create WebView2 control for displaying content
         
            webView.GotFocus += WebView_GotFocus;
            //contentPanel.Controls.Add(webView);

            try
            {
                await webView.EnsureCoreWebView2Async(null);
                // Subscribe to the accelerator key event
               

                // Override accelerator key handling
                // In your InitializeWebViewAsync method, after creating the webView

                // Disable features that allow downloading or saving content
                DisableDownloadFeatures();
                DisablePrinting();
                webView.CoreWebView2.Navigate("about:blank");
                webView.MouseDown += (sender, e) =>
                {
                    // Immediately move the focus to a dummy control or the form itself.
                    dummyPanel.Focus();
                };

                // Add event handlers
                await webView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(@"
            // Override print and save functions
            window.print = function() { return false; };
            window.save = function() { return false; };
            window.saveAs = function() { return false; };
            
            // Intercept keyboard shortcuts
            document.addEventListener('keydown', function(e) {
                if ((e.ctrlKey || e.metaKey) && 
                    (e.key === 's' || e.key === 'p' || 
                     e.keyCode === 83 || e.keyCode === 80)) {
                    e.stopPropagation();
                    e.preventDefault();
                    return false;
                }
            }, true);
        ");
                //webView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;

                // Disable context menu entirely
                webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;

                // Disable developer tools (enable only during development)
                webView.CoreWebView2.Settings.AreDevToolsEnabled = false;
                webView.CoreWebView2.HistoryChanged += WebView_HistoryChanged;
                webView.CoreWebView2.DownloadStarting += WebView_DownloadStarting;
                webView.CoreWebView2.ContextMenuRequested += WebView_ContextMenuRequested;
                webView.CoreWebView2.NewWindowRequested += WebView_NewWindowRequested;
                webView.CoreWebView2.OpenDevToolsWindow();
                //webView.CoreWebView2.PrintToPdfRequested += WebView_PrintToPdfRequested;

                statusLabel.Text = "Ready";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to initialize WebView2: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Error: WebView2 initialization failed";
            }
        }
        private void DisableDownloadFeatures()
        {
            // Disable download functionality
            CoreWebView2Settings settings = webView.CoreWebView2.Settings;

            // Disable context menu
            settings.AreDefaultContextMenusEnabled = false;

            // Disable dev tools
            //settings.AreDevToolsEnabled = false;
            settings.AreBrowserAcceleratorKeysEnabled = false;
            

                
            // Disable right-click menu
            settings.IsGeneralAutofillEnabled = false;

            // Disable file access
            settings.IsWebMessageEnabled = true;
           
            // Disable built-in PDF viewer if possible
            settings.AreBrowserAcceleratorKeysEnabled = false;

            // Disable print capability
            settings.IsPinchZoomEnabled = true;  // Keep zoom for readability
        }
        private void DisablePrinting()
        {
            try
            {
                // Try to disable print capability through the WebView2 settings
                // Note: There's no direct "disable print" setting, so we use multiple approaches

                // 1. Inject JavaScript to override print functions
                string disablePrintScript = @"
            // Override window.print
            Object.defineProperty(window, 'print', {
                value: function() { console.log('Print disabled'); return false; },
                writable: false,
                configurable: false
            });
            
            // Also try to override any PDF.js print function
            if (window.PDFViewerApplication) {
                PDFViewerApplication.print = function() { console.log('PDF print disabled'); return false; };
                
              
              
            }
        ";
                webView.CoreWebView2.ExecuteScriptAsync(disablePrintScript);

                // 2. Add a handler for key combinations
                webView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(@"
            document.addEventListener('keydown', function(e) {
                // Block Ctrl+P (print)
                if ((e.ctrlKey || e.metaKey) && (e.key === 'p' || e.keyCode === 80)) {
e.stopImmediatePropagation();
                    e.preventDefault();
                    e.stopPropagation();
                    return false;
                }
                        if ((e.ctrlKey || e.metaKey) && (e.key === 's' || e.keyCode === 83)) {
e.stopImmediatePropagation();
                            e.preventDefault();
                            e.stopPropagation();
                            return false;
                        }
            }, true);
        ");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error disabling print: {ex.Message}");
            }
        }
        private void WebView_NewWindowRequested(object sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            // Prevent opening content in new windows (which could bypass restrictions)
            e.Handled = true;
        }

        private void WebView_ContextMenuRequested(object sender, CoreWebView2ContextMenuRequestedEventArgs e)
        {
            // Prevent context menu from showing (right-click menu)
            e.Handled = true;
        }
        private void WebView_DownloadStarting(object sender, CoreWebView2DownloadStartingEventArgs e)
        {
            // Cancel any download attempt
            e.Cancel = true;
            statusLabel.Text = "Download blocked: This viewer does not allow downloads";
        }
        private void WebView_HistoryChanged(object sender, object e)
        {
            UpdateNavigationButtons();
        }
        private async void webView21_NavigationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {
            string currentUrl = webView.CoreWebView2.Source;

            if (e.IsSuccess)
            {
                statusLabel.Text = $"Loaded: {currentUrl}";

                // Check if it's a PDF and inject script to disable print and save
                if (Uri.IsWellFormedUriString(currentUrl, UriKind.Absolute) && currentUrl.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    await InjectPdfProtectionScript();
                }
            }
            else
            {
                statusLabel.Text = $"Failed to load: {currentUrl}";
            }

            UpdateNavigationButtons();
        }
        private async Task InjectPdfProtectionScript()
        {
            await webView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(@"
        (function() {

            // --- Key Prevention: The Ultimate Battle ---
            function captureKeys(e) {
                let keyCode = e.which || e.keyCode; // Cross-browser key code

                if ((e.ctrlKey || e.metaKey) && (e.key === 's' || e.key === 'p' || String.fromCharCode(keyCode).toLowerCase() === 's' || String.fromCharCode(keyCode).toLowerCase() === 'p' || keyCode === 83 || keyCode === 80)) {
                    console.warn('*** Blocking Save/Print: ', e.key, keyCode);
                    e.stopImmediatePropagation();
                    e.stopPropagation();
                    e.preventDefault();
                   
                    }
                }
            }

            // Capture at every possible level
            document.addEventListener('keydown', captureKeys, true);
            document.addEventListener('keypress', captureKeys, true);
            window.addEventListener('keydown', captureKeys, true);
            window.addEventListener('keypress', captureKeys, true);
            if (document.body) {
                document.body.addEventListener('keydown', captureKeys, true);
                document.body.addEventListener('keypress', captureKeys, true);
            }

            // --- Save/Print Overrides (Redundant but Worth It) ---
            window.saveAs = function() { return false; };
            window.save = function() { return false; };
            window.print = function() { console.warn('*** Print disabled'); return false; };

            // --- Focus & Click Blocking (Relentless) ---
try{
            const iframe = document.querySelector('iframe');
            if (iframe) {
                const iframeDoc = iframe.contentWindow.document;
                const iframeBody = iframeDoc.body;

                function preventEvent(e) {
                    console.warn('*** Preventing Event: ', e.type);
                    e.preventDefault();
                    e.stopImmediatePropagation();
                    e.stopPropagation();
                   
                    return false;
                }
}
catch{
console.log('iframe');
}
               

                // Try blurring on any activity
              

            }

            // --- Interval (Less Frequent) ---
            setInterval(applyProtections, 3000);

            function applyProtections() {
                try {
                    // (Your existing applyProtections logic here)
                } catch (e) {
                    console.error('Error in applyProtections:', e);
                }
            }

            applyProtections();

        })();
    ");
        }
        private void webView21_NavigationStarting(object sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationStartingEventArgs e)
        {
            statusLabel.Text = $"Loading: {e.Uri}";
        }

        private void WebView_GotFocus(object sender, EventArgs e)
        {
            // Redirect focus to the dummy panel whenever WebView2 gains focus
            dummyPanel.Focus();
        }
        private void UpdateNavigationButtons()
        {
            //btnBack.Enabled = webView21.CoreWebView2.CanGoBack;
        }

        private void btnBack_Click(object sender, EventArgs e)
           {
            if (webView.CoreWebView2.CanGoBack)
            {
                webView.CoreWebView2.GoBack();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            webView.CoreWebView2.Navigate("about:blank");
        }

        private void btnLoadPdf_Click(object sender, EventArgs e)
        {
            string pdfUrl = txtPdfUrl.Text.Trim();

            if (Uri.IsWellFormedUriString(pdfUrl, UriKind.Absolute) && pdfUrl.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                // Create a custom PDF viewer to prevent downloads and printing
                ShowPdfInSecureViewer(pdfUrl);
            }
            else
            {
                MessageBox.Show("Please enter a valid PDF URL.", "Invalid URL",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void ShowPdfInSecureViewer(string pdfUrl)
        {
            string html = $@"
<html>
<head>
<title>Secure PDF Viewer</title>
<style>
        body, html {{
            margin: 0;
            padding: 0;
            height: 100%;
            overflow: hidden;
            background-color: #525659;
        }}
        .pdf-container {{
            width: 100%;
            height: 100%;
            position: relative;
            overflow: hidden;
        }}
        iframe {{
            width: 100%;
            height: 100%;
            border: none;
        }}
.button-blocker {{
            position: absolute;
            top: 0;
            height: 40px;
            width: 40px;
            background-color: white;
            z-index: 10000;
            pointer-events: auto; /* Block clicks on these specific areas */
        }}
        /* Position blockers where print and save buttons typically appear in Edge */
        .print-blocker {{
            right: 90px; /* Adjusted position for print button in Edge PDF viewer */
        }}
        .save-blocker {{
            right: 48px; /* Adjusted position for save button in Edge PDF viewer */
        }}
        /* Overlay covers the right half of the toolbar */
        //.custom-toolbar-overlay {{
        //    position: absolute;
        //    top: 0;
        //    left: 50%; /* Covers right half */
        //    right: 0;
        //    height: 36px; /* Match toolbar height */
        //    background-color: #f1f3f4 !important; /* Match toolbar color */
        //    z-index: 9999;
        //    display: none; /* Hidden by default */
        //}}
</style>
</head>
<body>
<div class=""pdf-container"">
 
        <iframe src=""{pdfUrl}"" allowfullscreen id=""pdfFrame""></iframe>
<div class=""button-blocker print-blocker"" id=""printBlocker"" title=""Printing disabled""></div>
<div class=""button-blocker save-blocker"" id=""saveBlocker"" title=""Saving disabled""></div>
</div>
<script>
window.onload = function() {{
   setupButtonBlockers();
            setupKeyBlockers();
        }};
         function setupButtonBlockers() {{
            const printBlocker = document.getElementById('printBlocker');
            const saveBlocker = document.getElementById('saveBlocker');

 
            // Dynamically adjust blockers based on window size
            function adjustBlockers() {{
 
            
            }}
            // Initial adjustment
            adjustBlockers();
            // Adjust on resize
            window.addEventListener('resize', adjustBlockers);
        }}
        // Make sure the overlay is properly positioned and sized


        function setupKeyBlockers() {{
            // Extremely aggressive key blocking
            const blockKeys = function(e) {{
                if ((e.ctrlKey || e.metaKey) && 
                    (e.key === 's' || e.key === 'p' || e.key === 'S' || e.key === 'P' ||
                     e.keyCode === 83 || e.keyCode === 80)) {{
                    console.log('Blocking key: ' + e.key);
                    e.preventDefault();
                    e.stopPropagation();
                    e.stopImmediatePropagation();
                    return false;
                }}
            }};
            // Capture at all phases on all possible elements
            document.addEventListener('keydown', blockKeys, true);
            document.addEventListener('keypress', blockKeys, true);
            window.addEventListener('keydown', blockKeys, true);
            window.addEventListener('keypress', blockKeys, true);
            // Try to capture iframe events if possible

            // Override print and save methods
            try {{
                Object.defineProperty(window, 'print', {{
                    value: function() {{ return false; }},
                    writable: false,
                    configurable: false
                }});
                Object.defineProperty(window, 'save', {{
                    value: function() {{ return false; }},
                    writable: false,
                    configurable: false
                }});
                Object.defineProperty(window, 'saveAs', {{
                    value: function() {{ return false; }},
                    writable: false,
                    configurable: false
                }});
            }} catch(e) {{
                console.log('Cannot override window methods');
            }}
        }}
</script>
</body>
</html>";

            webView.NavigateToString(html);
        }

        private void webView_KeyDown(object sender, KeyEventArgs e)
        {

        }
    }//Class
}//Namespace


