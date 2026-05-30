using GGG.Tool;
using GGG.Tool.Singleton;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEventManager : SingletonNonMono<GameEventManager>
{
    private interface IEventHelp
    {

    }

    private class EventHelp : IEventHelp
    {
        private event Action _action;

        public EventHelp(Action action)
        {
            //第一次实例的时候，也就是说只会执行这一次
            _action=action;
        }

        //增加事件的注册函数
        public void AddCall(Action action)
        {
            _action += action;
        }

        //调用事件
        public void Call()
        {
            _action?.Invoke();
        }

        //移除事件
        public void Remove(Action action)
        {
            _action -= action;
        }
    }

    private class EventHelp<T> : IEventHelp
    {
        private event Action<T> _action;

        public EventHelp(Action<T> action)
        {
            //第一次实例的时候，也就是说只会执行这一次
            _action = action;
        }

        //增加事件的注册函数
        public void AddCall(Action<T> action)
        {
            _action += action;
        }

        //调用事件
        public void Call(T value)
        {
            _action?.Invoke(value);
        }

        //移除事件
        public void Remove(Action<T> action)
        {
            _action -= action;
        }
    }

    private class EventHelp<T1,T2> : IEventHelp
    {
        private event Action<T1, T2> _action;

        public EventHelp(Action<T1, T2> action)
        {
            //第一次实例的时候，也就是说只会执行这一次
            _action = action;
        }

        //增加事件的注册函数
        public void AddCall(Action<T1, T2> action)
        {
            _action += action;
        }

        //调用事件
        public void Call(T1 value,T2 value1)
        {
            _action?.Invoke(value, value1);
        }

        //移除事件
        public void Remove(Action<T1, T2> action)
        {
            _action -= action;
        }
    }

    private class EventHelp<T1, T2, T3> : IEventHelp
    {
        private event Action<T1, T2, T3> _action;

        public EventHelp(Action<T1, T2, T3> action)
        {
            //第一次实例的时候，也就是说只会执行这一次
            _action = action;
        }

        //增加事件的注册函数
        public void AddCall(Action<T1, T2, T3> action)
        {
            _action += action;
        }

        //调用事件
        public void Call(T1 value, T2 value1, T3 value2)
        {
            _action?.Invoke(value, value1, value2);
        }

        //移除事件
        public void Remove(Action<T1, T2, T3> action)
        {
            _action -= action;
        }
    }

    private class EventHelp<T1, T2, T3, T4> : IEventHelp
    {
        private event Action<T1, T2, T3, T4> _action;

        public EventHelp(Action<T1, T2, T3, T4> action)
        {
            _action = action;
        }

        public void AddCall(Action<T1, T2, T3, T4> action)
        {
            _action += action;
        }

        public void Call(T1 value, T2 value1, T3 value2, T4 value3)
        {
            _action?.Invoke(value, value1, value2, value3);
        }

        public void Remove(Action<T1, T2, T3, T4> action)
        {
            _action -= action;
        }
    }

    private class EventHelp<T1, T2, T3, T4, T5> : IEventHelp
    {
        private event Action<T1, T2, T3, T4, T5> _action;

        public EventHelp(Action<T1, T2, T3, T4, T5> action)
        {
            //第一次实例的时候，也就是说只会执行这一次
            _action = action;
        }

        //增加事件的注册函数
        public void AddCall(Action<T1, T2, T3, T4, T5> action)
        {
            _action += action;
        }

        //调用事件
        public void Call(T1 value, T2 value1, T3 value2, T4 value3, T5 value4)
        {
            _action?.Invoke(value, value1, value2, value3, value4);
        }

        //移除事件
        public void Remove(Action<T1, T2, T3, T4, T5> action)
        {
            _action -= action;
        }
    }

    private class EventHelp<T1, T2, T3, T4, T5, T6> : IEventHelp
    {
        private event Action<T1, T2, T3, T4, T5, T6> _action;

        public EventHelp(Action<T1, T2, T3, T4, T5, T6> action)
        {
            //第一次实例的时候，也就是说只会执行这一次
            _action = action;
        }

        //增加事件的注册函数
        public void AddCall(Action<T1, T2, T3, T4, T5, T6> action)
        {
            _action += action;
        }

        //调用事件
        public void Call(T1 value, T2 value1, T3 value2, T4 value3, T5 value4, T6 value5)
        {
            _action?.Invoke(value, value1, value2, value3, value4, value5);
        }

        //移除事件
        public void Remove(Action<T1, T2, T3, T4, T5, T6> action)
        {
            _action -= action;
        }
    }


    private Dictionary<string,IEventHelp> _eventCenter=new Dictionary<string,IEventHelp>();

    /// <summary>
    /// 添加事件监听
    /// </summary>
    /// <param name="eventName">事件监听</param>
    /// <param name="action">回调函数</param>
    public void AddEventListening(string eventName,Action action)
    {
        if(_eventCenter.TryGetValue(eventName,out var e))
        {
            (e as EventHelp)?.AddCall(action);
        }
        else
        {
            //如果事件中心不存在叫这个名字的事件
            _eventCenter.Add(eventName,new EventHelp(action));
        }
    }

    public void AddEventListening<T>(string eventName, Action<T> action)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T>)?.AddCall(action);
        }
        else
        {
            //如果事件中心不存在叫这个名字的事件
            _eventCenter.Add(eventName, new EventHelp<T>(action));
        }
    }

    public void AddEventListening<T1, T2>(string eventName, Action<T1, T2> action)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2>)?.AddCall(action);
        }
        else
        {
            //如果事件中心不存在叫这个名字的事件
            _eventCenter.Add(eventName, new EventHelp<T1, T2>(action));
        }
    }

    public void AddEventListening<T1, T2, T3>(string eventName, Action<T1, T2, T3> action)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2, T3>)?.AddCall(action);
        }
        else
        {
            //如果事件中心不存在叫这个名字的事件
            _eventCenter.Add(eventName, new EventHelp<T1, T2, T3>(action));
        }
    }

    public void AddEventListening<T1, T2, T3, T4>(string eventName, Action<T1, T2, T3, T4> action)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2, T3, T4>)?.AddCall(action);
        }
        else
        {
            _eventCenter.Add(eventName, new EventHelp<T1, T2, T3, T4>(action));
        }
    }

    public void AddEventListening<T1, T2, T3, T4, T5>(string eventName, Action<T1, T2, T3, T4, T5> action)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2, T3, T4, T5>)?.AddCall(action);
        }
        else
        {
            //如果事件中心不存在叫这个名字的事件
            _eventCenter.Add(eventName, new EventHelp<T1, T2, T3, T4, T5>(action));
        }
    }

    public void AddEventListening<T1, T2, T3, T4, T5, T6>(string eventName, Action<T1, T2, T3, T4, T5, T6> action)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2, T3, T4, T5, T6>)?.AddCall(action);
        }
        else
        {
            //如果事件中心不存在叫这个名字的事件
            _eventCenter.Add(eventName, new EventHelp<T1, T2, T3, T4, T5, T6>(action));
        }
    }

    /// <summary>
    /// 呼叫事件
    /// </summary>
    /// <param name="eventName"></param>
    public void CallEvent(string eventName)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp)?.Call();
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法执行该事件");
        }
    }

    public void CallEvent<T>(string eventName,T value)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T>)?.Call(value);
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法执行该事件");
        }
    }

    public void CallEvent<T1, T2>(string eventName,T1 value,T2 value1)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2>)?.Call(value, value1);
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法执行该事件");
        }
    }

    public void CallEvent<T1, T2, T3>(string eventName, T1 value, T2 value1, T3 value2)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2, T3>)?.Call(value, value1, value2);
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法执行该事件");
        }
    }

    public void CallEvent<T1, T2, T3, T4>(string eventName, T1 value, T2 value1, T3 value2, T4 value3)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2, T3, T4>)?.Call(value, value1, value2, value3);
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法执行该事件");
        }
    }

    public void CallEvent<T1, T2, T3, T4, T5>(string eventName, T1 value, T2 value1, T3 value2, T4 value3, T5 value4)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2, T3, T4, T5>)?.Call(value, value1, value2, value3, value4);
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法执行该事件");
        }
    }

    public void CallEvent<T1, T2, T3, T4, T5, T6>(string eventName, T1 value, T2 value1, T3 value2, T4 value3, T5 value4, T6 value5)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2, T3, T4, T5, T6>)?.Call(value, value1, value2, value3, value4, value5);
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法执行该事件");
        }
    }

    /// <summary>
    /// 移除事件
    /// </summary>
    /// <param name="eventName"></param>
    /// <param name="action"></param>
    public void RemoveEvent(string eventName,Action action)
    {
        if( _eventCenter.TryGetValue(eventName,out var e))
        {
            (e as EventHelp)?.Remove(action);
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法移除");
        }
    }

    public void RemoveEvent<T>(string eventName, Action<T> action)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T>)?.Remove(action);
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法移除");
        }
    }

    public void RemoveEvent<T1, T2>(string eventName, Action<T1, T2> action)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2>)?.Remove(action);
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法移除");
        }
    }

    public void RemoveEvent<T1, T2, T3>(string eventName, Action<T1, T2, T3> action)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2, T3>)?.Remove(action);
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法移除");
        }
    }

    public void RemoveEvent<T1, T2, T3, T4>(string eventName, Action<T1, T2, T3, T4> action)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2, T3, T4>)?.Remove(action);
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法移除");
        }
    }

    public void RemoveEvent<T1, T2, T3, T4, T5>(string eventName, Action<T1, T2, T3, T4, T5> action)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2, T3, T4, T5>)?.Remove(action);
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法移除");
        }
    }

    public void RemoveEvent<T1, T2, T3, T4, T5, T6>(string eventName, Action<T1, T2, T3, T4, T5, T6> action)
    {
        if (_eventCenter.TryGetValue(eventName, out var e))
        {
            (e as EventHelp<T1, T2, T3, T4, T5, T6>)?.Remove(action);
        }
        else
        {
            DevelopmentToos.WTF($"当前未找到==>{eventName}<==的事件，无法移除");
        }
    }
}