namespace MarekMarucha
{
    public partial class MainPage : ContentPage
    {
        public class Auto
        {
            public int cena { get; set; }
            public bool cGate { get; set; }
            public bool wGate { get; set; }
            public string Color { get; set; }
            public string Wheels { get; set; }
           public bool[] extra  = new bool[3];
            public Auto(string color, string wheels, bool czujnik, bool[] ex)
            {
                Color = color;
                Wheels = wheels;
                extra[0] = ex[0];
                extra[1] = ex[1];
                extra[2] = ex[2];
            }

            public Auto() {
                cena = 75000;
                Color = "Szary";
                Wheels = "Stalowe";
                cGate = false;
                wGate = false;
                extra[0] = false;
                extra[1] = false;
                extra[2] = false;
            }

            public int ColourPrice()
            {
                return 9000;
            }

            public string setColour(int i)
            {
                if (i < 0 || i > 4)
                {
                    throw new ArgumentOutOfRangeException("Index poza zakresem");
                }
                string[] colors = { "Szary", "Czerwony", "Zielony", "Zolty", "Granatowy" };
                
                return colors[i];
            }
            public int WheelsPrice()
            {
                    return 7000;
            }
            public int ExtrasPrice(int index)
            {
                switch (index)
                {
                    case 0:
                        return 6500; // Czujniki parkowania
                    case 1:
                        return 8500; // Klimatyzacja automatyczna
                    case 2:
                        return 5000; // Nawigacja
                    default:
                        throw new ArgumentOutOfRangeException("Index poza zakresem");
                }
            }

        }

        
       
        Auto myAuto = new Auto();
        public MainPage()
        {
            InitializeComponent();
           
        }

        private void OnPickerChanged(object? sender, EventArgs e)
        {
            string[] colors = { "szary.png", "czerwony.png", "zielony.png", "zolty.png", "granatowy.png" };
            Photo.Source = colors[Color.SelectedIndex];
            if (Color.SelectedIndex != 0 && !myAuto.cGate)
            {
                myAuto.cGate = true;
                myAuto.Color = myAuto.setColour(Color.SelectedIndex);
                myAuto.cena += myAuto.ColourPrice();
                  Colour.Text = "Kolor inny niż szary: 9000 zł";
                
                totalPrice.Text = $"Cena całkowita: {myAuto.cena} zł";

            }
            else if(Color.SelectedIndex == 0 && myAuto.cGate)
            {
                myAuto.cGate = false;
                myAuto.cena -= myAuto.ColourPrice();
                   Colour.Text = "";
               
                totalPrice.Text = $"Cena całkowita: {myAuto.cena} zł";
            }
        }



        private void onRadioChanged(object? sender, EventArgs e)
        {
            if(Al.IsChecked && !myAuto.wGate)
            {
                myAuto.wGate = true;
                myAuto.Wheels = "Aluminiowe";
                myAuto.cena += myAuto.WheelsPrice();
                Wheels.Text = "Felgi aluminiowe: 7000 zł";
               
                totalPrice.Text = $"Cena całkowita: {myAuto.cena} zł";
            }
            else if (!Al.IsChecked && myAuto.wGate)
            {
                myAuto.wGate = false;
                myAuto.Wheels = "Stalowe";
                myAuto.cena -= myAuto.WheelsPrice();
                Wheels.Text = "";
                totalPrice.Text = $"Cena całkowita: {myAuto.cena} zł";
            }
        }




        private void onCheckBox1Changed(object? sender, EventArgs e)
        {
            if (Czujnik.IsChecked)
            {
                myAuto.extra[0] = true;
                myAuto.cena += myAuto.ExtrasPrice(0);
                Extras1.Text = "Czujniki parkowania: 5000 zł";
                totalPrice.Text = $"Cena całkowita: {myAuto.cena} zł";
            }
            else
            {
                myAuto.extra[0] = false;
                myAuto.cena -= myAuto.ExtrasPrice(0);
                Extras1.Text = "";
                totalPrice.Text = $"Cena całkowita: {myAuto.cena} zł";
            }
        }
        private void onCheckBox2Changed(object? sender, EventArgs e)
        {
            if (Clima.IsChecked)
            {
                myAuto.extra[1] = true;
                myAuto.cena += myAuto.ExtrasPrice(1);
                Extras2.Text = "Klimatyzacja automatyczna: 8500 zł";
                totalPrice.Text = $"Cena całkowita: {myAuto.cena} zł";
            }
            else
            {
                myAuto.extra[1] = false;
                myAuto.cena -= myAuto.ExtrasPrice(1);
                Extras2.Text = "";
                totalPrice.Text = $"Cena całkowita: {myAuto.cena} zł";
            }
        }
        private void onCheckBox3Changed(object? sender, EventArgs e)
        {
            if (Naw.IsChecked)
            {
                myAuto.extra[2] = true;
                myAuto.cena += myAuto.ExtrasPrice(2);
                Extras3.Text = "Nawigacja : 4000 zł";
                totalPrice.Text = $"Cena całkowita: {myAuto.cena} zł";
            }
            else
            {
                myAuto.extra[2] = false;
                myAuto.cena -= myAuto.ExtrasPrice(2);
                Extras3.Text = "";
                totalPrice.Text = $"Cena całkowita: {myAuto.cena} zł";
            }
        }
    } }
