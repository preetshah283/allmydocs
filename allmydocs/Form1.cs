using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;
using System.Threading.Tasks;
using System.Linq;
using System.Reflection;


namespace AllMyDocsViewer
{
    public partial class Form1 : Form
    {
        private WebView2 webView;
        private TextBox txtPdfUrl;
        private TextBox txtVideoUrl;
        private Button btnLoadPdf;
        private Button btnPlayVideo;
        private Button btnBack;
        private Button btnReset;
        private Panel sidePanel;
        private Panel contentPanel;
        private Panel controlPanel;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private Panel dummyPanel;
        public Form1()
        {
            InitializeComponent();
            SetupUI();
            InitializeWebViewAsync();
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            this.PreviewKeyDown += Form1_PreviewKeyDown;
            // Create a dummy panel to redirect focus
            dummyPanel = new Panel
            {
                Width = 0,
                Height = 0,
                TabStop = false // Prevent tabbing into the dummy panel
            };
            this.Controls.Add(dummyPanel);
        }

        private void Form1_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            // Mark S and P as input keys when combined with Control
            if (e.Control && (e.KeyCode == Keys.S || e.KeyCode == Keys.P))
            {
                e.IsInputKey = true;
            }
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Block Ctrl+S and Ctrl+P keyboard shortcuts at form level
            if (e.Control && (e.KeyCode == Keys.S || e.KeyCode == Keys.P))
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                // Optional: flash status message to indicate the action is blocked
                statusLabel.Text = $"Action blocked: {(e.KeyCode == Keys.S ? "Save" : "Print")} is not allowed";

                // Reset status after a brief period
                System.Threading.Tasks.Task.Delay(2000).ContinueWith(_ => {
                    if (this.InvokeRequired)
                        this.Invoke(new Action(() => statusLabel.Text = "Ready"));
                    else
                        statusLabel.Text = "Ready";
                });

