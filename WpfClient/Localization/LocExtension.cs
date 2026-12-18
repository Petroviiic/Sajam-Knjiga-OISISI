using System;
using System.Windows.Data;
using System.Windows.Markup;

namespace WpfClient.Localization
{
    /// <summary>
    /// Markup extension koji omogucava kraci zapis u XAML-u:
    ///   Text="{loc:Loc AddAuthor_FirstNameLabel}"
    /// umesto dugackog Binding sintaksa. 
    /// </summary>
    public class LocExtension : MarkupExtension
    {
        public string Key { get; set; }

        public LocExtension() { }

        public LocExtension(string key)
        {
            Key = key;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            Binding binding = new Binding($"[{Key}]")
            {
                Source = LocalizationManager.Instance,
                Mode = BindingMode.OneWay
            };

            return binding.ProvideValue(serviceProvider);
        }
    }
}