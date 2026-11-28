using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public abstract class SecondBrother<TPlayer> : ContolleBase<TPlayer> where TPlayer : SecondBrother<TPlayer>
{
    [SerializeField, Min(0f)] float _moveAmount = 1f;

    Action _onMoveFinished;

    public float MoveAmount => _moveAmount;
    public float Duration { get; private set; }

    public void Initialize(float duration, Action onMoveFinished)
    {
        Duration = Mathf.Max(0f, duration);
        _onMoveFinished = onMoveFinished;
    }

    public void CompleteMove()
    {
        if (_onMoveFinished == null)
        {
            ChangeState(null);
            return;
        }

        _onMoveFinished.Invoke();
    }

    public void ChangeToRandomState()
    {
        if (States == null || States.Length == 0)
        {
            Debug.LogWarning($"[{typeof(TPlayer).Name}] 遷移できるStateがありません。", this);
            ChangeState(null);
            return;
        }

        int index = UnityEngine.Random.Range(0, States.Length);
        IndexedState next = States[index];
        ChangeState(next.State);
    }

    public class IndexedState
    {
        public StateBase<TPlayer> State { get; }
        public int Index { get; }

        public IndexedState(StateBase<TPlayer> state, int index)
        {
            State = state;
            Index = index;
        }
    }

    public IndexedState[] States { get; private set; } = Array.Empty<IndexedState>();

    protected override void Awake()
    {
        base.Awake();
        States = CreateStates();
    }

    IndexedState[] CreateStates()
    {
        var created = new List<IndexedState>();
        FieldInfo[] fields = GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var player = (TPlayer)this;
        for (int i = 0; i < fields.Length; i++)
        {
            FieldInfo field = fields[i];
            var attribute = field.GetCustomAttribute<StateAttribute>();
            if (attribute == null || !typeof(StateBase<TPlayer>).IsAssignableFrom(field.FieldType))
            {
                continue;
            }

            var state = field.GetValue(this) as StateBase<TPlayer>;
            if (state == null && !field.FieldType.IsAbstract)
            {
                state = (StateBase<TPlayer>)Activator.CreateInstance(field.FieldType, new object[] { player });
                field.SetValue(this, state);
            }

            created.Add(new IndexedState(state, attribute.Index));
        }

        created.Sort((a, b) => a.Index.CompareTo(b.Index));
        return created.ToArray();
    }
}
