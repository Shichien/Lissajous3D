using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class ResistanceChangedEvent : UnityEvent<float>
{
}

public class ResistanceValueSource : MonoBehaviour
{
    [SerializeField] private float initialResistance = 1959f;
    [SerializeField] private float minResistance = 1000f;
    [SerializeField] private float maxResistance = 3000f;
    [SerializeField] private float smallStep = 1f;
    [SerializeField] private float largeStep = 10f;
    [SerializeField] private ResistanceChangedEvent resistanceChanged = new ResistanceChangedEvent();

    private float currentResistance;

    public ResistanceChangedEvent ResistanceChanged => resistanceChanged;
    public float SmallStep => smallStep;
    public float LargeStep => largeStep;

    private void Awake()
    {
        currentResistance = Mathf.Clamp(initialResistance, minResistance, maxResistance);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            AdjustResistance(-smallStep);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            AdjustResistance(smallStep);
        }

        if (Input.GetKeyDown(KeyCode.PageDown))
        {
            AdjustResistance(-largeStep);
        }

        if (Input.GetKeyDown(KeyCode.PageUp))
        {
            AdjustResistance(largeStep);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Refresh();
        }
    }

    public float GetCurrentResistance()
    {
        return currentResistance;
    }

    public void SetResistance(float newResistance, bool forceNotify = false)
    {
        float clamped = Mathf.Clamp(newResistance, minResistance, maxResistance);

        if (!forceNotify && Mathf.Approximately(clamped, currentResistance))
        {
            return;
        }

        currentResistance = clamped;
        resistanceChanged.Invoke(currentResistance);
    }

    public void AdjustResistance(float delta)
    {
        SetResistance(currentResistance + delta);
    }

    public void Refresh()
    {
        resistanceChanged.Invoke(currentResistance);
    }
}
