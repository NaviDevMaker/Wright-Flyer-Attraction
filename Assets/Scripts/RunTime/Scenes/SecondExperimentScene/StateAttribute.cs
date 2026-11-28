using System;

[AttributeUsage(AttributeTargets.Field)]
public class StateAttribute : Attribute
{
    public int Index { get; }

    public StateAttribute(int index)
    {
        Index = index;
    }
}
