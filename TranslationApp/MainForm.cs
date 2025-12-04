using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web;

namespace TranslationApp
{
    public partial class MainForm : Form
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private const string MyMemoryApiUrl = "https://api.mymemory.translated.net/get";

        private Dictionary<string, string> languages = new Dictionary<string, string>
        {
            { "Türkçe", "tr" },
            { "English", "en" },
            { "Español", "es" },
            { "Français", "fr" },
            { "Deutsch", "de" },
            { "Italiano", "it" },
            { "Português", "pt" },
            { "Русский", "ru" },
            { "العربية", "ar" },
            { "中文", "zh-Hans" },
            { "日本語", "ja" },
            { "한국어", "ko" }
        };

        public MainForm()
        {
            InitializeComponent();
            InitializeLanguages();
        }

        private void InitializeLanguages()
        {
            // Populate source and target language combo boxes
            cmbSourceLanguage.DataSource = new BindingSource(languages, null);
            cmbSourceLanguage.DisplayMember = "Key";
            cmbSourceLanguage.ValueMember = "Value";
            cmbSourceLanguage.SelectedIndex = 1; // Default to English

            cmbTargetLanguage.DataSource = new BindingSource(languages, null);
            cmbTargetLanguage.DisplayMember = "Key";
            cmbTargetLanguage.ValueMember = "Value";
            cmbTargetLanguage.SelectedIndex = 0; // Default to Turkish

            // Set up swap languages button
            btnSwapLanguages.Click += BtnSwapLanguages_Click;
            // Set up translate button
            btnTranslate.Click += BtnTranslate_Click;
        }

        private async void BtnTranslate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSourceText.Text))
            {
                MessageBox.Show("Lütfen çevrilecek metni giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string from = ((KeyValuePair<string, string>)cmbSourceLanguage.SelectedItem).Value;
                string to = ((KeyValuePair<string, string>)cmbTargetLanguage.SelectedItem).Value;
                string textToTranslate = txtSourceText.Text;

                string result = await TranslateText(textToTranslate, from, to);
                txtTranslatedText.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Çeviri sırasında hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSwapLanguages_Click(object? sender, EventArgs e)
        {
            // Swap selected languages
            var temp = cmbSourceLanguage.SelectedItem;
            cmbSourceLanguage.SelectedItem = cmbTargetLanguage.SelectedItem;
            cmbTargetLanguage.SelectedItem = temp;

            // Swap texts
            string tempText = txtSourceText.Text;
            txtSourceText.Text = txtTranslatedText.Text;
            txtTranslatedText.Text = tempText;
        }

        private async Task<string> TranslateText(string text, string from, string to)
        {
            try
            {
                // URL'de özel karakterler için kodlama yapıyoruz
                string encodedText = HttpUtility.UrlEncode(text);
                string url = $"{MyMemoryApiUrl}?q={encodedText}&langpair={from}|{to}&key=guest";

                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string responseBody = await response.Content.ReadAsStringAsync();
                
                // JSON yanıtını ayrıştır
                using (JsonDocument doc = JsonDocument.Parse(responseBody))
                {
                    if (doc.RootElement.TryGetProperty("responseData", out JsonElement responseData) &&
                        responseData.TryGetProperty("translatedText", out JsonElement translatedText))
                    {
                        return translatedText.GetString();
                    }
                    
                    // Hata mesajını kontrol et
                    if (doc.RootElement.TryGetProperty("responseStatus", out JsonElement status) && 
                        status.GetInt32() != 200)
                    {
                        string errorMessage = doc.RootElement.GetProperty("responseDetails").GetString();
                        throw new Exception($"Çeviri hatası: {errorMessage}");
                    }
                    
                    throw new Exception("Bilinmeyen çeviri hatası");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Çeviri sırasında hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }
    }
}
