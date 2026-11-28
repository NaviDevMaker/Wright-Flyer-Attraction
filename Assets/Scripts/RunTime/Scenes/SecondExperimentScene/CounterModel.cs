public class CounterModel : ModelBase
{
    public int Count { get; private set; }
    public int MaxCount { get; }
    public float Interval { get; }
    public float MoveAmount { get; }
    public float Timer { get; private set; }
    public bool IsAllCountted { get; private set; }

    public CounterModel(int maxCount, float interval, float moveAmount)
    {
        MaxCount = maxCount;
        Interval = interval;
        MoveAmount = moveAmount;
        Reset();
    }

    public void Reset()
    {
        Count = 0;
        Timer = 0f;
        IsAllCountted = MaxCount <= 0;
    }

    public bool Tick(float deltaTime, float absoluteMovement)
    {
        if (IsAllCountted)
        {
            return false;
        }

        if (absoluteMovement < MoveAmount)
        {
            Timer = 0f;
            return false;
        }

        Timer += deltaTime;
        bool changed = false;
        while (Timer >= Interval && !IsAllCountted)
        {
            Timer -= Interval;
            changed |= AddCount();
        }

        return changed;
    }

    bool AddCount()
    {
        if (Count >= MaxCount)
        {
            IsAllCountted = true;
            Timer = 0f;
            return false;
        }

        Count++;
        if (Count >= MaxCount)
        {
            Count = MaxCount;
            IsAllCountted = true;
            Timer = 0f;
        }

        return true;
    }
}
