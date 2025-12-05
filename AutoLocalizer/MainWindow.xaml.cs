using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Resources;
using System.Xml.Linq;
using System.Text.Json;
using Microsoft.WindowsAPICodePack.Dialogs;
using System.Windows.Controls;

namespace AutoLocalizer
{

    //TODO: Add error handlers
    //TODO: test forms option
    //TODO: add more options
    //TODO: improve visuals
    //TODO: improve flexability by adding more options

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string version = "1.0.0";
        public MainWindow()
        {
            InitializeComponent();
            Title = $"AutoLocalizer {version}";
        }


        /// <summary>
        /// Handles the Generate button click event.
        /// Processes the project based on selected type (WinForms or WPF) and generates resx files.
        /// </summary>
        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            string projectDir = txtProjectPath.Text;
            string projectType = ((ComboBoxItem)cmbProjectType.SelectedItem).Content.ToString();

            if (string.IsNullOrEmpty(projectDir) || !Directory.Exists(projectDir))
            {
                System.Windows.MessageBox.Show("Please select a valid project folder.");
                return;
            }

            if (projectType == "WinForms")
            {
                ProcessWinFormsProject(projectDir);
            }
            else if (projectType == "WPF")
            {
                //ProcessWpfProject(projectDir);
                GenerateResxForLanguageTags(projectDir);
            }

