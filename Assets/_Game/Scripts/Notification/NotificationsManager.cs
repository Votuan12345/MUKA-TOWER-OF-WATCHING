using System;
#if UNITY_ANDROID
using Unity.Notifications.Android;
#endif

#if UNITY_IOS
using Unity.Notifications.iOS;
#endif

using UnityEngine;

public class NotificationsManager : MonoBehaviour
{
    [SerializeField]
    AndroidNotifications androidNotifications;
    [SerializeField]
    iOSNotifications iOSNotifications;

    private void OnValidate()
    {
        if (androidNotifications == null)
        {
            if (TryGetComponent(out AndroidNotifications notifications))
            {
                androidNotifications = notifications;
            }
            else
            {
                Debug.LogWarning("NotificationsManager component is missing from your scene.");
            }
        }

        if (iOSNotifications == null)
        {
            if (TryGetComponent(out iOSNotifications notifications))
            {
                iOSNotifications = notifications;
            }
            else
            {
                Debug.LogWarning("NotificationsManager component is missing from your scene.");
            }
        }
    }

    protected void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
#if UNITY_ANDROID
        androidNotifications.RequestAuthorization();
        androidNotifications.RegisterNotificationChannel();
#endif

#if UNITY_IOS
        StartCoroutine(iOSNotifications.RequestAuthorization());
#endif
    }

    private string[] notiDataBuilder = new string[]
    {
        $"Slap the troll right now!👋|Dodge troll traps and slap your opponent!👋",
        $"Parkour + slap! 😆|Fun parkour, awesome slaps! 😆",
        $"Dodge the troll, slap! ⚡| Watch out for trolls, slap them right away! 🤡",
        $"Slap to wake yourself up! 💥|Climb towers, dodge traps, slap continuously! ⚡",
        $"Troll your friend! 🤡|Slap your opponent before you get trolled! 💥",
        $"Climb the tower and slap! 🏆|Trolls everywhere, do you dare to play? 😈",
        $"Slap intensely! 🔥|Challenging parkour, slap to win! 🏆",
        $"Run & slap! 🎮|Run fast, slap hard, dodge trolls! 🔥",
        $"Watch out for the troll! 😈|Unexpected troll traps, super fun slaps! 🎮",
        $"Slap immediately! 👊|The ultimate parkour + slap challenge! 🚀",
    };
    private const int length = 10;

    private void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
#if UNITY_ANDROID
            if (notiDataBuilder[0] == null) return;
            AndroidNotificationCenter.CancelAllNotifications();
            DateTime now = DateTime.Now;
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    int offSet = (2 * (int)DateTime.Now.DayOfWeek) % length;
                    int id = (2 * i + j + offSet) % length;
                    string[] data = notiDataBuilder[id].Split('|');
                    string title = data[0];
                    string content = data[1];
                    int hour = (j == 0 ? 11 : 20);
                    int day = i;
                    if (now.Hour >= hour && i == 0)
                    {
                        day += 7;
                    }

                    DateTime fireTime = new DateTime(now.Year, now.Month, now.Day, hour, 0, 0).AddDays(day);
                    androidNotifications.SendNotification(title, content, fireTime);
                }
            }
#endif
#if UNITY_IOS
            if (notiDataBuilder[0] == null) return;
            iOSNotificationCenter.RemoveAllScheduledNotifications();
            DateTime now = DateTime.Now;
            for (int i = 0; i < 31; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    int offSet = (2 * DateTime.Now.Day) % length;
                    int id = (2 * i + j + offSet) % length;
                    string[] data = notiDataBuilder[id].ToString().Split('|');
                    string title = data[0];
                    string content = data[1];
                    int hour = (j == 0 ? 11 : 20);
                    int day = i;
                    if (now.Hour >= hour && i == 0)
                    {
                        day += DateTime.DaysInMonth(now.Year, now.Month);
                    }
                    DateTime fireTime = new DateTime(now.Year, now.Month, now.Day, hour, 0, 0).AddDays(day);
                    iOSNotifications.SendNotifications(title, content, fireTime);
                }
            }
#endif
        }
    }

    // private void OnEnable()
    // {
    //     LocalizationManager.OnLocalizeEvent += OnLocalizeChangedHander;
    // }
    //
    // private void OnDisable()
    // {
    //     LocalizationManager.OnLocalizeEvent -= OnLocalizeChangedHander;
    // }
    //
    // private void OnLocalizeChangedHander()
    // {
    //     notiDataBuilder = new[]
    //     {
    //         $"{LocalizationManager.GetTranslation("push_noti_content_1")}|{LocalizationManager.GetTranslation("push_noti_content_11")}",
    //         $"{LocalizationManager.GetTranslation("push_noti_content_2")}|{LocalizationManager.GetTranslation("push_noti_content_12")}",
    //         $"{LocalizationManager.GetTranslation("push_noti_content_3")}|{LocalizationManager.GetTranslation("push_noti_content_13")}",
    //         $"{LocalizationManager.GetTranslation("push_noti_content_4")}|{LocalizationManager.GetTranslation("push_noti_content_14")}",
    //         $"{LocalizationManager.GetTranslation("push_noti_content_5")}|{LocalizationManager.GetTranslation("push_noti_content_15")}",
    //         $"{LocalizationManager.GetTranslation("push_noti_content_6")}|{LocalizationManager.GetTranslation("push_noti_content_16")}",
    //         $"{LocalizationManager.GetTranslation("push_noti_content_7")}|{LocalizationManager.GetTranslation("push_noti_content_17")}",
    //         $"{LocalizationManager.GetTranslation("push_noti_content_8")}|{LocalizationManager.GetTranslation("push_noti_content_18")}",
    //         $"{LocalizationManager.GetTranslation("push_noti_content_9")}|{LocalizationManager.GetTranslation("push_noti_content_19")}",
    //         $"{LocalizationManager.GetTranslation("push_noti_content_10")}|{LocalizationManager.GetTranslation("push_noti_content_20")}",
    //     };
    // }
}