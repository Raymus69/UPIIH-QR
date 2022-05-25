
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using ZXing.Net.Mobile.Forms;


namespace UPIIH_QR
{
    public partial class MainPage : ContentPage
    {
        ZXingBarcodeImageView QR;
        public MainPage()
        {
            InitializeComponent();
        }

        private async void BotonGenerarQR_Clicked(object sender, EventArgs e)
        {
            QR = new ZXingBarcodeImageView
            {
                HorizontalOptions = LayoutOptions.FillAndExpand,
                VerticalOptions = LayoutOptions.FillAndExpand
            };
            QR.BarcodeFormat = ZXing.BarcodeFormat.QR_CODE;
            QR.BarcodeOptions.Width = 800;
            QR.BarcodeOptions.Height = 800;

            QR.BarcodeValue = Boleta.Text;
            stkQR.Children.Add(QR);
        }
    }
}
