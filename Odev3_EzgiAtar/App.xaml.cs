namespace Odev3_EzgiAtar
{
    public partial class App : Application
    {
        // Kullanıcıya özel Todo listesi için bu değişken şart
        public static string CurrentUserKey { get; set; }

        public App()
        {
            InitializeComponent();

            // Uygulama ilk açıldığında Giriş Sayfası (LoginPage) ile başlasın
            MainPage = new NavigationPage(new Views.LoginPage());
        }

        // DİKKAT: Eğer burada "protected override Window CreateWindow..." diye bir metod varsa
        // SİLMELİSİN. Hatanın sebebi o metodun varlığıdır.
    }
}