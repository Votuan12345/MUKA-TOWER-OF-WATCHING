using UnityEngine;

public static class GameUtility
{
    public static string FormatCurrency(float amount)
    {
        return FormatCurrency((long)amount);
    }

    public static string FormatCurrency(long amount, int decimalPlaces = 2)
    {
        if (amount < 0)
            return "-" + FormatCurrency(-amount, decimalPlaces);

        if (amount < 1000)
            return "$" + amount.ToString();

        if (amount < 1000000)
        {
            double value = amount / 1000.0;
            return "$" + value.ToString($"F{decimalPlaces}").TrimEnd('0').TrimEnd('.').TrimEnd(',') + "K";
        }

        if (amount < 1000000000)
        {
            double value = amount / 1000000.0;
            return "$" + value.ToString($"F{decimalPlaces}").TrimEnd('0').TrimEnd('.').TrimEnd(',') + "M";
        }

        if (amount < 1000000000000L)
        {
            double value = amount / 1000000000.0;
            return "$" + value.ToString($"F{decimalPlaces}").TrimEnd('0').TrimEnd('.').TrimEnd(',') + "B";
        }

        double trillionValue = amount / 1000000000000.0;
        return "$" + trillionValue.ToString($"F{decimalPlaces}").TrimEnd('0').TrimEnd('.').TrimEnd(',') + "T";
    }

    // public static string RarityToColoredString(CharacterRarity rarity, string text = null)
    // {
    //     text ??= rarity.ToString();
    //     if (rarity == CharacterRarity.BrainrotGod)
    //     {
    //         return $"<rainb>{text}<rainb>";
    //     }
    //     else if (rarity == CharacterRarity.Secret)
    //     {
    //         return $"<secret>{text}<secret>";
    //     }
    //
    //     string colorHex = rarity switch
    //     {
    //         CharacterRarity.Common => "#00FF00", 
    //         CharacterRarity.Uncommon => "BFBFBF", 
    //         CharacterRarity.Rare => "#0070FF", 
    //         CharacterRarity.Epic => "#9300FF",
    //         CharacterRarity.Legendary => "#FDFF01", 
    //         CharacterRarity.Mythic => "#FF2A01",
    //         CharacterRarity.Secret => "#FF0000", 
    //         CharacterRarity.Galactic => "#00FFDD", 
    //         _ => "#FFFFFF"
    //     };
    //     return $"<color={colorHex}>{text}</color>";
    // }

    // public static string MutationToColoredString(CharacterMutations mutation, string text = null)
    // {
    //     text ??= mutation.ToString();
    //     string colorHex = mutation switch
    //     {
    //         CharacterMutations.Normal => "#FFFFFF", 
    //         CharacterMutations.Gold => "#FFD700", 
    //         CharacterMutations.Diamond => "#00FFFF", 
    //         CharacterMutations.Blood => "#8B0000", 
    //         CharacterMutations.Rainbow => "#FFA500",
    //         _ => "#FFFFFF"
    //     };
    //     return $"<color={colorHex}>{text}</color>";
    // }
    public static string MinuteSecondTimeFormat(float timer)
    {
        int minute = Mathf.FloorToInt(timer / 60f);
        int second = Mathf.FloorToInt(timer % 60f);
        return $"{minute:00}M:{second:00}S";
    }
    // public static int GetWeightedRandomIndex(SOBaseReward[] rewards)
    // {
    //     float totalWeight = 0f;
    //     
    //     // Calculate total weight
    //     for (int i = 0; i < rewards.Length; i++)
    //         totalWeight += rewards[i].DropRate;
    //     
    //     if (totalWeight <= 0f) return Random.Range(0, rewards.Length);
    //     
    //     float randomValue = Random.Range(0f, totalWeight);
    //     float currentWeight = 0f;
    //     
    //     // Find selected reward
    //     for (int i = 0; i < rewards.Length; i++)
    //     {
    //         currentWeight += rewards[i].DropRate;
    //         if (randomValue <= currentWeight)
    //             return i;
    //     }
    //     
    //     return rewards.Length - 1; // Fallback
    // }

}