Module Program
    Sub Main()
        Dim celsius, fahrenheit As Double

        Console.Write("Enter temperature in Celsius: ")
        celsius = Convert.ToDouble(Console.ReadLine())

        fahrenheit = (celsius * 9.0 / 5.0) + 32

        Console.WriteLine(celsius & " Celsius = " & fahrenheit & " Fahrenheit")
    End Sub
End Module
