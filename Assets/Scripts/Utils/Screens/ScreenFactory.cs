using System;
using System.Collections.Generic;
using UnityEngine;
public abstract class ScreenFactory : Singleton<ScreenFactory>, IScreenFactory
{
    [SerializeField] protected List<ScreenBase> screens;
    public T GetScreen<T>() where T : ScreenBase
    {
        var screen = default(T);
        foreach (var item in screens)
        {
            if (item is T)
            {
                screen = (T)item;
                return screen;
            }
        }
        return screen;
    }

}