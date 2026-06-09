namespace zadaniemauigaleria;

public partial class MainPage : ContentPage
{
    int dihh = 0;
    private int index = 0;
    private int numer = 0;
    public MainPage()
    {
        InitializeComponent();
    }
    private string[] zdjecia =
    {
     "kotjeden.png",
     "kotdwa.png",
     "kotrzy.png",
     "kotcztry.png"
    };
    public void wek(object sender, TextChangedEventArgs e)
    {
        if (int.TryParse(e.NewTextValue, out numer))
        {
            if (numer >= 1 && numer <= zdjecia.Length)
            {
                zdjecie.Source = zdjecia[numer - 1];
            }
        }
    }
    public void tyl(object sender, EventArgs e)
    {
        index--;
        if (index < 0)
        
            index = zdjecia.Length - 1;
            zdjecie.Source = zdjecia[index];
        
    }
        public void prz(object sender, EventArgs e)
    {
        index++;
        if (index >= zdjecia.Length)
        
            index = (0);
           
            zdjecie.Source = zdjecia[index];
        
    }

    public void zmiana(object sender, ToggledEventArgs e)

    {
        if (dihh==0)
        {
            dihh++;
            dih.BackgroundColor = Colors.Blue;
        }

        else
        {
            dihh = 0;
            dih.BackgroundColor = Color.FromArgb("#00796b");
        }

    }

    
}



//**********************************************************
// nazwa funkcji : zmiana
// opis funkcji: funkcja zmienia kolor tła po kliknięciu
// przycisku switch z rgb#00796b na Niebieski 
//
// parametry:      sender - obiekt wywołujący zdarzenie
//                 e - argument zmiany tekstu
// zwracany typ : void
// autor: Filip Dobromilski
//**********************************************************

//**********************************************************
// nazwa funkcji : wek
// opis funkcji: funkcja zmienia wyswietlane zdjecia po wpisaniu 
//               danego dla zdjecia numeru w pole tekstowe
//
// parametry:    sender - obiekt wywołujący zdarzenie
//               e - argument zmiany tekstu
// zwracany typ : void
// autor: Filip Dobromilski
//**********************************************************


//**********************************************************
// nazwa funkcji : tyl
// opis funkcji: funkcja przełącza galerie na poprzednie zdjęcie 
//
// parametry:     sender - obiekt wywołujący zdarzenie
//                e - argument zmiany tekstu
// zwracany typ : void
// autor: Filip Dobromilski
//**********************************************************

//**********************************************************
// nazwa funkcji : prz
// opis funkcji:   funkcja przełącza galerie na nastepne zdjęcie 
//
// parametry:       sender - obiekt wywołujący zdarzenie
//                  e - argument zmiany tekstu
// zwracany typ : void
// autor: Filip Dobromilski
//**********************************************************



