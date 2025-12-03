using Newtonsoft.Json;
using System.Net;

namespace MyEpicBTCalc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void getRate_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (
                    (currencySelector.SelectedItem.ToString() != "USD" &&
                    currencySelector.SelectedItem.ToString() != "EUR") ||
                    currencySelector.SelectedItem == null
                    )
                {
                    MessageBox.Show("Error", "VALUUTA ON VALIMATA");
                }
                else if (currencySelector.SelectedItem.ToString() == "USD")
                {
                    BitcoinRates newRate = BitcoinRates();
                    float result = (float)(float.Parse(bitcoinAmountInput.Text) *
                        newRate.Data.BTCUSD.VALUE);
                    bitcoinResultLabel.Text = result.ToString();
                }
                else if (currencySelector.SelectedItem.ToString() == "EUR")
                {
                    BitcoinRates newRate = BitcoinRates();
                    float result = (float)(float.Parse(bitcoinAmountInput.Text) *
                        newRate.Data.BTCEUR.VALUE);
                    bitcoinResultLabel.Text = result.ToString();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Tekkis viga, vea detailid: {ex.Message}", $"{ex}");
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public BitcoinRates BitcoinRates()
        {
            string URL = "https://data-api.coindesk.com/index/cc/v1/latest/tick?market=cadli&instruments=BTC-USD,BTC-EUR&apply_mapping=true&api_key=c67c6d741d9ca85986c641129bae74e7368fe9e1d1907ccabad0b3c9cfa69aaf";

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(URL);
            var webResponse = request.GetResponse();
            var webStream = webResponse.GetResponseStream();

            BitcoinRates newbitcoin;
            using (var responseReader = new StreamReader(webStream))
            {
                var data = responseReader.ReadToEnd();
                newbitcoin = JsonConvert.DeserializeObject<BitcoinRates>(data);
            }
            return newbitcoin;
        }
    }
}
