namespace Calculator;

public partial class MainPage : ContentPage
{
    private double firstNumber = 0;
    private double secondNumber = 0;
    private string currentOperator = ""; // + - * / =
    private bool isFirstNumberAfterOperator = true;
    public MainPage()
    {
        InitializeComponent();
        Display.Text = "0";
    }


    private void OnNumberPressed(object? sender, EventArgs e)
    {
        if (sender is not Button pressedButton)
            return;
        
        // Eğer ekranda "Hata" yazıyorsa, temizle
        if (Display.Text == "Hata")
        {
            Display.Text = "0";
        }
        
        if (isFirstNumberAfterOperator || Display.Text == "0")
        {
            Display.Text = pressedButton.Text;
            isFirstNumberAfterOperator = false;
        }
        else
        {
            Display.Text = Display.Text + pressedButton.Text;
        }
    }

    private void OnOperatorPressed(object? sender, EventArgs e)
    {
        if (sender is not Button pressedButton)
            return;

        // Eğer ekran boşsa veya "Hata" yazıyorsa, işlem yapma
        if (string.IsNullOrEmpty(Display.Text) || Display.Text == "Hata")
        {
            if (Display.Text == "Hata")
            {
                Display.Text = "0";
            }
            return;
        }

        if (isFirstNumberAfterOperator)
        {
            currentOperator = pressedButton.Text;
            return;
        }
        
        isFirstNumberAfterOperator = true;
        if (currentOperator == "")
        {
            currentOperator = pressedButton.Text;
            if (Double.TryParse(Display.Text, out double parsedValue))
            {
                firstNumber = parsedValue;
            }
            else
            {
                Display.Text = "Hata";
                return;
            }
          
        }
        else
        {
            if (Double.TryParse(Display.Text, out double parsedValue))
            {
                secondNumber = parsedValue;
            }
            else
            {
                Display.Text = "Hata";
                return;
            }
            
            double result = 0;
            switch (currentOperator)
            {
                case "+" :   result = firstNumber + secondNumber; break;
                case "-" :   result = firstNumber - secondNumber; break;
                case "*" :   result = firstNumber * secondNumber; break;
                case "/" :   
                    // Sıfıra bölme kontrolü
                    if (secondNumber == 0)
                    {
                        Display.Text = "Hata";
                        currentOperator = "";
                        return;
                    }
                    result = firstNumber / secondNumber; 
                    break;
                
                
            }

            Display.Text = result.ToString();
            currentOperator = pressedButton.Text;
            if(pressedButton.Text == "=") currentOperator = "";
            firstNumber = result;
            
        }
    }

    // CE (Clear Entry) - Sadece mevcut girişi temizler
    private void OnClearEntryPressed(object? sender, EventArgs e)
    {
        Display.Text = "0";
        isFirstNumberAfterOperator = true;
    }

    // C (Clear All) - Tüm hesaplamayı sıfırlar
    private void OnClearAllPressed(object? sender, EventArgs e)
    {
        Display.Text = "0";
        firstNumber = 0;
        secondNumber = 0;
        currentOperator = "";
        isFirstNumberAfterOperator = true;
    }

    // Karekök ve kare fonksiyonları
    private void OnFunctionPressed(object? sender, EventArgs e)
    {
        if (sender is not Button pressedButton || string.IsNullOrEmpty(Display.Text))
            return;
        
        try
        {
            double currentValue = Double.Parse(Display.Text);
            double result = 0;
            
            if (pressedButton.Text == "√")
            {
                // Karekök işlemi - negatif sayılar için kontrol
                if (currentValue < 0)
                {
                    Display.Text = "Hata";
                    return;
                }
                result = Math.Sqrt(currentValue);
            }
            else if (pressedButton.Text == "x²")
            {
                // Kare işlemi
                result = currentValue * currentValue;
            }
            
            Display.Text = result.ToString();
            isFirstNumberAfterOperator = true;
            
            // Eğer bir işlem devam ediyorsa, sonucu firstNumber olarak ayarla
            if (currentOperator != "")
            {
                firstNumber = result;
            }
        }
        catch
        {
            Display.Text = "Hata";
        }
    }

    // Ondalık nokta butonu
    private void OnDecimalPressed(object? sender, EventArgs e)
    {
        if (isFirstNumberAfterOperator)
        {
            Display.Text = "0.";
            isFirstNumberAfterOperator = false;
        }
        else
        {
            // Eğer zaten bir ondalık nokta varsa, tekrar ekleme
            if (!Display.Text.Contains("."))
            {
                Display.Text = Display.Text + ".";
            }
        }
    }
}