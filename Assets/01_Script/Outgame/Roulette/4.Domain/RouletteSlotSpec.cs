using System;
using UnityEngine;

// 룰렛 한 칸의 기획 값 (Inspector에서 넣고 코드에서는 읽기만 한다)
[Serializable]
public class RouletteSlotSpec
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;
    [SerializeField] private int _weight;

    // 보상 재화 종류
    public CurrencyType CurrencyType => _currencyType;

    // 보상 개수 (0 이하이면 당첨되지 않는다)
    public double Amount => _amount;

    // 당첨 가중치 (0 이하이면 당첨되지 않는다. 합에 대한 비율로 확률을 계산한다)
    public int Weight => _weight;
}
