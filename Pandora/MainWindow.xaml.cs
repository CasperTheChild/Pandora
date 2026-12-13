using Microsoft.Win32;
using Pandora.src.Infrastructure.Persistence;
using Pandora.src.Infrastructure.Storage;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Pandora;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow 
    : Window
{
    public MainWindow()
    {
        CheckAppDataDirectory();

        InitializeComponent();
    }

    private void CheckAppDataDirectory()
    {
        if (!Directory.Exists(AppDataPath.Root))
        {
            Directory.CreateDirectory(AppDataPath.Root);
        }

        if (!Directory.Exists(AppDataPath.DataPath))
        {
            Directory.CreateDirectory(AppDataPath.DataPath);
        }

        if (!Directory.Exists(AppDataPath.MediaDirPath))
        {
            Directory.CreateDirectory(AppDataPath.MediaDirPath);
        }

        if (!Directory.Exists(AppDataPath.AudioDirPath))
        {
            Directory.CreateDirectory(AppDataPath.AudioDirPath);
        }

        if (!Directory.Exists(AppDataPath.SettingsDirPath))
        {
            Directory.CreateDirectory(AppDataPath.SettingsDirPath);
        }

        if (!File.Exists(AppDataPath.SettingsPath))
        {
            using (File.Create(AppDataPath.SettingsPath)) { };
        }

        if (!File.Exists(AppDataPath.MediaListPath))
        {
            using (File.Create(AppDataPath.MediaListPath)) { };
        }

        // create the first base medialist
    }

    public void SelectFile(object sender, RoutedEventArgs e)
    {
        var dialogue = new OpenFileDialog();

        if (dialogue.ShowDialog() == true)
        {
            string filepath = dialogue.FileName;

            // create a copy of the file in data
            string filename = dialogue.FileName.Split('\\')[^1];
            FileManager.CopyAudioFile(filepath, filename);

            // register it
            MessageBox.Show(filepath);
        }
    }
}