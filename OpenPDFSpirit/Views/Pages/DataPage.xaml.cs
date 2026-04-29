using OpenPDFSpirit.ViewModels.Pages;
using Wpf.Ui.Abstractions.Controls;

namespace OpenPDFSpirit.Views.Pages
{
    public partial class DataPage : INavigableView<DataViewModel>
    {
        public DataViewModel ViewModel { get; }

        public DataPage(DataViewModel viewModel)
        {
            ViewModel = viewModel;
            DataContext = this;

            InitializeComponent();
        }
    }
}
