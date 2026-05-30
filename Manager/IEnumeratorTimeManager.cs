using GGG.Tool.Singleton;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MieMieFrameTools
{
    public class IEnumeratorTimeManager :Singleton<IEnumeratorTimeManager>{
        
        // 链式调用的队列
        private Queue<IEnumerator> enumeratorQ = new Queue<IEnumerator>();
        private bool isChaining; // 是否正在执行队列

        public IEnumeratorTimeManager BeginChain()
        {
            enumeratorQ.Clear();
            return this;
        }
         
        /// <summary>
        /// 开始执行链式调用
        /// </summary>
        private void ExecuteChain()
        {
            if (!isChaining && enumeratorQ.Count > 0)
            {
                StartCoroutine(RunChain());
            }
        }
        /// <summary>
        /// 出队跑
        /// </summary>
        /// <returns></returns>
        private IEnumerator RunChain()
        {
            isChaining = true;
            while (enumeratorQ.Count > 0)
            {
                yield return StartCoroutine(enumeratorQ.Dequeue());
            }
            isChaining = false;
        }

        #region 检查合法
        private bool CheckCount(int count)
        {
            if (count < 0)
            {
                Debug.LogError("循环次数不能为负数！");
                return false;
            }
            return true;
        }

        private bool CheckTime(float time)
        {
            if (time < 0)
            {
                Debug.LogError("等待时间不能为负数！");
                return false;
            }
            return true;
        }

        #endregion

        #region 等待固定时间秒
        public IEnumeratorTimeManager WaitTime(float waitTime, Action callback)
        {
            if (CheckTime(waitTime))
            {
                enumeratorQ.Enqueue(WaitTimeHandle(waitTime, () => callback?.Invoke()));
                ExecuteChain();
            }
            return this;
        }

        public IEnumeratorTimeManager WaitTime<T>(float waitTime, T param, Action<T> callback)
        {
            if (CheckTime(waitTime))
            {
                enumeratorQ.Enqueue(WaitTimeHandle(waitTime, () => callback?.Invoke(param)));
                ExecuteChain();
            }
            return this;
        }

        public IEnumeratorTimeManager WaitTime<T, K>(float waitTime, T param1, K param2, Action<T, K> callback)
        {
            if (CheckTime(waitTime))
            {
                enumeratorQ.Enqueue(WaitTimeHandle(waitTime, () => callback?.Invoke(param1, param2)));
                ExecuteChain();
            }
            return this;
        }

        private IEnumerator WaitTimeHandle(float waitTime, Action action)
        {
            yield return new WaitForSeconds(waitTime);
            action?.Invoke();
        }
        #endregion

        #region 等待固定时间秒（不受缩放影响）
        public IEnumeratorTimeManager WaitRealTime(float waitTime, Action callback)
        {
            if (CheckTime(waitTime))
            {
                enumeratorQ.Enqueue(WaitRealTimeHandle(waitTime, () => callback?.Invoke()));
                ExecuteChain();
            }
            return this;
        }

        public IEnumeratorTimeManager WaitRealTime<T>(float waitTime, T param, Action<T> callback)
        {
            if (CheckTime(waitTime))
            {
                enumeratorQ.Enqueue(WaitRealTimeHandle(waitTime, () => callback?.Invoke(param)));
                ExecuteChain();
            }
            return this;
        }

        public IEnumeratorTimeManager WaitRealTime<T, K>(float waitTime, T param1, K param2, Action<T, K> callback)
        {
            if (CheckTime(waitTime))
            {
                enumeratorQ.Enqueue(WaitRealTimeHandle(waitTime, () => callback?.Invoke(param1, param2)));
                ExecuteChain();
            }
            return this;
        }

        private IEnumerator WaitRealTimeHandle(float waitTime, Action action)
        {
            yield return new WaitForSecondsRealtime(waitTime);
            action?.Invoke();
        }
        #endregion

        #region 按固定时间间隔循环执行
        /// <summary>
        /// 按固定时间间隔循环执行
        /// </summary>
        /// <param name="spacing"></param>
        /// <param name="overNumber"></param>
        /// <param name="callback"></param>
        /// <returns></returns>
        public IEnumeratorTimeManager LoopTime(float spacing, int overNumber, Action callback)
        {
            if (CheckTime(spacing) && CheckCount(overNumber))
            {
                enumeratorQ.Enqueue(LoopTimeHandle(spacing, overNumber, () => callback?.Invoke()));
                ExecuteChain();
            }
            return this;
        }

        public IEnumeratorTimeManager LoopTime<T>(float spacing, int overNumber, T param, Action<T> callback)
        {
            if (CheckTime(spacing) && CheckCount(overNumber))
            {
                enumeratorQ.Enqueue(LoopTimeHandle(spacing, overNumber, () => callback?.Invoke(param)));
                ExecuteChain();
            }
            return this;
        }

        public IEnumeratorTimeManager LoopTime<T, K>(float spacing, int overNumber, T param1, K param2, Action<T, K> callback)
        {
            if (CheckTime(spacing) && CheckCount(overNumber))
            {
                enumeratorQ.Enqueue(LoopTimeHandle(spacing, overNumber, () => callback?.Invoke(param1, param2)));
                ExecuteChain();
            }
            return this;
        }

        private IEnumerator LoopTimeHandle(float spacing, int overNumber, Action action)
        {
            for (int i = 0; i < overNumber; i++)
            {
                yield return new WaitForSeconds(spacing);
                action?.Invoke();
            }
        }
        #endregion

        #region 等待固定帧执行一次
        /// <summary>
        /// 等待固定帧执行一次
        /// </summary>
        /// <param name="frameCount"></param>
        /// <param name="callback"></param>
        /// <returns></returns>
        public IEnumeratorTimeManager WaitFrame(int frameCount, Action callback)
        {
            if (CheckCount(frameCount))
            {
                enumeratorQ.Enqueue(WaitFrameHandle(frameCount, () => callback?.Invoke()));
                ExecuteChain();
            }
            return this;
        }

        public IEnumeratorTimeManager WaitFrame<T>(int frameCount, T param, Action<T> callback)
        {
            if (CheckCount(frameCount))
            {
                enumeratorQ.Enqueue(WaitFrameHandle(frameCount, () => callback?.Invoke(param)));
                ExecuteChain();
            }
            return this;
        }

        public IEnumeratorTimeManager WaitFrame<T, K>(int frameCount, T param1, K param2, Action<T, K> callback)
        {
            if (CheckCount(frameCount))
            {
                enumeratorQ.Enqueue(WaitFrameHandle(frameCount, () => callback?.Invoke(param1, param2)));
                ExecuteChain();
            }
            return this;
        }

        private IEnumerator WaitFrameHandle(int frameCount, Action action)
        {
            for (int i = 0; i < frameCount; i++)
            {
                yield return null;
            }
            action?.Invoke();
        }
        #endregion

        #region 进度反馈
        /// <summary>
        /// 进度反馈
        /// </summary>
        /// <param name="waitTime"></param>
        /// <param name="progressCallback"></param>
        /// <param name="completeCallback"></param>
        /// <returns></returns>
        public IEnumeratorTimeManager WaitTimeWithProgress(float waitTime, Action<float> progressCallback, Action completeCallback)
        {
            if (CheckTime(waitTime))
            {
                enumeratorQ.Enqueue(ProgressTimer(waitTime, progressCallback, completeCallback));
                ExecuteChain();
            }
            return this;
        }

        public IEnumeratorTimeManager WaitTimeWithProgress<T>(float waitTime, T param, Action<float, T> progressCallback, Action<T> completeCallback)
        {
            if (CheckTime(waitTime))
            {
                enumeratorQ.Enqueue(ProgressTimer(waitTime, param, progressCallback, completeCallback));
                ExecuteChain();
            }
            return this;
        }

        public IEnumeratorTimeManager WaitTimeWithProgress<T, K>(float waitTime, T param1, K param2, Action<float, T, K> progressCallback, Action<T, K> completeCallback)
        {
            if (CheckTime(waitTime))
            {
                enumeratorQ.Enqueue(ProgressTimer(waitTime, param1, param2, progressCallback, completeCallback));
                ExecuteChain();
            }
            return this;
        }

        private IEnumerator ProgressTimer(float duration, Action<float> progress, Action complete)
        {
            float startTime = Time.time;
            while (Time.time - startTime < duration)
            {
                progress?.Invoke((Time.time - startTime) / duration);
                yield return null;
            }
            complete?.Invoke();
        }

        private IEnumerator ProgressTimer<T>(float duration, T param, Action<float, T> progress, Action<T> complete)
        {
            float startTime = Time.time;
            while (Time.time - startTime < duration)
            {
                progress?.Invoke((Time.time - startTime) / duration, param);
                yield return null;
            }
            complete?.Invoke(param);
        }

        private IEnumerator ProgressTimer<T, K>(float duration, T param1, K param2, Action<float, T, K> progress, Action<T, K> complete)
        {
            float startTime = Time.time;
            while (Time.time - startTime < duration)
            {

                progress?.Invoke((Time.time - startTime) / duration, param1, param2);
                yield return null;
            }
            complete?.Invoke(param1, param2);
        }
        #endregion

        #region 等待当前帧结束执行回调
        /// <summary>
        /// 等待当前帧结束执行回调
        /// </summary>
        /// <param name="callback"></param>
        /// <returns></returns>
        public IEnumeratorTimeManager WaitForEndOfFrame(Action callback)
        {
            enumeratorQ.Enqueue(WaitForEndOfFrameHandle(callback));
            ExecuteChain();
            return this;
        }

        public IEnumeratorTimeManager WaitForEndOfFrame<T>(T param, Action<T> callback)
        {
            enumeratorQ.Enqueue(WaitForEndOfFrameHandle(param, callback));
            ExecuteChain();
            return this;
        }

        public IEnumeratorTimeManager WaitForEndOfFrame<T, K>(T param1, K param2, Action<T, K> callback)
        {
            enumeratorQ.Enqueue(WaitForEndOfFrameHandle(param1, param2, callback));
            ExecuteChain();
            return this;
        }

        private IEnumerator WaitForEndOfFrameHandle(Action callback)
        {
            yield return new WaitForEndOfFrame();
            callback?.Invoke();
        }

        private IEnumerator WaitForEndOfFrameHandle<T>(T param, Action<T> callback)
        {
            yield return new WaitForEndOfFrame();
            callback?.Invoke(param);
        }

        private IEnumerator WaitForEndOfFrameHandle<T, K>(T param1, K param2, Action<T, K> callback)
        {
            yield return new WaitForEndOfFrame();
            callback?.Invoke(param1, param2);
        }
        #endregion

        #region 无限循环执行 
        /// <summary>
        /// 放在链式的最后!
        /// </summary>
        /// <param name="spacing"></param>
        /// <param name="callback"></param>
        /// <returns></returns>
        public IEnumeratorTimeManager LoopForever(float spacing, Action callback)
        {
            if (CheckTime(spacing))
            {
                enumeratorQ.Enqueue(LoopForeverHandle(spacing, () => callback?.Invoke()));
                ExecuteChain();
            }
            return this;
        }

        public IEnumeratorTimeManager LoopForever<T>(float spacing, T param, Action<T> callback)
        {
            if (CheckTime(spacing))
            {
                enumeratorQ.Enqueue(LoopForeverHandle(spacing, () => callback?.Invoke(param)));
                ExecuteChain();
            }
            return this;
        }

        public IEnumeratorTimeManager LoopForever<T, K>(float spacing, T param1, K param2, Action<T, K> callback)
        {
            if (CheckTime(spacing))
            {
                enumeratorQ.Enqueue(LoopForeverHandle(spacing, () => callback?.Invoke(param1, param2)));
                ExecuteChain();
            }
            return this;
        }

        private IEnumerator LoopForeverHandle(float spacing, Action action)
        {
            while (true)
            {
                yield return new WaitForSeconds(spacing);
                action?.Invoke();
                //如果前期链式调用的时候把它算进去 就会卡死掉
                if (enumeratorQ.Count > 0)
                    yield break;
            }
        }
        #endregion

        public void Stop(IEnumerator func)
        {
            StopCoroutine(func);
            //停止退队的时候要还一个新的回去 不然其仍在队列之中
            if (enumeratorQ.Contains(func))
            {
                var tempQueue = new Queue<IEnumerator>();
                while (enumeratorQ.Count > 0)
                {
                    IEnumerator item = enumeratorQ.Dequeue();
                    if (item != func)
                    {
                        tempQueue.Enqueue(item);
                    }
                }
                enumeratorQ = tempQueue;
            }
        }

        public void StopAll()
        {
            StopAllCoroutines();
            enumeratorQ.Clear();
            isChaining = false;
        }
    }
}