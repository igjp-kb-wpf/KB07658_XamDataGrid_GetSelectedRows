using Infragistics.Windows.DataPresenter;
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

namespace KB7658_SampleApp1
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("==== List of SelectedItems.Records ====");
            foreach(DataRecord dr in xamDataGrid1.SelectedItems.Records)
            {
                foreach(Cell cell in dr.Cells)
                {
                    System.Diagnostics.Debug.Write(cell.Value.ToString());
                    if(dr.Cells.IndexOf(cell) < dr.Cells.Count - 1) System.Diagnostics.Debug.Write(", ");
                }
                System.Diagnostics.Debug.WriteLine("");
            }
        }
    }
}
