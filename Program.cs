namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        string[] itemNames = { "épée", "bouclier", "potions", "Baton" };
        int[] itemQuantities = { 1, 1, 3, 8 };
        int[] itemValue = { 70, 35, 15, 2 };
        int totalQuantities = 0;
        int totalValue = 0;
        int expansiveItem = 0;
        int numberOfItem = 0;
        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine(i+1 + ". [ " + itemNames[i] + " ]  nombre : " + itemQuantities[i] + " / valeur : " + itemValue[i] + "$");
            totalQuantities += itemQuantities[i];
            int finalValue = itemQuantities[i] * itemValue[i];
            totalValue += finalValue;
            if (itemValue[i] > expansiveItem)
            {
                expansiveItem = itemValue[i];
                numberOfItem = i;
            }
        }
        Console.WriteLine("\nNombre total d'objet dans l'inventaire : " + totalQuantities + " objets");
        Console.WriteLine("\nNombre total d'argent : " + totalValue + "$");
        Console.WriteLine("\nVotre Objet le plus cher est : " + itemNames[numberOfItem] + "\nSa valeur est de : " + expansiveItem + "$");
    }
}