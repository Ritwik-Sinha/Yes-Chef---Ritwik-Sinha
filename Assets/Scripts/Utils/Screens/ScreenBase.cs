using System;
using UnityEngine;

public abstract class ScreenBase : MonoBehaviour, IScreenBase
{
    [SerializeField] private GameObject referenceGameobject;
    private bool _isScreenActive = false;

    public bool isScreenActive { get => _isScreenActive; }

    public virtual void ShowScreen()
    {
        _isScreenActive = true;
        referenceGameobject.SetActive(true);
    }

    public virtual void HideScreen()
    {
        _isScreenActive = false;
        referenceGameobject.SetActive(false);
    }
}