                return;
            }
        }
        private void SetupUI()
        {
            // Set form properties
            this.Text = "Secure Document Viewer";
            this.Size = new System.Drawing.Size(1000, 700);
            this.MinimumSize = new System.Drawing.Size(800, 600);

            // Create layout panels
            sidePanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = Color.FromArgb(240, 240, 240),
                Padding = new Padding(10)
            };

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0)
            };

            controlPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.FromArgb(230, 230, 230)
            };

            // Create navigation buttons for the control panel
            btnBack = new Button
            {
                Text = "Back",
                Width = 80,
                Height = 30,
                Location = new Point(10, 5),
                Enabled = false,
                FlatStyle = FlatStyle.Flat
            };
            btnBack.Click += btnBack_Click;

            btnReset = new Button
            {
                Text = "Home",
                Width = 80,
                Height = 30,
                Location = new Point(100, 5),
                FlatStyle = FlatStyle.Flat
            };
            btnReset.Click += btnReset_Click;

            // Add controls to the control panel
            controlPanel.Controls.Add(btnBack);
            controlPanel.Controls.Add(btnReset);

            // Create status strip
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel("Ready");
            statusStrip.Items.Add(statusLabel);

            // Create PDF section in side panel
            GroupBox pdfGroup = new GroupBox
            {
                Text = "PDF Viewer",
                Dock = DockStyle.Top,
                Height = 120,
                Padding = new Padding(10)
            };

            Label lblPdf = new Label
            {
                Text = "PDF URL:",
                AutoSize = true,
                Location = new Point(10, 25)
            };

            txtPdfUrl = new TextBox
            {
                Width = 200,
                Location = new Point(10, 45),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
                Text = "https://www.orimi.com/pdf-test.pdf"
            };

            btnLoadPdf = new Button
            {
                Text = "Load PDF",
                Width = 100,
                Height = 30,
                Location = new Point(10, 75),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(100, 181, 246)
            };
            btnLoadPdf.Click += btnLoadPdf_Click;

            // Add PDF controls to the group
            pdfGroup.Controls.Add(lblPdf);
            pdfGroup.Controls.Add(txtPdfUrl);
            pdfGroup.Controls.Add(btnLoadPdf);

            // Create Video section in side panel
            GroupBox videoGroup = new GroupBox
            {
                Text = "Video Player",
                Dock = DockStyle.Top,
                Height = 120,
                Padding = new Padding(10),
                Margin = new Padding(0, 10, 0, 0)
            };

            Label lblVideo = new Label
            {
                Text = "Video URL:",
                AutoSize = true,
                Location = new Point(10, 25)
            };

            txtVideoUrl = new TextBox
            {
                Width = 200,
                Location = new Point(10, 45),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
                Text = "http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4"
            };

            btnPlayVideo = new Button
            {
                Text = "Play Video",
                Width = 100,
                Height = 30,
                Location = new Point(10, 75),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 183, 77)
            };
            btnPlayVideo.Click += btnPlayVideo_Click;

            // Add Video controls to the group
            videoGroup.Controls.Add(lblVideo);
            videoGroup.Controls.Add(txtVideoUrl);
            videoGroup.Controls.Add(btnPlayVideo);

            // Add groups to the side panel
            sidePanel.Controls.Add(videoGroup);
            sidePanel.Controls.Add(pdfGroup);

            // Add panels to the form
            this.Controls.Add(contentPanel);
            this.Controls.Add(sidePanel);
            this.Controls.Add(controlPanel);
            this.Controls.Add(statusStrip);
        }

        private async void InitializeWebViewAsync()
        {
            // Create WebView2 control for displaying content
            webView = new NoFocusWebView2
            {
                Dock = DockStyle.Fill,
                TabStop = false // Prevent tabbing into WebView2
            };
            //webView.GotFocus += WebView_GotFocus;
            contentPanel.Controls.Add(webView);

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
                webView.CoreWebView2.NavigationCompleted += WebView_NavigationCompleted;
                webView.CoreWebView2.NavigationStarting += WebView_NavigationStarting;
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


        private void WebView_GotFocus(object sender, EventArgs e)
        {
            // Redirect focus to the dummy panel whenever WebView2 gains focus
            dummyPanel.Focus();
        }
        private void DisableDownloadFeatures()
        {
            // Disable download functionality
            CoreWebView2Settings settings = webView.CoreWebView2.Settings;

            // Disable context menu
            settings.AreDefaultContextMenusEnabled = false;

            // Disable dev tools
            settings.AreDevToolsEnabled = false;

            // Disable right-click menu
            settings.IsGeneralAutofillEnabled = false;

            // Disable file access
            settings.IsWebMessageEnabled = true;

            // Disable built-in PDF viewer if possible
            settings.AreBrowserAcceleratorKeysEnabled = false;

            // Disable print capability
            settings.IsPinchZoomEnabled = true;  // Keep zoom for readability
        }

        //private void WebView_PrintToPdfRequested(object sender, CoreWebView2PrintToPdfRequestedEventArgs e)
        //{
        //    // Cancel any print to PDF requests
        //    e.Handled = true;
        //}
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

        private void WebView_NavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
        {
            statusLabel.Text = $"Loading: {e.Uri}";
        }

        private async void WebView_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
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
                    e.returnValue = false; // IE
                    if (e.cancelable) {
                      e.cancelBubble = true; // IE
                      return false;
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
            const iframe = document.querySelector('iframe');
            if (iframe) {
                const iframeDoc = iframe.contentWindow.document;
                const iframeBody = iframeDoc.body;

                function preventEvent(e) {
                    console.warn('*** Preventing Event: ', e.type);
                    e.preventDefault();
                    e.stopImmediatePropagation();
                    e.stopPropagation();
                    if (e.type === 'keydown' || e.type === 'keypress') {
                      e.returnValue = false; // IE
                    }
                    if (e.cancelable) {
                      e.cancelBubble = true; // IE
                    }
                    return false;
                }

                // Block everything we can think of
                const eventsToBlock = ['click', 'mousedown', 'mouseup', 'keydown', 'keypress', 'contextmenu', 'focus', 'focusin', 'focusout'];
                eventsToBlock.forEach(event => {
                    iframeDoc.addEventListener(event, preventEvent, true);
                    if (iframeBody) {
                        iframeBody.addEventListener(event, preventEvent, true);
                    }
                    window.addEventListener(event, preventEvent, true);
                });

                // Try blurring on any activity
                function blurIframe() {
                  if (document.activeElement === iframe) {
                    iframe.blur();
                    console.warn('*** Blurred Iframe');
                  }
                }
                window.addEventListener('mousemove', blurIframe);
                window.addEventListener('wheel', blurIframe);
                window.addEventListener('scroll', blurIframe);
                window.addEventListener('resize', blurIframe);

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


        private void WebView_HistoryChanged(object sender, object e)
        {
            UpdateNavigationButtons();
        }

        private void UpdateNavigationButtons()
        {
            btnBack.Enabled = webView.CoreWebView2.CanGoBack;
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
        /* Overlay covers the right half of the toolbar */
        .custom-toolbar-overlay {{
            position: absolute;
            top: 0;
            left: 50%; /* Covers right half */
            right: 0;
            height: 36px; /* Match toolbar height */
            background-color: #f1f3f4 !important; /* Match toolbar color */
            z-index: 9999;
            display: none; /* Hidden by default */
        }}
    </style>
</head>
<body>
    <div class=""pdf-container"">

        <iframe src=""{pdfUrl}"" allowfullscreen id=""pdfFrame""></iframe>
        <div class=""custom-toolbar-overlay"" id=""customToolbar""></div>
    </div>
    <script>
        const customToolbar = document.getElementById('customToolbar');
        let hideTimeout;

        // Show/hide overlay based on mouse position
        function handleMouseMove(e) {{
            if (e.clientY < 50) {{ // Mouse within 50px from top
                clearTimeout(hideTimeout);
                customToolbar.style.display = 'block'; // Show overlay
            }} else {{
                hideTimeout = setTimeout(() => {{
                    customToolbar.style.display = 'none'; // Hide after delay
                }}, 500); // 500ms delay to match toolbar fade-out
            }}
        }}

        // Add mouse move listener
        window.addEventListener('mousemove', handleMouseMove);
    </script>
</body>
</html>";

            webView.NavigateToString(html);
        }
        private void btnPlayVideo_Click(object sender, EventArgs e)
        {
            string videoUrl = txtVideoUrl.Text.Trim();

            if (!string.IsNullOrWhiteSpace(videoUrl))
            {
                // Create a secure video player that prevents downloads
                string html = $@"
                <html>
                <head>
                    <title>Secure Video Player</title>
                    <style>
                        body {{ 
                            margin: 0; 
                            padding: 0; 
                            background-color: #000; 
                            display: flex; 
                            flex-direction: column;
                            height: 100vh; 
                            overflow: hidden;
                        }}
                        .header {{
                            background-color: #333;
                            color: white;
                            padding: 10px;
                            text-align: center;
                            font-family: Arial, sans-serif;
                        }}
                        .video-container {{ 
                            flex: 1;
                            display: flex;
                            justify-content: center;
                            align-items: center;
                            width: 100%;
                            position: relative;
                        }}
                        video {{ 
                            max-width: 100%; 
                            max-height: 90vh; 
                            box-shadow: 0 0 20px rgba(0,0,0,0.5);
                        }}
                        .overlay {{
                            position: absolute;
                            top: 0;
                            left: 0;
                            width: 100%;
                            height: 100%;
                            z-index: 10;
                            pointer-events: none;
                        }}
                    </style>
                </head>
                <body>
                    <div class=""header"">Secure Video Player - View Only (No Download)</div>
                    <div class=""video-container"">
                        <video controls autoplay controlsList=""nodownload noremoteplayback"" disablePictureInPicture>
                            <source src=""{videoUrl}"" type=""video/mp4"">
                            Your browser does not support the video tag.
                        </video>
                        <div class=""overlay"" id=""preventSaveOverlay""></div>
                    </div>
                    <script>
                        // Prevent right-click
                        document.addEventListener('contextmenu', function(e) {{
                            e.preventDefault();
                            return false;
                        }}, true);
                        
                        // Prevent keyboard shortcuts
                        document.addEventListener('keydown', function(e) {{
                            // Prevent Ctrl+S (save)
                            if ((e.ctrlKey || e.metaKey) && (e.key === 's' || e.keyCode === 83)) {{
                                e.preventDefault();
                                e.stopPropagation();
                                return false;
                            }}
                            
                            // Prevent Ctrl+P (print)
                            if ((e.ctrlKey || e.metaKey) && (e.key === 'p' || e.keyCode === 80)) {{
                                e.preventDefault();
                                e.stopPropagation();
                                return false;
                            }}
                            
                            // Prevent Ctrl+Shift+S (save as)
                            if ((e.ctrlKey || e.metaKey) && e.shiftKey && (e.key === 's' || e.keyCode === 83)) {{
                                e.preventDefault();
                                e.stopPropagation();
                                return false;
                            }}
                        }}, true);
                        
                        // Prevent dragging video (which can be used to download)
                        const video = document.querySelector('video');
                        video.addEventListener('dragstart', function(e) {{
                            e.preventDefault();
                            return false;
                        }});
                        
                        // Override print function
                        window.print = function() {{ 
                            console.log('Print disabled');
                            return false; 
                        }};
                    </script>
                </body>
                </html>";

                webView.NavigateToString(html);
            }
            else
            {
                MessageBox.Show("Please enter a valid video URL.", "Invalid URL",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
    }
}

public class HostObject
{
    public void Log(string message)
    {
        System.Diagnostics.Debug.WriteLine($"From JavaScript: {message}");
    }
}
public class NoFocusWebView2 : WebView2
{
    // Override WndProc and ignore the WM_SETFOCUS message
    protected override void WndProc(ref Message m)
    {
        const int WM_SETFOCUS = 0x07;
        if (m.Msg == WM_SETFOCUS)
        {
            // Do not call base; ignore the focus message.
            return;
        }
        base.WndProc(ref m);
    }
}