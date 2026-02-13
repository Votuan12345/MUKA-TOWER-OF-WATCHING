using UnityEngine;
using DG.Tweening;
using System;

    /// <summary>
    /// Configuration cho popup animation
    /// </summary>
    public class PopupAnimConfig
    {
        public float Duration { get; set; } = 0.3f;
        public Ease EaseType { get; set; } = Ease.OutBack;
        public bool IgnoreTimeScale { get; set; } = true;

        public float Delay { get; set; } = 0f;
        public Action OnStart { get; set; }
        public Action OnComplete { get; set; }
        public Action OnKill { get; set; }
        public bool SetActiveOnStart { get; set; } = true;
        public bool SetInactiveOnComplete { get; set; } = false;

        public PopupAnimConfig() { }

        public PopupAnimConfig(float duration, Ease ease = Ease.OutBack)
        {
            Duration = duration;
            EaseType = ease;
        }

        public static PopupAnimConfig Default => new PopupAnimConfig();
        public static PopupAnimConfig Quick => new PopupAnimConfig(0.2f, Ease.OutQuad);
        public static PopupAnimConfig Slow => new PopupAnimConfig(0.5f, Ease.OutBack);
        public static PopupAnimConfig Bounce => new PopupAnimConfig(0.4f, Ease.OutElastic);
    }

    /// <summary>
    /// Enum định nghĩa các kiểu animation
    /// </summary>
    public enum PopupAnimationType
    {
        Scale,
        Fade,
        ScaleFade,
        SlideFromTop,
        SlideFromBottom,
        SlideFromLeft,
        SlideFromRight,
        Rotate,
        RotateScale,
        Punch,
        Shake,
        ScaleFrom08,
    }

    /// <summary>
    /// Base interface cho các popup animator
    /// </summary>
    public interface IPopupAnimator
    {
        Tween Show(Transform popup, PopupAnimConfig config);
        Tween Hide(Transform popup, PopupAnimConfig config);
    }

    #region Popup Animators

    public class ScaleAnimator : IPopupAnimator
    {
        private readonly Vector3 _startScale;
        private readonly Vector3 _endScale;

        public ScaleAnimator(Vector3? startScale = null, Vector3? endScale = null)
        {
            _startScale = startScale ?? Vector3.zero;
            _endScale = endScale ?? Vector3.one;
        }

        public Tween Show(Transform popup, PopupAnimConfig config)
        {
            popup.localScale = _startScale;
            if (config.SetActiveOnStart) popup.gameObject.SetActive(true);

            var tween = popup.DOScale(_endScale, config.Duration)
                .SetEase(config.EaseType)
                .SetDelay(config.Delay)
                .SetUpdate(config.IgnoreTimeScale);
            ApplyCallbacks(tween, config);
            return tween;
        }

        public Tween Hide(Transform popup, PopupAnimConfig config)
        {
            var tween = popup.DOScale(_startScale, config.Duration)
                .SetEase(config.EaseType)
                .SetDelay(config.Delay)
                .SetUpdate(config.IgnoreTimeScale);
            ApplyCallbacks(tween, config, true);
            return tween;
        }

        private void ApplyCallbacks(Tween tween, PopupAnimConfig config, bool isHide = false, Transform popup = null)
        {
            tween.OnStart(() => config.OnStart?.Invoke());
            tween.OnKill(() => config.OnKill?.Invoke());
            tween.OnComplete(() =>
            {
                if (isHide && config.SetInactiveOnComplete && popup != null)
                    popup.gameObject.SetActive(false);
                config.OnComplete?.Invoke();
            });
        }
    }

    public class FadeAnimator : IPopupAnimator
    {
        public Tween Show(Transform popup, PopupAnimConfig config)
        {
            var canvasGroup = GetOrAddCanvasGroup(popup);
            canvasGroup.alpha = 0f;
            if (config.SetActiveOnStart) popup.gameObject.SetActive(true);

            var tween = canvasGroup.DOFade(1f, config.Duration)
                .SetEase(config.EaseType)
                .SetDelay(config.Delay)
                .SetUpdate(config.IgnoreTimeScale);
            ApplyCallbacks(tween, config);
            return tween;
        }

        public Tween Hide(Transform popup, PopupAnimConfig config)
        {
            var canvasGroup = GetOrAddCanvasGroup(popup);
            var tween = canvasGroup.DOFade(0f, config.Duration)
                .SetEase(config.EaseType)
                .SetDelay(config.Delay)
                .SetUpdate(config.IgnoreTimeScale);
            ApplyCallbacks(tween, config, true, popup);
            return tween;
        }

        private CanvasGroup GetOrAddCanvasGroup(Transform popup)
        {
            var canvasGroup = popup.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = popup.gameObject.AddComponent<CanvasGroup>();
            return canvasGroup;
        }

        private void ApplyCallbacks(Tween tween, PopupAnimConfig config, bool isHide = false, Transform popup = null)
        {
            tween.OnStart(() => config.OnStart?.Invoke());
            tween.OnKill(() => config.OnKill?.Invoke());
            tween.OnComplete(() =>
            {
                if (isHide && config.SetInactiveOnComplete && popup != null)
                    popup.gameObject.SetActive(false);
                config.OnComplete?.Invoke();
            });
        }
    }

    public class SlideAnimator : IPopupAnimator
    {
        private readonly Vector3 _direction;
        private readonly float _distance;
        private Vector3 _originalPosition;

        public SlideAnimator(Vector3 direction, float distance = 1000f)
        {
            _direction = direction.normalized;
            _distance = distance;
        }

        public Tween Show(Transform popup, PopupAnimConfig config)
        {
            _originalPosition = popup.localPosition;
            popup.localPosition = _originalPosition + _direction * _distance;
            if (config.SetActiveOnStart) popup.gameObject.SetActive(true);

            var tween = popup.DOLocalMove(_originalPosition, config.Duration)
                .SetEase(config.EaseType)
                .SetDelay(config.Delay)
                .SetUpdate(config.IgnoreTimeScale);
            ApplyCallbacks(tween, config);
            return tween;
        }

        public Tween Hide(Transform popup, PopupAnimConfig config)
        {
            var targetPos = popup.localPosition + _direction * _distance;
            var tween = popup.DOLocalMove(targetPos, config.Duration)
                .SetEase(config.EaseType)
                .SetDelay(config.Delay)
                .SetUpdate(config.IgnoreTimeScale);
            ApplyCallbacks(tween, config, true, popup);
            return tween;
        }

        private void ApplyCallbacks(Tween tween, PopupAnimConfig config, bool isHide = false, Transform popup = null)
        {
            tween.OnStart(() => config.OnStart?.Invoke());
            tween.OnKill(() => config.OnKill?.Invoke());
            tween.OnComplete(() =>
            {
                if (isHide && config.SetInactiveOnComplete && popup != null)
                    popup.gameObject.SetActive(false);
                config.OnComplete?.Invoke();
            });
        }
    }

    #endregion

    /// <summary>
    /// Factory pattern để tạo animator
    /// </summary>
    public static class PopupAnimatorFactory
    {
        public static IPopupAnimator Create(PopupAnimationType type, params object[] args)
        {
            switch (type)
            {
                case PopupAnimationType.Scale:
                    return new ScaleAnimator();

                case PopupAnimationType.Fade:
                    return new FadeAnimator();

                case PopupAnimationType.SlideFromTop:
                    return new SlideAnimator(Vector3.up);

                case PopupAnimationType.SlideFromBottom:
                    return new SlideAnimator(Vector3.down);

                case PopupAnimationType.SlideFromLeft:
                    return new SlideAnimator(Vector3.left);

                case PopupAnimationType.SlideFromRight:
                    return new SlideAnimator(Vector3.right);
                case PopupAnimationType.ScaleFrom08:
                    return new ScaleAnimator(Vector3.one * 0.7f, Vector3.one);
                default:
                    return new ScaleAnimator();
            }
        }
    }

    /// <summary>
    /// Main utility class với API đơn giản hơn và dễ mở rộng
    /// </summary>
    public static class PopupAnimationUtility
    {
        private const float DEFAULT_DURATION = 0.3f;

        #region Simple API (Backward Compatible)

        public static Tween ShowPopupScale(Transform popup, float duration = DEFAULT_DURATION, Action onComplete = null)
        {
            var config = new PopupAnimConfig(duration) { OnComplete = onComplete };
            return Show(popup, PopupAnimationType.Scale, config);
        }

        public static Tween HidePopupScale(Transform popup, float duration = DEFAULT_DURATION, Action onComplete = null)
        {
            var config = new PopupAnimConfig(duration, Ease.InBack) 
            { 
                OnComplete = onComplete,
                SetInactiveOnComplete = true 
            };
            return Hide(popup, PopupAnimationType.Scale, config);
        }

        public static Tween ShowPopupFade(Transform popup, float duration = DEFAULT_DURATION, Action onComplete = null)
        {
            var config = new PopupAnimConfig(duration, Ease.OutQuad) { OnComplete = onComplete };
            return Show(popup, PopupAnimationType.Fade, config);
        }

        public static Tween HidePopupFade(Transform popup, float duration = DEFAULT_DURATION, Action onComplete = null)
        {
            var config = new PopupAnimConfig(duration, Ease.InQuad) 
            { 
                OnComplete = onComplete,
                SetInactiveOnComplete = true 
            };
            return Hide(popup, PopupAnimationType.Fade, config);
        }

        public static Tween ShowPopupSlideFromTop(Transform popup, float distance = 1000f, float duration = DEFAULT_DURATION, Action onComplete = null)
        {
            var config = new PopupAnimConfig(duration) { OnComplete = onComplete };
            var animator = new SlideAnimator(Vector3.up, distance);
            return animator.Show(popup, config);
        }

        public static Tween HidePopupSlideToTop(Transform popup, float distance = 1000f, float duration = DEFAULT_DURATION, Action onComplete = null)
        {
            var config = new PopupAnimConfig(duration, Ease.InBack) 
            { 
                OnComplete = onComplete,
                SetInactiveOnComplete = true 
            };
            var animator = new SlideAnimator(Vector3.up, distance);
            return animator.Hide(popup, config);
        }

        #endregion

        #region Advanced API (Extensible)

        /// <summary>
        /// Show popup với config tùy chỉnh hoàn toàn
        /// </summary>
        public static Tween Show(Transform popup, PopupAnimationType type, PopupAnimConfig config = null)
        {
            config ??= PopupAnimConfig.Default;
            var animator = PopupAnimatorFactory.Create(type);
            return animator.Show(popup, config);
        }

        /// <summary>
        /// Hide popup với config tùy chỉnh hoàn toàn
        /// </summary>
        public static Tween Hide(Transform popup, PopupAnimationType type, PopupAnimConfig config = null)
        {
            config ??= PopupAnimConfig.Default;
            config.SetInactiveOnComplete = true; // Mặc định tắt popup khi hide
            var animator = PopupAnimatorFactory.Create(type);
            return animator.Hide(popup, config);
        }

        /// <summary>
        /// Show với custom animator
        /// </summary>
        public static Tween Show(Transform popup, IPopupAnimator customAnimator, PopupAnimConfig config = null)
        {
            config ??= PopupAnimConfig.Default;
            return customAnimator.Show(popup, config);
        }

        /// <summary>
        /// Hide với custom animator
        /// </summary>
        public static Tween Hide(Transform popup, IPopupAnimator customAnimator, PopupAnimConfig config = null)
        {
            config ??= PopupAnimConfig.Default;
            config.SetInactiveOnComplete = true;
            return customAnimator.Hide(popup, config);
        }

        #endregion

        #region Sequence API

        /// <summary>
        /// Tạo sequence animation phức tạp
        /// </summary>
        public static Sequence CreateSequence(Transform popup, params (IPopupAnimator animator, PopupAnimConfig config)[] animations)
        {
            var sequence = DOTween.Sequence();
            bool ignoreTimeScale = animations.Length > 0 ? animations[0].config.IgnoreTimeScale : true;

            foreach (var (animator, config) in animations)
            {
                var tween = animator.Show(popup, config);
                sequence.Append(tween);
            }
            sequence.SetUpdate(ignoreTimeScale);

            return sequence;
        }

        /// <summary>
        /// Show popup với nhiều hiệu ứng đồng thời
        /// </summary>
        public static Sequence ShowWithMultipleEffects(Transform popup, params (PopupAnimationType type, PopupAnimConfig config)[] effects)
        {
            var sequence = DOTween.Sequence();
            popup.gameObject.SetActive(true);
            bool ignoreTimeScale = effects.Length > 0 ? effects[0].config.IgnoreTimeScale : true;

            foreach (var (type, config) in effects)
            {
                config.SetActiveOnStart = false; // Đã active rồi
                var animator = PopupAnimatorFactory.Create(type);
                var tween = animator.Show(popup, config);
                sequence.Join(tween);
            }
            sequence.SetUpdate(ignoreTimeScale);
            return sequence;
        }

        #endregion

        #region Utility Methods

        public static void KillPopupAnimations(Transform popup, bool complete = false)
        {
            popup.DOKill(complete);
            
            var canvasGroup = popup.GetComponent<CanvasGroup>();
            canvasGroup?.DOKill(complete);
        }

        public static void ResetPopup(Transform popup)
        {
            KillPopupAnimations(popup);
            
            popup.localScale = Vector3.one;
            popup.localRotation = Quaternion.identity;
            
            var canvasGroup = popup.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
                canvasGroup.alpha = 1f;
        }

        public static void PausePopupAnimations(Transform popup)
        {
            popup.DOPause();
            popup.GetComponent<CanvasGroup>()?.DOPause();
        }

        public static void ResumePopupAnimations(Transform popup)
        {
            popup.DOPlay();
            popup.GetComponent<CanvasGroup>()?.DOPlay();
        }

        #endregion
    }

    #region Extension Methods (Optional)

    public static class PopupAnimationExtensions
    {
        public static Tween ShowWithAnim(this Transform popup, PopupAnimationType type, PopupAnimConfig config = null)
        {
            return PopupAnimationUtility.Show(popup, type, config);
        }

        public static Tween HideWithAnim(this Transform popup, PopupAnimationType type, PopupAnimConfig config = null)
        {
            return PopupAnimationUtility.Hide(popup, type, config);
        }

        public static void KillAnims(this Transform popup)
        {
            PopupAnimationUtility.KillPopupAnimations(popup);
        }
    }

    #endregion

