using MovieManager.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MovieManager.Views
{
    /// <summary>
    /// Interaction logic for UploadMovieView.xaml
    /// </summary>
    public partial class UploadMovieView : UserControl
    {
        public UploadMovieView()
        {
            InitializeComponent();
        }

        private void DropArea_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effects = DragDropEffects.Copy;
            else
                e.Effects = DragDropEffects.None;

            e.Handled = true;
        }

        private void DropArea_Drop(object sender, DragEventArgs e)
        {
            if (DataContext is UploadMovieViewModel vm &&
                e.Data.GetData(DataFormats.FileDrop) is string[] files &&
                files.Any())
            {
                //MessageBox.Show(files[0].Length.ToString());
                vm.OnMovieDropped(files[0]);
            }
        }
    }
    
}
