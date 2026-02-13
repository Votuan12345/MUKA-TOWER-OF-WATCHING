using System;
using System.Collections.Generic;

[Serializable]
public class DailyGiftSaveData
{
    public string cycleResetTime;
    public List<ItemSaveData> items;
    public float totalOnlineSeconds; // Tổng thời gian online trong chu kỳ
    public string lastSaveTime; // Thời điểm save cuối cùng

    [Serializable]
    public class ItemSaveData
    {
        public int index;
        public bool claimed;
        public float requiredOnlineSeconds; // Số giây online cần để unlock
        public float accumulatedSeconds; // Số giây đã tích lũy
    }
}