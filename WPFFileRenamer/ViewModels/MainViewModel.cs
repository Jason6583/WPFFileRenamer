using ForexArbitrage.Client.Commons;
using Microsoft.Win32;
using System.IO;
using System.Windows.Input;

namespace WPFFileRenamer.ViewModels
{
    public class MainViewModel:BindableBase
    {
        private string oldName;
        public string OldName
        {
            get { return this.oldName; }
            set { this.SetProperty(ref this.oldName, value); }
        }

        private string newName;
        public string NewName
        {
            get { return this.newName; }
            set { this.SetProperty(ref this.newName, value); }
        }
        private string directoryPath;
        public string DirectoryPath
        {
            get { return this.directoryPath; }
            set { this.SetProperty(ref this.directoryPath,value); }
        }

        private ICommand renameCommand;
        public ICommand RenameCommand
        {
            get { return this.renameCommand??(this.renameCommand=new RelayCommand(this.Rename)); }
        }
        private void Rename()
        {
            var openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                var fileName = openFileDialog.FileName;
                var dir = Path.GetDirectoryName(fileName);
                this.DirectoryPath = dir;
                this.RenameFilesWithField(dir, this.OldName, this.NewName);
            }
        }

        private void RenameFilesWithField(string directoryPath, string searchField, string newField)
        {
            // 获取目录下所有文件
            string[] files = Directory.GetFiles(directoryPath);

            foreach (string file in files)
            {
                // 获取文件名
                string fileName = Path.GetFileName(file);
                // 检查文件名是否包含指定的字段
                if (fileName.Contains(searchField))
                {
                    // 构建新的文件名
                    string newFileName = fileName.Replace(searchField, newField);
                    string newFilePath = Path.Combine(directoryPath, newFileName);

                    // 重命名文件
                    File.Move(file, newFilePath);
                    Console.WriteLine($"文件 {fileName} 已重命名为 {newFileName}");
                }
            }
        }

        private ICommand selectDirectoryCommand;
        public ICommand SelectDirectoryCommand
        {
            get { return this.selectDirectoryCommand ?? (this.selectDirectoryCommand=new RelayCommand(this.SelectDirectory)); }
        }

        private void SelectDirectory()
        {
            var openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                var fileName = openFileDialog.FileName;
                var dir = Path.GetDirectoryName(fileName);
                this.DirectoryPath = dir;
            }
        }
    }
}
