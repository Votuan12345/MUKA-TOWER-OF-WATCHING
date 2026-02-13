using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Modern type-safe EventBus - No enums, no boxing, pure generic
/// </summary>
public class EventBus : Singleton<EventBus>
{
    private readonly Dictionary<Type, Delegate> _events = new Dictionary<Type, Delegate>();

    #region Subscribe/Unsubscribe

    public void Subscribe<T>(Action<T> callback)
    {
        var eventType = typeof(T);
        
        if (_events.TryGetValue(eventType, out var existingDelegate))
            _events[eventType] = Delegate.Combine(existingDelegate, callback);
        else
            _events[eventType] = callback;
    }

    public void Unsubscribe<T>(Action<T> callback)
    {
        var eventType = typeof(T);
        
        if (!_events.TryGetValue(eventType, out var existingDelegate)) return;
        
        var newDelegate = Delegate.Remove(existingDelegate, callback);
        
        if (newDelegate == null)
            _events.Remove(eventType);
        else
            _events[eventType] = newDelegate;
    }

    #endregion

    #region Publish

    public void Publish<T>(T eventData)
    {
        var eventType = typeof(T);
        
        if (!_events.TryGetValue(eventType, out var delegates)) return;
        
        var callbacks = delegates as Action<T>;
        callbacks?.Invoke(eventData);
    }

    #endregion

    #region Utilities

    public void Clear() => _events.Clear();
    
    public void Clear<T>() => _events.Remove(typeof(T));
    
    public bool HasSubscribers<T>() => _events.ContainsKey(typeof(T));

    #endregion
}

#region Extension Methods

public static class EventBusExtensions
{
    public static void Subscribe<T>(this MonoBehaviour mono, Action<T> callback) 
        => EventBus.Ins.Subscribe(callback);
    
    public static void Unsubscribe<T>(this MonoBehaviour mono, Action<T> callback) 
        => EventBus.Ins.Unsubscribe(callback);
    
    public static void Publish<T>(this MonoBehaviour mono, T eventData) 
        => EventBus.Ins.Publish(eventData);
}

#endregion

#region Event Data Structs

// Define your events as structs - zero allocation, type-safe
public struct PlayerDiedEvent { }

public struct SkinChangedEvent
{
    public int SkinId;
    public string SkinName;
}

public struct CharacterSoldEvent
{
    public string CharacterName;
    public int Price;
}

public struct LevelCompletedEvent
{
    public int Level;
    public float Time;
    public int Stars;
}

#endregion

// ============================================
// USAGE EXAMPLES:
// ============================================

public class ExampleUsage : MonoBehaviour
{
    void OnEnable()
    {
        // Subscribe to events
        this.Subscribe<PlayerDiedEvent>(OnPlayerDied);
        this.Subscribe<SkinChangedEvent>(OnSkinChanged);
        this.Subscribe<CharacterSoldEvent>(OnCharacterSold);
    }

    void OnDisable()
    {
        // Unsubscribe
        this.Unsubscribe<PlayerDiedEvent>(OnPlayerDied);
        this.Unsubscribe<SkinChangedEvent>(OnSkinChanged);
        this.Unsubscribe<CharacterSoldEvent>(OnCharacterSold);
    }

    void SomeMethod()
    {
        // Publish events
        this.Publish(new PlayerDiedEvent());
        
        this.Publish(new SkinChangedEvent 
        { 
            SkinId = 5, 
            SkinName = "Cool Skin" 
        });
        
        this.Publish(new CharacterSoldEvent 
        { 
            CharacterName = "John", 
            Price = 500 
        });
    }

    // Event handlers - clean and type-safe
    void OnPlayerDied(PlayerDiedEvent evt)
    {
        Debug.Log("Player died!");
    }

    void OnSkinChanged(SkinChangedEvent evt)
    {
        Debug.Log($"Skin changed to: {evt.SkinName} (ID: {evt.SkinId})");
    }

    void OnCharacterSold(CharacterSoldEvent evt)
    {
        Debug.Log($"Sold {evt.CharacterName} for ${evt.Price}");
    }
}