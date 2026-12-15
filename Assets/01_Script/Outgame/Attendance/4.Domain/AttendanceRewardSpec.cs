using System;
using UnityEngine;

// 출석 보상 한 줄의 기획 값 (Inspector에서 넣고 코드에서는 읽기만 한다)
[Serializable]
public class AttendanceRewardSpec : IAttendanceRewardData
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    // 보상 재화 종류
    public CurrencyType CurrencyType => _currencyType;

    // 보상 금액
    public double Amount => _amount;
}
