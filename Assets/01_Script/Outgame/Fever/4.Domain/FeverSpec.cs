using System;
using UnityEngine;

// 피버 기획 값. 값 검사는 Fever를 만들 때 한다.
[Serializable]
public class FeverSpec
{
    [SerializeField] private int _requiredClicks;
    [SerializeField] private double _durationSeconds;
    [SerializeField] private double _damageMultiplier;

    public int RequiredClicks => _requiredClicks;

    public double DurationSeconds => _durationSeconds;

    public double DamageMultiplier => _damageMultiplier;

    public FeverSpec(int requiredClicks, double durationSeconds, double damageMultiplier)
    {
        // 생성할 때 받은 값을 그대로 채운다.
        _requiredClicks = requiredClicks;
        _durationSeconds = durationSeconds;
        _damageMultiplier = damageMultiplier;
    }
}
