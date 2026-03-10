using LabelPrint.Helper;
using LabelPrint.Model;
using LabelPrint.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace LabelPrint.ViewModel
{
    public class LabelViewModel : INotifyPropertyChanged
    {
        private readonly LabelService _service;

        public ICommand PrintCommand { get; }

        private Material _selectedMaterial;
        public Material SelectedMaterial
        {
            get => _selectedMaterial;
            set
            {
                _selectedMaterial = value;
                OnPropertyChanged(nameof(SelectedMaterial));
            }
        }







        private DateTime _selectedDate = DateTime.Today;
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged(nameof(SelectedDate));
            }
        }

        private void NumberOnly(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }
        private string _enteredSerial;
        public string EnteredSerial
        {
            get => _enteredSerial;
            set
            {
                _enteredSerial = value;
                OnPropertyChanged(nameof(EnteredSerial));
            }
        }


        private string _generatedCode;
        public string GeneratedCode
        {
            get => _generatedCode;
            set
            {
                _generatedCode = value;
                OnPropertyChanged(nameof(GeneratedCode));
            }
        }
        public ObservableCollection<Material> Items { get; }
    = new ObservableCollection<Material>();



        public LabelViewModel()
        {
            var path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
        "LabelPrint",
        "Items.xlsx");

            // Ensure folder exists
            var folder = Path.GetDirectoryName(path);
            Directory.CreateDirectory(folder);

            // Optional safety check
            if (!File.Exists(path))
            {
                MessageBox.Show($"Items.xlsx not found.\nPlease place it here:\n{path}");
                return;
            }

            _service = new LabelService();
            Items = new ObservableCollection<Material>(
             ExcelHelper.ReadDropdown(path)
                        .Where(x => x.IsActive));
            PrintCommand = new RelayCommand(Print);
        }

        private void Print()
        {
            if (SelectedMaterial == null)
            {
                MessageBox.Show("Please select a material.");
                return;
            }

            if (string.IsNullOrWhiteSpace(EnteredSerial) ||
       !Regex.IsMatch(EnteredSerial, @"^[a-zA-Z0-9]+$"))
            {
                MessageBox.Show("Serial must be alphanumeric (no special characters).");
                return;
            }

            try
            {
                // 1️⃣ Generate barcode
                GeneratedCode = _service.GenerateLabel(
                    SelectedMaterial.MatCode,
                    SelectedDate,
                    EnteredSerial
                    );

                // 2️⃣ Folder path
                var folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "LabelPrint");

                string templatePath = Path.Combine(folder, "label.prn");
                string outputPath = Path.Combine(folder, "label1.prn");
                string batPath = Path.Combine(folder, "print.bat");

                if (!File.Exists(templatePath))
                {
                    MessageBox.Show("label.prn template not found.");
                    return;
                }

                if (!File.Exists(batPath))
                {
                    MessageBox.Show("print.bat not found.");
                    return;
                }

                // 3️⃣ Read template
                string prn = File.ReadAllText(templatePath);

                // ⚠️ Replace placeholders — must exist in PRN
                prn = prn.Replace("{BARCODE}", GeneratedCode)
                         .Replace("{MATCODE}", SelectedMaterial.MatCode)
                         .Replace("{MATDESC}", SelectedMaterial.Description);

                // 4️⃣ Write label1.prn
                File.WriteAllText(outputPath, prn);

                // 5️⃣ Get default printer
                //using var printer = new System.Drawing.Printing.PrinterSettings();
                //string printerName = printer.PrinterName;

                // 6️⃣ Call BAT
                //var psi = new System.Diagnostics.ProcessStartInfo
                //{
                //    FileName = batPath,
                //    Arguments = $"\"{printerName}\"",
                //    WorkingDirectory = folder,
                //    CreateNoWindow = true,
                //    UseShellExecute = false
                //};

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = batPath,
                    WorkingDirectory = folder,
                    CreateNoWindow = true,
                    UseShellExecute = true
                });

                MessageBox.Show("Label sent to printer ✔");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Printing failed: {ex.Message}");
            }
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }


    }
}
