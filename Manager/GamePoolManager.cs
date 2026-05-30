using GGG.Tool;
using GGG.Tool.Singleton;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

public class GamePoolManager : Singleton<GamePoolManager>
{
    //需要先缓存我们要缓存的对象（外面先配置对象）
    //缓存
    //让外部可以获取对象
    //回收对象
    [System.Serializable]
    private class PoolItem
    {
        public string ItemName;
        public GameObject Item;
        public int InitMaxCount;
    }

    [SerializeField]private List<PoolItem> _configPoolItem;
    private Dictionary<string,Queue<GameObject>> _poolCenter=new Dictionary<string,Queue<GameObject>>();
    private GameObject _poolItemParent;

    private void Start()
    {
        _poolItemParent = new GameObject("对象池Item的父对象");
        _poolItemParent.transform.SetParent(this.transform);
        InitPool();
    }

    private void InitPool()
    {
        //判断外部配饰是否为空
        if (_configPoolItem.Count == 0) return;

        for(var i=0;i< _configPoolItem.Count; i++)
        {
            for(int j=0;j< _configPoolItem[i].InitMaxCount; j++)
            {
                var item=Instantiate(_configPoolItem[i].Item);
                item.SetActive(false);
                item.transform.SetParent(_poolItemParent.transform);
                //判断池子中有没有存这个对象的池子
                if (!_poolCenter.ContainsKey(_configPoolItem[i].ItemName))
                {
                    //没有，那么需要创建一个池子
                    _poolCenter.Add(_configPoolItem[i].ItemName, new Queue<GameObject>());
                    _poolCenter[_configPoolItem[i].ItemName].Enqueue(item);
                }
                else
                {
                    _poolCenter[_configPoolItem[i].ItemName].Enqueue(item);
                }
            }
        }
    }

    public void TryGetPoolItem(string name,Vector3 position,Quaternion rotation)
    {
        if (_poolCenter.ContainsKey(name))
        {
            //判断有没有一个叫name的池子存在
            var item=_poolCenter[name].Dequeue();
            item.transform.position = position;
            item.transform.rotation = rotation;
            item.SetActive(true);
            _poolCenter[name].Enqueue(item);
        }
        else
        {
            DevelopmentToos.WTF("当前申请的池子不存在，申请的池子名为"+name);
        }
    }

    public GameObject TryGetPoolitem(string name)
    {
        if (_poolCenter.ContainsKey(name))
        {
            //判断有没有一个叫name的池子存在
            var item = _poolCenter[name].Dequeue();
            item.SetActive(true);
            _poolCenter[name].Enqueue(item);
            return item;
        }
        DevelopmentToos.WTF("当前申请的池子不存在，申请的池子名为" + name);
        return null;
    }
}