            System.Windows.MessageBox.Show("Done!");
        }

        /// <summary>
        /// Handles the Browse button click event.
        /// Opens a folder picker dialog to select the project directory.
        /// </summary>
        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CommonOpenFileDialog
            {
                IsFolderPicker = true,
                Title = "Select Project Folder"
            };

            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                txtProjectPath.Text = dialog.FileName;
            }
        }


        /// <summary>
        /// Handles the ComboBox selection changed event.
        /// Adds the selected language tag to the LanguageTags TextBox and resets the ComboBox.
        /// </summary>
        private void cmbLangTags_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbLangTags.SelectedIndex <= 0)
                return; // ignore the first "dummy" or default selection if needed

            var selectedItem = cmbLangTags.SelectedItem as ComboBoxItem;
            if (selectedItem == null) return;

            string selectedValue = selectedItem.Content.ToString();

            // Add value to TextBox, comma-separated
            if (string.IsNullOrWhiteSpace(LanguageTags.Text))
            {
                LanguageTags.Text = selectedValue;
            }
            else
            {
                LanguageTags.Text += " ," + selectedValue;
            }

            // Reset ComboBox index to 0
            cmbLangTags.SelectedIndex = 0;
        }



        #region Functions

        /// <summary>
        /// Processes a WinForms project and generates a default en-US resx file.
        /// Extracts all controls with Text assignments in the code.
        /// </summary>
        /// <param name="projectDir">Path to the project directory.</param>

        private void ProcessWinFormsProject(string projectDir)
        {
            // Example: your existing regex for WinForms controls
            Regex pattern = new Regex(@"this\.(\w+)\.Text\s*=\s*""([^""]*)""");

            var resxEntries = new Dictionary<string, string>();

            foreach (var file in Directory.EnumerateFiles(projectDir, "*.cs", SearchOption.AllDirectories))
            {
                string content = File.ReadAllText(file);
                var matches = pattern.Matches(content);

                foreach (Match match in matches)
                {
                    string controlName = match.Groups[1].Value;
                    string text = match.Groups[2].Value;

                    if (!resxEntries.ContainsKey(controlName))
                        resxEntries[controlName] = text;
                }
            }

            WriteResx(Path.Combine(projectDir, "lang-en-US.resx"), resxEntries);
        }

        #region WPF handling

        //private void ProcessWpfProject(string projectDir)
        //{
        //    var resxEntries = new Dictionary<string, string>();
        //    XNamespace xNamespace = "http://schemas.microsoft.com/winfx/2006/xaml";

        //    foreach (var file in Directory.EnumerateFiles(projectDir, "*.xaml", SearchOption.AllDirectories))
        //    {
        //        string content = File.ReadAllText(file);
        //        string fileName = Path.GetFileNameWithoutExtension(file);

        //        XDocument doc;
        //        try
        //        {
        //            doc = XDocument.Parse(content);
        //        }
        //        catch
        //        {
        //            continue; // skip invalid XAML
        //        }

        //        foreach (var element in doc.Descendants())
        //        {
        //            string value = null;

        //            // Get Content or Text attribute
        //            var contentAttr = element.Attribute("Content") ?? element.Attribute("Text");
        //            if (contentAttr != null)
        //                value = contentAttr.Value;
        //            else if (!element.HasElements && !string.IsNullOrWhiteSpace(element.Value))
        //                value = element.Value.Trim();

        //            if (value == null)
        //                continue;

        //            // Find nearest Name: x:Name or Name
        //            string keyName = null;
        //            XElement current = element;
        //            while (current != null && keyName == null)
        //            {
        //                var xNameAttr = current.Attribute(xNamespace + "Name");
        //                var nameAttr = current.Attribute("Name");
        //                keyName = xNameAttr?.Value ?? nameAttr?.Value;
        //                current = current.Parent;
        //            }

        //            if (string.IsNullOrEmpty(keyName))
        //                keyName = Guid.NewGuid().ToString("N");

        //            string key = $"{fileName}_{keyName}";
        //            if (!resxEntries.ContainsKey(key))
        //                resxEntries[key] = value;
        //        }
        //    }

        //    WriteResx(Path.Combine(projectDir, "lang-en-US.resx"), resxEntries);
        //}

        
        /// <summary>
        /// Writes a dictionary of key-value pairs to a .resx file.
        /// </summary>
        /// <param name="filePath">Path to the resx file to write.</param>
        /// <param name="entries">Dictionary of key-value pairs to include in the file.</param>
        private void GenerateResxForLanguageTags(string projectDir)
        {
            // Parse language tags from TextBox
            var tags = LanguageTags.Text
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .ToList();

            string defaultTag = "en-US";

            // Always include default
            if (!tags.Contains(defaultTag, StringComparer.OrdinalIgnoreCase))
                tags.Insert(0, defaultTag);

            // Extract all variable names and values from XAML
            var allEntries = new Dictionary<string, string>();
            XNamespace xNamespace = "http://schemas.microsoft.com/winfx/2006/xaml";

            foreach (var file in Directory.EnumerateFiles(projectDir, "*.xaml", SearchOption.AllDirectories))
            {
                string content = File.ReadAllText(file);
                string fileName = Path.GetFileNameWithoutExtension(file);

                XDocument doc;
                try
                {
                    doc = XDocument.Parse(content);
                }
                catch
                {
                    continue; // skip invalid XAML
                }

                foreach (var element in doc.Descendants())
                {
                    // Extract value from Content/Text or inner text
                    string value = null;
                    var contentAttr = element.Attribute("Content") ?? element.Attribute("Text");
                    if (contentAttr != null)
                        value = contentAttr.Value;
                    else if (!element.HasElements && !string.IsNullOrWhiteSpace(element.Value))
                        value = element.Value.Trim();

                    if (value == null) continue;

                    // Find nearest Name or x:Name
                    string keyName = null;
                    XElement current = element;
                    while (current != null && keyName == null)
                    {
                        var xNameAttr = current.Attribute(xNamespace + "Name");
                        var nameAttr = current.Attribute("Name");
                        keyName = xNameAttr?.Value ?? nameAttr?.Value;
                        current = current.Parent;
                    }

                    if (string.IsNullOrEmpty(keyName))
                        keyName = Guid.NewGuid().ToString("N");

                    string key = $"{fileName}_{keyName}";
                    if (!allEntries.ContainsKey(key))
                        allEntries[key] = value;
                }
            }

            // Generate files
            foreach (var tag in tags)
            {
                string resxFile;

                if (string.Equals(tag, defaultTag, StringComparison.OrdinalIgnoreCase))
                {
                    // Default file includes -default suffix and values
                    resxFile = Path.Combine(projectDir, $"language-{tag}-default.resx");
                }
                else
                {
                    // Other languages, no -default, empty values
                    resxFile = Path.Combine(projectDir, $"language-{tag}.resx");
                }

                if (File.Exists(resxFile))
                    continue; // skip existing

                Dictionary<string, string> entries;

                if (string.Equals(tag, defaultTag, StringComparison.OrdinalIgnoreCase))
                {
                    // For default, include values
                    entries = allEntries;
                }
                else
                {
                    // For other languages, empty values
                    entries = allEntries.Keys.ToDictionary(k => k, k => "");
                }

                WriteResx(resxFile, entries);
            }

            //MessageBox.Show("Resx files generated successfully!");
        }


        #endregion

        /// <summary>
        /// Custom WriteResx function that writes variables into resx file
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="entries"></param>
        private void WriteResx(string filePath, Dictionary<string, string> entries)
        {
            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("root",
                    new XElement("resheader",
                        new XAttribute("name", "resmimetype"),
                        new XElement("value", "text/microsoft-resx")
                    ),
                    new XElement("resheader",
                        new XAttribute("name", "version"),
                        new XElement("value", "2.0")
                    ),
                    new XElement("resheader",
                        new XAttribute("name", "reader"),
                        new XElement("value", "System.Resources.ResXResourceReader, System.Windows.Forms")
                    ),
                    new XElement("resheader",
                        new XAttribute("name", "writer"),
                        new XElement("value", "System.Resources.ResXResourceWriter, System.Windows.Forms")
                    ),

                    // Add each resource entry
                    entries.Select(kv =>
                        new XElement("data",
                            new XAttribute("name", kv.Key),
                            new XAttribute(XNamespace.Xml + "space", "preserve"),
                            new XElement("value", kv.Value)
                        )
                    )
                )
            );

            doc.Save(filePath);
        }

        #endregion

    }
}

