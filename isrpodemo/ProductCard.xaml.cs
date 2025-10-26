using System.Windows;
using System.Windows.Controls;

namespace isrpodemo
{
    public partial class ProductCard : UserControl
    {
        // DependencyProperty для пути к изображению
        public static readonly DependencyProperty ImagePathProperty =
            DependencyProperty.Register("ImagePath", typeof(string), typeof(ProductCard), new PropertyMetadata(string.Empty));

        public string ImagePath
        {
            get { return (string)GetValue(ImagePathProperty); }
            set { SetValue(ImagePathProperty, value); }
        }

        // DependencyProperty для описания
        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.Register("Description", typeof(string), typeof(ProductCard), new PropertyMetadata(string.Empty));

        public string Description
        {
            get { return (string)GetValue(DescriptionProperty); }
            set { SetValue(DescriptionProperty, value); }
        }

        public ProductCard()
        { 
            // Устанавливаем DataContext на себя, чтобы binding работал внутри UserControl
            this.DataContext = this;
        }
    }
}