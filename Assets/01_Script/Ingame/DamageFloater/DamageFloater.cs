using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

// 대미지 숫자를 띄워 튀어나오고, 떠오르고, 흐려진 뒤 끝났음을 알리는 플로터
public class DamageFloater : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private TMP_Text _damageText;

    [Header("색상과 크기")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _manualScale = 1f;
    [SerializeField] private float _autoScale = 0.85f;

    [Header("연출 시간")]
    [SerializeField] private float _popDuration = 0.2f;
    [SerializeField] private float _popStartScale = 0.3f;
    [SerializeField] private float _riseDuration = 0.8f;
    [SerializeField] private float _riseDistance = 1f;
    [SerializeField] private float _fadeStartTime = 0.4f;

    private Sequence _sequence;

    public void Show(ClickInfo clickInfo, Action<DamageFloater> onFinished)
    {
        // 1. 클릭 종류에 따라 색과 크기를 정한다
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        Color color = isManual ? _manualColor : _autoColor;
        float targetScale = isManual ? _manualScale : _autoScale;

        // 2. 위치와 글자를 채운다
        transform.position = clickInfo.HitPosition;
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();
        _damageText.color = color;
        transform.localScale = Vector3.one * (targetScale * _popStartScale);

        // 3. 이전 Tween이 남아 있으면 끊는다
        _sequence?.Kill();

        // 4. 튀어나오기, 떠오르기, 흐려지기를 시간에 맞춰 한 Sequence로 묶는다
        _sequence = DOTween.Sequence();
        _sequence.Insert(0f, transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Insert(0f, transform.DOMoveY(clickInfo.HitPosition.y + _riseDistance, _riseDuration));
        _sequence.Insert(_fadeStartTime, _damageText.DOFade(0f, _riseDuration - _fadeStartTime));

        // 5. 끝나면 반납을 맡은 쪽에 알린다
        _sequence.OnComplete(() => onFinished?.Invoke(this));
    }

    private void OnDisable()
    {
        // 풀로 돌아가거나 사라지면 남은 Tween을 끊는다
        _sequence?.Kill();
    }
}
