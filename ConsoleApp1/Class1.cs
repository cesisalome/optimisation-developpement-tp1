public class OrderProcessor
{
    public static void ProcessOrder(Dictionary<string, object> order)
    {
        // Vérification des détails de la commande
        ValidateOrder(order);

        // Calcul des taxes
        var taxes = CalculateTaxes(order);

        // Application d'une remise si le total dépasse un seuil
        var discount = ApplyDiscount(order);

        // Validation du paiement
        ValidatePayment(order);

        // Génération du reçu
        GenerateReceipt(order, discount, taxes);
    }

    private static void ValidateOrder(Dictionary<string, object> order)
    {
        if (!order.TryGetValue("items", out object? items) || ((List<string>)items).Count == 0)
        {
            throw new ArgumentException("La commande ne contient pas d'articles.");
        }

        if (!order.TryGetValue("total", out object? total) || (decimal)total <= 0)
        {
            throw new ArgumentException("Total de commande invalide.");
        }
    }

    private static decimal CalculateTaxes(Dictionary<string, object> order)
    {
        decimal taxRate = 0.2m;
        return (decimal)order["total"] * taxRate;
    }

    private static decimal ApplyDiscount(Dictionary<string, object> order)
    {
        decimal discount = 0;

        if ((decimal)order["total"] > 100)
        {
            discount = (decimal)order["total"] * 0.1m; // 10% de remise
        }

        return discount;
    }

    private static void ValidatePayment(Dictionary<string, object> order)
    {
        if (!order.TryGetValue("paymentStatus", out object? status) || (string)status != "paid")
        {
            throw new InvalidOperationException("La commande n'est pas payée.");
        }
    }

    private static void GenerateReceipt(Dictionary<string, object> order, decimal discount, decimal taxes)
    {
        Console.WriteLine("Reçu :");
        Console.WriteLine($"Articles : {string.Join(", ", (List<string>)order["items"])}");
        Console.WriteLine($"Total avant remise : {order["total"]}");
        Console.WriteLine($"Remise : {discount}");
        Console.WriteLine($"Taxes : {taxes}");
        Console.WriteLine($"Total final : {(decimal)order["total"] - discount + taxes}");
        Console.WriteLine("Commande traitée avec succès.");
    }
}
