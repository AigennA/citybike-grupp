using System.Globalization;

namespace CityBike.Core;

public class ReceiptHelper
{
    private const int SecondsPerMinute = 60;
    private const decimal StudentDiscount = 0.1m;
    private const decimal PensionerDiscount = 0.2m;
    private const decimal StaffDiscount = 0.5m;
     private readonly PriceCalculator _priceCalculator = new();

    public string Make(string? customerName, int seconds, int bikeId, CustomerType customerType, string? email, bool sendEmail)
    {
        string receipt = "";
        receipt = receipt + Greeting(customerName);
        receipt = receipt + "Kvitto för cykel " + bikeId + "\n";
       int startedMinutes = StartedMinutes(seconds);
        decimal price = _priceCalculator.Calculate(seconds);
        receipt = receipt + "Tid: " + startedMinutes + " påbörjade minuter\n";
          receipt = receipt + "Pris före rabatt: " + FormatAmount(price) + "\n";
        
        decimal discount = Discount(price, customerType);
        
        if (discount > 0)
        {
                        receipt = receipt + "Rabatt: " + FormatAmount(discount) + "\n";
        }
        decimal amountToPay = price - discount;
                receipt = receipt + "Att betala: " + FormatAmount(amountToPay) + "\n";
       
        receipt = receipt + EmailLine(email, sendEmail);

        return receipt;
    }
    // Hälsning: med namn om det finns, annars bara "Hej!"
    private static string Greeting(string? customerName)
    {
        if (string.IsNullOrEmpty(customerName))
        {
            return "Hej!\n";
        }
        return "Hej " + customerName + "!\n";
    }

    
    // Antal påbörjade minuter: en del av en minut räknas som en hel minut
    private static int StartedMinutes(int seconds)
    {
        int startedMinutes = seconds / SecondsPerMinute;
        if (seconds % SecondsPerMinute != 0)
        {
            startedMinutes = startedMinutes + 1;
        }
        return startedMinutes;
    }

    // Rabatt beroende på kundtyp
    private static decimal Discount(decimal price, CustomerType customerType)
    {
        if (customerType == CustomerType.Student)
        {
            return price * StudentDiscount;
        }
        if (customerType == CustomerType.Pensioner)
        {
            return price * PensionerDiscount;
        }
        if (	customerType == CustomerType.Staff)
        {
            return price * StaffDiscount;
        }
        return 0;
    }
    
    // E-postraden: tom om kunden inte vill ha kvitto via e-post
    private static string EmailLine(string? email, bool sendEmail)
    {
        if (!sendEmail)
        {
            return "";
        }
        if (email != null && email.Contains('@', StringComparison.Ordinal))
        {
            return "Skickas till " + email + "\n";
        }
        return "Ingen giltig e-postadress, kvittot skickas inte\n";
    }
    
    // Belopp med två decimaler och komma, till exempel "55,00 kr"
    private static string FormatAmount(decimal amount)
    {
        return amount.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr";
    }
 }