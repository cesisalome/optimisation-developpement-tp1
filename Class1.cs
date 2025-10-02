using System;
using System.Collections.Generic;

public class OrderProcessor
{
    public void ProcessOrder(Dictionary<string, object> order)
    {
        // Vérification des détails de la commande
        if (!order.ContainsKey("items") || ((List<string>)order["items"]).Count == 0)
        {
            Console.WriteLine("Erreur : La commande ne contient pas d'articles.");
            return;
        }
        if (!order.ContainsKey("total") || (decimal)order["total"] <= 0)
        {
            Console.WriteLine("Erreur : Le total de la commande est invalide.");
            return;
        }

        // Calcul des taxes
        decimal taxRate = 0.2m;
        decimal taxes = (decimal)order["total"] * taxRate;

        // Application d'une remise si le total dépasse un seuil
        decimal discount = 0;
        if ((decimal)order["total"] > 100)
        {
            discount = (decimal)order["total"] * 0.1m; // 10% de remise
        }

        // Validation du paiement
        if (!order.ContainsKey("paymentStatus") || (string)order["paymentStatus"] != "paid")
        {
            Console.WriteLine("Erreur : La commande n'est pas payée.");
            return;
        }

        // Génération du reçu
        Console.WriteLine("Reçu :");
        Console.WriteLine($"Articles : {string.Join(", ", (List<string>)order["items"])}");
        Console.WriteLine($"Total avant remise : {order["total"]}");
        Console.WriteLine($"Remise : {discount}");
        Console.WriteLine($"Taxes : {taxes}");
        Console.WriteLine($"Total final : {(decimal)order["total"] - discount + taxes}");
        Console.WriteLine("Commande traitée avec succès.");
    }
}
