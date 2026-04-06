using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataManager : Singleton<DataManager>
{
    private const string CURRENT_MONEY = "CURRENT_MONEY";
    private const string PLAYER_NAME = "PLAYER_NAME";
    private const string CURRENT_SOUND = "CURRENT_SOUND";
    private const string CURRENT_MUSIC = "CURRENT_MUSIC";
    private const string CURRENT_SENSITIVITY = "CURRENT_SENSITIVITY";
    private const string CURRENT_REBIRTH = "CURRENT_REBIRTH";
    private const string CURRENT_VIBRATE = "CURRENT_VIBRATE";
    private const string CURRENT_CHARACTERS = "CURRENT_CHARACTERS";
    private const string UNLOCK_CHARACTER = "UNLOCK_CHARACTER";
    private const string CHARACTER_SKIN_UNLOCK = "CHARACTER_SKIN_UNLOCK";
    private const string CHARACTER_SKIN_EQUIPPED = "CHARACTER_SKIN_EQUIPPED";
    private const string EXCLUSIVE_CHARACTER = "EXCLUSIVE_CHARACTER";
    private const string LAST_TIME_ONLINE = "LAST_TIME_ONLINE";
    private const string TIME_REMAINING_ITEM = "TIME_REMAINING_ITEM";
    private const string OWNED_ITEM_DATA = "OWNED_ITEM_DATA";
    private const string PLAYER_HEALTH = "PLAYER_HEALTH";
    private const string PLAYER_VICTORY = "PLAYER_VICTORY";
    private const string PLAYER_SQUIDGAMES = "PLAYER_SQUIDGAMES";
    private List<string> AINames = new List<string>();
    private List<string> availableNames = new List<string>();
    private const string CHECKPOINT = "CHECKPOINT";
    private const string ISTUTATTACK = "ISTUTATACK";
    private const string ISTUTLUCKYBOX = "ISTUTLUCKYBOX";
    private const string IsTUTTELEPORT = "ISTUTTELEPORT";
    
    private void Awake()
    {
        availableNames = new List<string>(AiNameDocument.countryCodeByBotsName.Keys);
    }
    void OnRemoveAds(InAppPurchaseData.PurchaseItem purchaseItem)
    {
        if (purchaseItem.type == InAppPurchaseData.PurchaseType.RemoveAds)
        {
            PlayerPrefs.SetInt("isRemoveAds", 1);
            ES3.Save(purchaseItem.type.ToString(), true);
        }
    }
    
    public bool CheckPackPurchased(InAppPurchaseData.PurchaseType purchaseType)
    {
        return ES3.Load(purchaseType.ToString(), false);
    }
    public void CollectMoney(float income)
    {
        float currentMoney = GetCurrentMoney();
        // ES3.Save(CURRENT_MONEY, currentMoney + income);
        // UIManager.Ins.GetUI<UIGamePlay>().UpdateMoneyText();
    }

    public void DecreaseMoney(float income)
    {
        float currentMoney = GetCurrentMoney();
        // ES3.Save(CURRENT_MONEY, currentMoney - income);
        // UIManager.Ins.GetUI<UIGamePlay>().UpdateMoneyText();
    }

    public float GetCurrentMoney()
    {
        return ES3.Load(CURRENT_MONEY, 1000f);
    }

    public void SetCurrentMoney(float newMoney)
    {
        ES3.Save(CURRENT_MONEY, newMoney);
    }

    public string LoadPlayerName()
    {
        if (!ES3.KeyExists(PLAYER_NAME))
        {
            string randomName = "PLAYER_" + UnityEngine.Random.Range(1000, 9999);
            ES3.Save(PLAYER_NAME, randomName);
            return randomName;
        }

        return ES3.Load<string>(PLAYER_NAME);
    }

    public string LoadRandomPlayerName()
    {
        availableNames.Shuffle();

        foreach (string name in availableNames)
        {
            if (!AINames.Contains(name))
            {
                AINames.Add(name);
                return name;
            }
        }

        return "PLAYER_" + UnityEngine.Random.Range(10000, 99999);
    }

    public bool GetTutAttack()
    {
        return ES3.Load<bool>(ISTUTATTACK, false);
    }

    public void SetTutAttack()
    {
        ES3.Save(ISTUTATTACK, true);
    }  
    public bool GetTutLuckyBox()
    {
        return ES3.Load<bool>(ISTUTLUCKYBOX, false);
    }

    public void SetTutLuckyBox()
    {
        ES3.Save(ISTUTLUCKYBOX, true);
    }
    
    public bool GetTutTeleport()
    {
        return ES3.Load<bool>(IsTUTTELEPORT, false);
    }

    public void SetTutTeleport()
    {
        ES3.Save(IsTUTTELEPORT, true);
    }
    
    public bool GetSoundState()
    {
        return ES3.Load<bool>(CURRENT_SOUND, true);
    }

    public void SetHighestCheckPoint(int checkPoint)
    {
        var current = ES3.Load<int>(CHECKPOINT, -1);
        if(checkPoint > current)
            ES3.Save(CHECKPOINT, checkPoint);
    }
    
    public void ResetCheckPoint()
    {
        ES3.Save(CHECKPOINT, -1);
    }
    public int GetCheckPoint()
    {
       return ES3.Load<int>(CHECKPOINT, -1);
    }
    public void SetSoundState(bool state)
    {
        ES3.Save<bool>(CURRENT_SOUND, state);
    }

    public bool GetMusicState()
    {
        return ES3.Load<bool>(CURRENT_MUSIC, true);
    }

    public void SetMusicState(bool state)
    {
        ES3.Save<bool>(CURRENT_MUSIC, state);
    }

    public bool GetVibrateState()
    {
        return ES3.Load<bool>(CURRENT_VIBRATE, true);
    }

    public void SetVibrateState(bool state)
    {
        ES3.Save<bool>(CURRENT_VIBRATE, state);
    }

    public int GetCurrentRebirth()
    {
        return ES3.Load<int>(CURRENT_REBIRTH, 0);
    }

    public float GetSensitivity()
    {
        float sensitivity = ES3.Load<float>(CURRENT_SENSITIVITY, 1f);
        return Mathf.Clamp(sensitivity, 0.2f, 2.0f);
    }

    public void SetSensitivity(float value)
    {
        value = Mathf.Clamp(value, 0.2f, 2.0f);
        ES3.Save(CURRENT_SENSITIVITY, value);
    }


    public void SetCurrentRebirth(int rebirth)
    {
        ES3.Save<int>(CURRENT_REBIRTH, rebirth);
    }

    public void SetSkinUnlocked(SOCharacterSkin skinData, bool state)
    {
        ES3.Save(CHARACTER_SKIN_UNLOCK + skinData.skinType, state);
    }
    
    public bool IsSkinUnlocked(SOCharacterSkin skinData)
    {
        return ES3.Load<bool>(CHARACTER_SKIN_UNLOCK + skinData.skinType, skinData.isUnlockedByDefault);
    }
    
    public bool IsSkinEquipped(SOCharacterSkin skinData)
    {
        var currentData =  ES3.Load(CHARACTER_SKIN_EQUIPPED, CharacterSkinType.MaleBase);
        if(currentData == skinData.skinType)
            return true;
        return false;
    }
    public CharacterSkinType GetSkinEquipped()
    {
        var currentData =  ES3.Load(CHARACTER_SKIN_EQUIPPED, CharacterSkinType.MaleBase);
        return currentData;
    } 
    public void SetSkinEquipped(SOCharacterSkin skinData)
    {
        ES3.Save(CHARACTER_SKIN_EQUIPPED, skinData.skinType);
    }
    //Check Char được unlock hay chưa
    public bool IsCharacterUnlocked(string characterName)
    {
        return ES3.Load(EXCLUSIVE_CHARACTER + characterName, false);
    }

    public void SetCharacterUnlocked(string characterName)
    {
        ES3.Save(EXCLUSIVE_CHARACTER + characterName, true);
    }

    public void SetTimeRemaining(float time, string itemName)
    {
        ES3.Save(TIME_REMAINING_ITEM + itemName, time);
    }

    public float GetTimeRemaining(float time, string itemName)
    {
        return ES3.Load(TIME_REMAINING_ITEM + itemName, time);
    }

    public void SetOwnedItemData(ItemData itemData, bool state)
    {
        ES3.Save(OWNED_ITEM_DATA + itemData.itemId, state);
    }

    public bool GetOwnedItemData(ItemData itemData)
    {
        return ES3.Load(OWNED_ITEM_DATA + itemData.itemId, false);

    }

    public void AddPlayerHealth(int heath)
    {
        ES3.Save(PLAYER_HEALTH, GetCurrentHealth() + heath);
    }

    public void DecreasePlayerHealth(int heath)
    {
        if(GetCurrentHealth()<=0) return;
        ES3.Save(PLAYER_HEALTH, GetCurrentHealth() - heath);
    }
    public int GetCurrentHealth()
    {
        return ES3.Load(PLAYER_HEALTH, 0);
    }
    public void AddPlayerVictory(int victory)
    {
        ES3.Save(PLAYER_VICTORY, GetCurrentVictory() + victory);
    }

    public void DecreasePlayerVictory(int victory)
    {
        if(GetCurrentVictory()<=0) return;
        ES3.Save(PLAYER_VICTORY, GetCurrentVictory() - victory);
    }
    public int GetCurrentVictory()
    {
        return ES3.Load(PLAYER_VICTORY, 0);
    }

    public bool GetPlayerSquidGame()
    {
        return ES3.Load(PLAYER_SQUIDGAMES, false);
    }

    public void SetPlayerSquidGame(bool state)
    {
        ES3.Save(PLAYER_SQUIDGAMES, state);
    }
}