// ===== VÍ DỤ SỬ DỤNG =====
/*

using UnityEngine;
using GameUtils;

public class PopupManager : MonoBehaviour
{
    [SerializeField] private Transform settingsPopup;

    private void Start()
    {
        // ===== Cách 1: API đơn giản (backward compatible) =====
        PopupAnimationUtility.ShowPopupScale(settingsPopup, 0.3f, () =>
        {
            Debug.Log("Xong!");
        });

        // ===== Cách 2: API nâng cao với config =====
        var config = new PopupAnimConfig
        {
            Duration = 0.5f,
            EaseType = Ease.OutElastic,
            Delay = 0.1f,
            OnStart = () => Debug.Log("Bắt đầu"),
            OnComplete = () => Debug.Log("Hoàn thành"),
        };
        
        PopupAnimationUtility.Show(settingsPopup, PopupAnimationType.Scale, config);

        // ===== Cách 3: Sử dụng preset config =====
        PopupAnimationUtility.Show(settingsPopup, PopupAnimationType.Fade, PopupAnimConfig.Quick);

        // ===== Cách 4: Nhiều hiệu ứng đồng thời =====
        var sequence = PopupAnimationUtility.ShowWithMultipleEffects(
            settingsPopup,
            (PopupAnimationType.Scale, new PopupAnimConfig(0.3f)),
            (PopupAnimationType.Fade, new PopupAnimConfig(0.3f))
        );

        // ===== Cách 5: Extension methods =====
        settingsPopup.ShowWithAnim(PopupAnimationType.Scale);
        settingsPopup.HideWithAnim(PopupAnimationType.Fade);

        // ===== Cách 6: Custom animator =====
        var customAnimator = new ScaleAnimator(Vector3.zero, new Vector3(1.2f, 1.2f, 1));
        PopupAnimationUtility.Show(settingsPopup, customAnimator, config);
    }
}

// ===== Tạo Custom Animator =====
public class CustomBounceAnimator : IPopupAnimator
{
    public Tween Show(Transform popup, PopupAnimConfig config)
    {
        popup.localScale = Vector3.zero;
        popup.gameObject.SetActive(true);

        var sequence = DOTween.Sequence();
        sequence.Append(popup.DOScale(new Vector3(1.2f, 1.2f, 1), config.Duration * 0.5f));
        sequence.Append(popup.DOScale(Vector3.one, config.Duration * 0.5f));
        
        return sequence;
    }

    public Tween Hide(Transform popup, PopupAnimConfig config)
    {
        return popup.DOScale(Vector3.zero, config.Duration);
    }
}

*/