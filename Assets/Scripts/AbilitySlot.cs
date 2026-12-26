using UnityEngine;

public class AbilitySlot
{
    public AbilityData Data { get; private set; }
    public float Remaining { get; private set; }
    public bool IsReady => Remaining <= 0f;

    public AbilitySlot(AbilityData data)
    {
        Data = data;
    }

    public void Tick(float deltaTime)
    {
        Remaining -= deltaTime;
    }

    public void StartCooldown(float multiplier, float extraTime)
    {
        Remaining = Data.Cooldown * multiplier + extraTime;
    }
}
