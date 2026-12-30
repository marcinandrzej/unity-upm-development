using MA.Fading.Fades;
using MA.Fading.Interpolations;
using MA.Fading.Results;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MA.Fading.Channels
{
    public class FadeChannel
    {
        private bool _visible;
        private float _alpha;
        private bool _alphaChanged;
        private EChannelUpdateFlag _updateFlag;
        private readonly Stack<Fade> _fadesPool;
        private readonly Dictionary<int, Fade> _idToFadeDict;
        private readonly List<int> _fadingList;
        private readonly List<int> _invalidBufferList;
        private readonly List<(int id, Fade fade)> _inactiveBufferList;
        private readonly List<(int id, Fade fade)> _completedBufferList;
        private readonly List<Action> _callbacksBufferList;

        public float Alpha => _visible ? _alpha : 0f;

        public bool HasAlphaChanged => _alphaChanged;

        public bool RequiresUpdate => _fadingList.Count > 0 || (_updateFlag != EChannelUpdateFlag.None);

        public FadeChannel() : this(true) 
        {

        }

        public FadeChannel(bool visible)
        {
            this._visible = visible;
            _updateFlag = EChannelUpdateFlag.None;
            _alpha = 0f;
            _alphaChanged = false;
            _fadesPool = new();
            _idToFadeDict = new();
            _fadingList = new();
            _invalidBufferList = new();
            _inactiveBufferList = new();
            _completedBufferList = new();
            _callbacksBufferList = new();
        }

        public bool TryShow()
        {
            if (_visible)
                return false;

            _visible = true;
            _updateFlag |= EChannelUpdateFlag.VisibilityChanged;

            return true;
        }

        public bool TryHide()
        {
            if (!_visible)
                return false;

            _visible = false;
            _updateFlag |= EChannelUpdateFlag.VisibilityChanged;

            return true;
        }

        public bool TryClear()
        {
            if (_idToFadeDict.Count == 0)
                return false;

            List<Action> callbacks = new List<Action>();

            foreach (KeyValuePair<int, Fade> idToFade in _idToFadeDict)
            {
                Fade fade = idToFade.Value;
                Action onTerminated = fade.OnTerminated;

                if (onTerminated != null)
                    callbacks.Add(onTerminated);

                fade.ResetData();
                _fadesPool.Push(fade);
            }

            _idToFadeDict.Clear();
            _fadingList.Clear();
            _updateFlag |= EChannelUpdateFlag.HasBeenCleared;

            foreach (Action callback in callbacks)
                callback.Invoke();

            return true;
        }

        public EResultFlag TryFadeIn(int id, float duration, IFadeInterpolation interpolation, Action onCompletedCallback = null, Action onTerminatedCallback = null)
        {
            if (_idToFadeDict.TryGetValue(id, out Fade fade))
            {
                switch (fade.State)
                {
                    case EFadeState.FadingIn:
                        return EResultFlag.FadeIsFadingIn;
                    case EFadeState.Active:
                        return EResultFlag.FadeIsActive;
                    case EFadeState.FadingOut:
                        return EResultFlag.FadeIsFadingOut;
                    default:
                        return EResultFlag.Unknown;
                }
            }
            else
            {
                fade = GetOrCreateFade(id);
                EResultFlag result = fade.TryFadeIn(duration, interpolation, onCompletedCallback, onTerminatedCallback);

                if (result.IsFailure())
                {
                    fade.ResetData();
                    _fadesPool.Push(fade);
                    fade = null;

                    return result;
                }

                if (!_idToFadeDict.TryAdd(id, fade))
                {
                    fade.ResetData();
                    _fadesPool.Push(fade);
                    fade = null;

                    return EResultFlag.Unknown;
                }

                if (!_fadingList.Contains(id))
                    _fadingList.Add(id);

                return EResultFlag.None;
            }
        }

        public EResultFlag TryFadeOut(int id, float duration, IFadeInterpolation interpolation, Action onCompletedCallback = null, Action onTerminatedCallback = null)
        {
            if (!_idToFadeDict.TryGetValue(id, out Fade fade))
                return EResultFlag.FadeIsInactive;

            if (fade.State != EFadeState.Active)
            {
                if (fade.State == EFadeState.FadingIn)
                    return EResultFlag.FadeIsFadingIn;

                if (fade.State == EFadeState.FadingOut)
                    return EResultFlag.FadeIsFadingOut;

                return EResultFlag.Unknown;
            }
            else
            {
                EResultFlag result = fade.TryFadeOut(duration, interpolation, onCompletedCallback, onTerminatedCallback);

                if (result.IsFailure())
                {
                    fade = null;

                    return result;
                }

                if (!_fadingList.Contains(id))
                    _fadingList.Add(id);

                return EResultFlag.None;
            }
        }

        public EResultFlag TryFadeTerminate(int id)
        {
            if (!_idToFadeDict.TryGetValue(id, out Fade fade))
                return EResultFlag.FadeIsInactive;

            Action onTerminated = fade.OnTerminated;

            _fadingList.Remove(id);
            _idToFadeDict.Remove(id);
            fade.ResetData();
            _fadesPool.Push(fade);
            _updateFlag |= EChannelUpdateFlag.FadeTerminated;

            onTerminated?.Invoke();

            return EResultFlag.None;
        }

        public void UpdateChannel(float deltaTime)
        {
            float previousAlpha = _updateFlag.HasFlag(EChannelUpdateFlag.VisibilityChanged) ? (_visible ? 0 : _alpha) : Alpha;

            UpdateFades(deltaTime);

            _alpha = CalculateAlpha();
            _alphaChanged = !Mathf.Approximately(previousAlpha, Alpha);
            _updateFlag = EChannelUpdateFlag.None;
        }

        private void UpdateFades(float deltaTime)
        {
            _invalidBufferList.Clear();
            _inactiveBufferList.Clear();
            _completedBufferList.Clear();
            _callbacksBufferList.Clear();

            foreach (int id in _fadingList)
            {
                if (_idToFadeDict.TryGetValue(id, out Fade fade))
                {
                    fade.UpdateFade(deltaTime);

                    if (fade.State == EFadeState.Active)
                    {
                        _completedBufferList.Add((id, fade));
                    }
                    else if (fade.State == EFadeState.Inactive)
                    {
                        _inactiveBufferList.Add((id, fade));
                    }
                }
                else
                {
                    _invalidBufferList.Add(id);
                }
            }

            foreach (int id in _invalidBufferList)
                _fadingList.Remove(id);

            foreach ((int id, Fade fade) record in _completedBufferList)
            {
                Action onCompleted = record.fade.OnCompleted;

                if (onCompleted != null)
                    _callbacksBufferList.Add(onCompleted);

                _fadingList.Remove(record.id);
                record.fade.ResetCallbacks();
            }

            foreach ((int id, Fade fade) record in _inactiveBufferList)
            {
                Action onCompleted = record.fade.OnCompleted;

                if (onCompleted != null)
                    _callbacksBufferList.Add(onCompleted);

                record.fade.ResetData();

                _fadingList.Remove(record.id);
                _idToFadeDict.Remove(record.id);
                _fadesPool.Push(record.fade);
            }

            foreach (Action callback in _callbacksBufferList)
                callback.Invoke();
        }

        private float CalculateAlpha()
        {
            float maxAlpha = 0f;

            foreach (Fade fade in _idToFadeDict.Values)
                if (fade.Alpha > maxAlpha)
                    maxAlpha = fade.Alpha;

            return maxAlpha;
        }

        private Fade GetOrCreateFade(int id)
        {
            if (!_fadesPool.TryPop(out Fade fade))
                fade = new Fade();

            fade.SetData(id);

            return fade;
        }
    }
}
