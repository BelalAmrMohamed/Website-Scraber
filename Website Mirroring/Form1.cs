using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace Website_Mirroring
{
    public partial class Form1 : Form
    {
        private Process wgetProcess;
        private StringBuilder outputBuilder = new StringBuilder();
        private string defaultWorkingDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "WebsiteMirrors");

        public Form1()
        {
            InitializeComponent();
            UpdateStatus("Ready");
            InitializeUIComponents();
        }

        private void InitializeUIComponents()
        {
            // Set default working directory if control exists
            if (workingDirTextBox != null)
            {
                workingDirTextBox.Text = defaultWorkingDirectory;
            }

            // Enable drag-and-drop for URL
            urlTextBox.AllowDrop = true;
            urlTextBox.DragEnter += (s, e) =>
            {
                if (e.Data.GetDataPresent(DataFormats.Text))
                    e.Effect = DragDropEffects.Copy;
            };
            urlTextBox.DragDrop += (s, e) =>
            {
                urlTextBox.Text = e.Data.GetData(DataFormats.Text).ToString();
            };
        }

        private async void mirrorButton_Click(object sender, EventArgs e)
        {
            // Validate URL
            if (string.IsNullOrWhiteSpace(urlTextBox.Text))
            {
                MessageBox.Show("Please enter a valid URL.", "Input Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                urlTextBox.Focus();
                return;
            }

            string url = urlTextBox.Text.Trim();
            if (!IsValidUrl(url))
            {
                MessageBox.Show("Please enter a valid URL (must start with http:// or https://)",
                    "Invalid URL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                urlTextBox.Focus();
                return;
            }

            // Get working directory
            string workingDirectory = workingDirTextBox?.Text ?? defaultWorkingDirectory;
            workingDirectory = workingDirectory.Trim();

            // Validate and create directory
            try
            {
                // Test write permissions by attempting to create directory if it doesn't exist
                if (!Directory.Exists(workingDirectory))
                {
                    var result = MessageBox.Show(
                        $"Working directory does not exist:\n{workingDirectory}\n\nCreate it?",
                        "Directory Not Found", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        Directory.CreateDirectory(workingDirectory);
                        MessageBox.Show($"Directory created successfully:\n{workingDirectory}",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    // Test write access
                    string testFile = Path.Combine(workingDirectory, $".test_{Guid.NewGuid()}.tmp");
                    try
                    {
                        File.WriteAllText(testFile, "test");
                        File.Delete(testFile);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        MessageBox.Show(
                            $"Access denied to directory:\n{workingDirectory}\n\n" +
                            "Please choose a different location or run as administrator.",
                            "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(
                    $"Access denied. Cannot create or write to:\n{workingDirectory}\n\n" +
                    "Please choose a different location (e.g., Documents folder) or run as administrator.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error with working directory:\n{ex.Message}",
                    "Directory Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Clear previous output
            outputBuilder.Clear();
            if (outputTextBox != null)
            {
                outputTextBox.Clear();
            }

            await StartMirroringProcess(url, workingDirectory);
        }

        private async Task StartMirroringProcess(string url, string workingDirectory)
        {
            try
            {
                // Build wget arguments
                string arguments = BuildWgetArguments(url);

                // Try to locate wget.exe
                string wgetPath = @"C:\msys64\usr\bin\wget.exe";//FindWgetExecutable();

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = wgetPath,
                    Arguments = arguments,
                    WorkingDirectory = workingDirectory,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                wgetProcess = new Process { StartInfo = startInfo };
                wgetProcess.EnableRaisingEvents = true;

                // Capture output
                wgetProcess.OutputDataReceived += OnOutputDataReceived;
                wgetProcess.ErrorDataReceived += OnErrorDataReceived;
                wgetProcess.Exited += async (s, args) => await OnProcessExited(workingDirectory);

                // Start the process
                wgetProcess.Start();
                wgetProcess.BeginOutputReadLine();
                wgetProcess.BeginErrorReadLine();

                UpdateStatus("Running...");
                SetControlsEnabled(false);

                // Optional: Show start notification
                if (showNotificationsCheckBox?.Checked ?? false)
                {
                    MessageBox.Show($"Mirroring started for:\n{url}\n\nOutput: {workingDirectory}",
                        "Started", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show(
                    "wget.exe not found!\n\n" +
                    "Please ensure wget is installed and:\n" +
                    "• Added to your PATH environment variable, OR\n" +
                    "• Located in Git's usr/bin folder (C:\\Program Files\\Git\\usr\\bin)\n\n" +
                    "Git Bash users: Add C:\\Program Files\\Git\\usr\\bin to your System PATH.",
                    "Wget Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Error: wget.exe not found");
                SetControlsEnabled(true);
            }
            catch (System.ComponentModel.Win32Exception ex) when (ex.NativeErrorCode == 2)
            {
                MessageBox.Show(
                    "wget.exe not found!\n\n" +
                    "Please ensure wget is installed and:\n" +
                    "• Added to your PATH environment variable, OR\n" +
                    "• Specify the full path to wget.exe",
                    "Wget Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Error: wget.exe not found");
                SetControlsEnabled(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start mirroring:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus($"Error: {ex.Message}");
                SetControlsEnabled(true);
            }
        }

        private string BuildWgetArguments(string url)
        {
            StringBuilder args = new StringBuilder();

            // Core mirroring options
            args.Append("--mirror --convert-links --adjust-extension --page-requisites --no-parent ");

            // Additional options based on checkboxes (if they exist)
            if (noCheckCertificateCheckBox?.Checked ?? false)
            {
                args.Append("--no-check-certificate ");
            }

            if (userAgentTextBox?.Text.Length > 0)
            {
                args.Append($"--user-agent=\"{userAgentTextBox.Text}\" ");
            }

            if (limitRateTextBox?.Text.Length > 0)
            {
                args.Append($"--limit-rate={limitRateTextBox.Text} ");
            }

            args.Append($"\"{url}\"");

            return args.ToString();
        }

        private void OnOutputDataReceived(object sender, DataReceivedEventArgs e)
        {
            if (e.Data != null)
            {
                outputBuilder.AppendLine(e.Data);

                // Update output textbox if available
                if (outputTextBox?.InvokeRequired ?? false)
                {
                    outputTextBox.Invoke((MethodInvoker)delegate
                    {
                        AppendOutput(e.Data);
                    });
                }
                else if (outputTextBox != null)
                {
                    AppendOutput(e.Data);
                }

                // Update status with progress info
                if (e.Data.Contains("%") || e.Data.Contains("saved"))
                {
                    UpdateStatus($"Running: {TruncateString(e.Data, 60)}");
                }
            }
        }

        private void OnErrorDataReceived(object sender, DataReceivedEventArgs e)
        {
            if (e.Data != null)
            {
                // Wget writes normal output to stderr, so we need to filter
                string cleanData = e.Data.Trim();

                // Store everything in the log
                outputBuilder.AppendLine(cleanData);

                // Only show important messages in the UI
                bool isImportant = IsImportantMessage(cleanData);

                if (isImportant)
                {
                    if (outputTextBox?.InvokeRequired ?? false)
                    {
                        outputTextBox.Invoke((MethodInvoker)delegate
                        {
                            AppendOutput(cleanData);
                        });
                    }
                    else if (outputTextBox != null)
                    {
                        AppendOutput(cleanData);
                    }
                }

                // Update status for progress
                if (cleanData.Contains("saved [") || cleanData.Contains("FINISHED"))
                {
                    UpdateStatus($"Running: {TruncateString(cleanData, 60)}");
                }
            }
        }

        private bool IsImportantMessage(string message)
        {
            // Show these types of messages
            if (message.Contains("FINISHED") ||
                message.Contains("Downloaded:") ||
                message.Contains("Converted links") ||
                message.Contains("saved [") && !message.Contains("404") ||
                message.Contains("ERROR") && !message.Contains("404") ||
                message.Contains("failed") ||
                message.Contains("refused") ||
                message.Contains("unable"))
            {
                return true;
            }

            // Filter out routine wget messages
            if (message.StartsWith("--") || // Timestamp lines
                message.Contains("Connecting to") ||
                message.Contains("Reusing existing connection") ||
                message.Contains("HTTP request sent") ||
                message.Contains("Resolving") ||
                message.Contains("Length:") ||
                message.Contains("Saving to:") ||
                message.Contains("Last-modified header") ||
                message.Contains("404") || // 404s are common for optional resources
                message.Contains("===") ||
                message.Contains("K ") && message.Contains("%")) // Progress bars
            {
                return false;
            }

            return true;
        }

        private async Task OnProcessExited(string workingDirectory)
        {
            await Task.Run(() =>
            {
                if (this.InvokeRequired)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        HandleProcessExit(workingDirectory);
                    });
                }
                else
                {
                    HandleProcessExit(workingDirectory);
                }
            });
        }

        private void HandleProcessExit(string workingDirectory)
        {
            int exitCode = wgetProcess.ExitCode;
            bool success = exitCode == 0;

            // Parse the output for summary statistics
            string summaryInfo = ExtractSummaryInfo();

            string statusText = success ? "Completed Successfully" : $"Finished with Error (Code: {exitCode})";
            string resultMessage = success
                ? $"Mirroring completed successfully!\n\n{summaryInfo}"
                : $"Mirroring failed with exit code: {exitCode}";

            UpdateStatus(statusText);
            SetControlsEnabled(true);

            // Add summary to output
            if (outputTextBox != null && success)
            {
                if (outputTextBox.InvokeRequired)
                {
                    outputTextBox.Invoke((MethodInvoker)delegate
                    {
                        AppendOutput("\n" + new string('=', 50));
                        AppendOutput("SUMMARY:");
                        AppendOutput(summaryInfo);
                        AppendOutput(new string('=', 50));
                    });
                }
                else
                {
                    AppendOutput("\n" + new string('=', 50));
                    AppendOutput("SUMMARY:");
                    AppendOutput(summaryInfo);
                    AppendOutput(new string('=', 50));
                }
            }

            // Show result notification
            if (showNotificationsCheckBox?.Checked ?? true)
            {
                MessageBox.Show(
                    $"{resultMessage}\n\nOutput location:\n{workingDirectory}\n\nCheck the output log for details.",
                    success ? "Success" : "Failure",
                    MessageBoxButtons.OK,
                    success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }

            // Cleanup
            CleanupProcess();
        }

        private string ExtractSummaryInfo()
        {
            string output = outputBuilder.ToString();
            string summary = "";

            // Look for "Downloaded: X files, Y MB in Z seconds"
            var downloadMatch = System.Text.RegularExpressions.Regex.Match(
                output,
                @"Downloaded:\s*(\d+)\s*files?,\s*([\d.]+\s*[KMG]?B?)\s*in\s*([\d.]+\w*)"
            );

            if (downloadMatch.Success)
            {
                summary = $"Downloaded: {downloadMatch.Groups[1].Value} files, " +
                         $"{downloadMatch.Groups[2].Value} in {downloadMatch.Groups[3].Value}";
            }

            // Look for "Converted links in X files"
            var convertMatch = System.Text.RegularExpressions.Regex.Match(
                output,
                @"Converted links in (\d+) files?"
            );

            if (convertMatch.Success)
            {
                if (!string.IsNullOrEmpty(summary))
                    summary += "\n";
                summary += $"Converted links in {convertMatch.Groups[1].Value} files";
            }

            // Count 404 errors
            int error404Count = System.Text.RegularExpressions.Regex.Matches(output, "ERROR 404").Count;
            if (error404Count > 0)
            {
                if (!string.IsNullOrEmpty(summary))
                    summary += "\n";
                summary += $"Note: {error404Count} optional resources not found (404)";
            }

            return string.IsNullOrEmpty(summary) ? "Process completed" : summary;
        }

        private void AppendOutput(string text)
        {
            if (outputTextBox != null)
            {
                outputTextBox.AppendText(text + Environment.NewLine);
                outputTextBox.SelectionStart = outputTextBox.Text.Length;
                outputTextBox.ScrollToCaret();
            }
        }

        private void SetControlsEnabled(bool enabled)
        {
            mirrorButton.Enabled = enabled;
            urlTextBox.Enabled = enabled;

            if (workingDirTextBox != null)
                workingDirTextBox.Enabled = enabled;

            if (browseButton != null)
                browseButton.Enabled = enabled;

            if (cancelButton != null)
                cancelButton.Enabled = !enabled;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            if (wgetProcess != null && !wgetProcess.HasExited)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to cancel the mirroring process?",
                    "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    TerminateProcess();
                    UpdateStatus("Cancelled by user");
                    SetControlsEnabled(true);
                }
            }
        }

        private void browseButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select output directory for mirrored websites";
                dialog.SelectedPath = workingDirTextBox?.Text ?? defaultWorkingDirectory;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    if (workingDirTextBox != null)
                    {
                        workingDirTextBox.Text = dialog.SelectedPath;
                    }
                }
            }
        }

        private void clearOutputButton_Click(object sender, EventArgs e)
        {
            if (outputTextBox != null)
            {
                outputTextBox.Clear();
                outputBuilder.Clear();
            }
        }

        private void saveLogButton_Click(object sender, EventArgs e)
        {
            if (outputBuilder.Length == 0)
            {
                MessageBox.Show("No log data to save.", "No Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Text Files (*.txt)|*.txt|Log Files (*.log)|*.log|All Files (*.*)|*.*";
                dialog.DefaultExt = "txt";
                dialog.FileName = $"wget_log_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(dialog.FileName, outputBuilder.ToString());
                        MessageBox.Show($"Log saved successfully to:\n{dialog.FileName}",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving log:\n{ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void UpdateStatus(string status)
        {
            if (statusLabel.InvokeRequired)
            {
                statusLabel.Invoke((MethodInvoker)delegate { statusLabel.Text = $"Status: {status}"; });
            }
            else
            {
                statusLabel.Text = $"Status: {status}";
            }
        }

        private bool IsValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out Uri uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }

        private string TruncateString(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
                return text;

            return text.Substring(0, maxLength) + "...";
        }

        private void TerminateProcess()
        {
            if (wgetProcess == null)
                return;

            try
            {
                if (!wgetProcess.HasExited)
                {
                    try
                    {
                        wgetProcess.CancelOutputRead();
                        wgetProcess.CancelErrorRead();
                    }
                    catch { }

                    if (wgetProcess.CloseMainWindow())
                    {
                        if (!wgetProcess.WaitForExit(2000))
                        {
                            wgetProcess.Kill();
                        }
                    }
                    else
                    {
                        wgetProcess.Kill();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Termination error: {ex.Message}");
            }
            finally
            {
                CleanupProcess();
            }
        }

        private void CleanupProcess()
        {
            if (wgetProcess != null)
            {
                try
                {
                    // Only unsubscribe if events were subscribed
                    if (!wgetProcess.HasExited)
                    {
                        try
                        {
                            wgetProcess.CancelOutputRead();
                            wgetProcess.CancelErrorRead();
                        }
                        catch { }
                    }

                    wgetProcess.OutputDataReceived -= OnOutputDataReceived;
                    wgetProcess.ErrorDataReceived -= OnErrorDataReceived;
                    wgetProcess.Dispose();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Cleanup error: {ex.Message}");
                }
                finally
                {
                    wgetProcess = null;
                }
            }
        }

        private string FindWgetExecutable()
        {
            // Check common Git Bash locations
            string[] possiblePaths = new[]
            {
                "wget.exe", // Check if it's in PATH first
                @"C:\Program Files\Git\usr\bin\wget.exe",
                @"C:\Program Files (x86)\Git\usr\bin\wget.exe",
                @"C:\Program Files\Git\mingw64\bin\wget.exe",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Git\usr\bin\wget.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Git\usr\bin\wget.exe")
            };

            foreach (string path in possiblePaths)
            {
                try
                {
                    // Try to check if file exists (for full paths) or if it's in PATH
                    if (path == "wget.exe" || File.Exists(path))
                    {
                        return path;
                    }
                }
                catch { }
            }

            throw new FileNotFoundException("wget.exe not found in any common locations");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (wgetProcess != null && !wgetProcess.HasExited)
                {
                    var result = MessageBox.Show(
                        "Mirroring process is still running.\nTerminate and close?",
                        "Confirm Close", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        TerminateProcess();
                    }
                    else
                    {
                        e.Cancel = true;
                    }
                }
                else if (wgetProcess != null)
                {
                    CleanupProcess();
                }
            }
            catch (Exception ex)
            {
                // Log but don't prevent closing
                System.Diagnostics.Debug.WriteLine($"Error during form closing: {ex.Message}");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            urlTextBox.Focus();
        }
    }
}