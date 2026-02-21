using Microsoft.UI;
using Microsoft.UI.Windowing;
using Persistance;
using System;
using System.Runtime.InteropServices;
using Windows.Graphics;

namespace Quantik
{
    public partial class App : Application
    {
        public GestionnaireDeDonnee GestionnaireDeDonnee;

        public App()
        {
            GestionnaireDeDonnee = new("../../../../../Persistance/Donnee");
            InitializeComponent();
        }



        

        private void FermetureDeLaFenetre(object? sender, EventArgs e)
        {
            //Sauvegarde des données avant la fermeture
            GestionnaireDeDonnee.Sauvegarde();

            if (sender is Window fenetre)
                fenetre.Destroying -= FermetureDeLaFenetre;
        }

        struct RECT
        {
            public int Gauche;
            public int Haut;
            public int Droite;
            public int Bas;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            const int width = 1425;
            const int height = 850;

            Window fenetre = new(new NavigationPage(new Accueil(ref GestionnaireDeDonnee)))
            {
                Height = height,
                Width = width,
            };


#if WINDOWS
            Microsoft.Maui.Handlers.WindowHandler.Mapper.AppendToMapping(nameof(IWindow), (handler, view) =>
            {
                Microsoft.UI.Xaml.Window nativeWindow = handler.PlatformView;
                nativeWindow.Activate();


                // Obtenir l'identifiant de la fenêtre
                IntPtr windowHandle = WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow);

                WindowId windowId = Win32Interop.GetWindowIdFromWindow(windowHandle);
                AppWindow appWindow = AppWindow.GetFromWindowId(windowId);


                // Obtenir la taille de l'écran
                DisplayInfo displayInfo = DeviceDisplay.MainDisplayInfo;
                double screenWidth = displayInfo.Width;
                double screenHeight = displayInfo.Height;

                // Obtenir la taille de la barre des tâches
                [DllImport("user32.dll")]
                static extern bool SystemParametersInfo(uint uiAction, uint uiParem, ref RECT pvParam, uint fWinIni);
                const uint SPI_GETWORKAREA = 48;

                RECT coordonneeDeLEspaceDeTravail = new();
                SystemParametersInfo(SPI_GETWORKAREA, 0, ref coordonneeDeLEspaceDeTravail, 0);


                // Déplacer la fenêtre au centre de l'écran
                if (appWindow.Size.Height < coordonneeDeLEspaceDeTravail.Bas)
                    appWindow.Move(new PointInt32((int)(screenWidth - appWindow.Size.Width) / 2, (int)(screenHeight - appWindow.Size.Height) / 2));
                else
                    appWindow.Move(new PointInt32((int)(screenWidth - appWindow.Size.Width) / 2, coordonneeDeLEspaceDeTravail.Haut));
            });
#endif


            // S'abonner à l'évènement de fermeture de la fenêtre
            fenetre.Destroying += FermetureDeLaFenetre;


            return fenetre;
        }
    }
}