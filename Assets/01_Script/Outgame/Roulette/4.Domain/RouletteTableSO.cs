using System.Collections.Generic;
using UnityEngine;

// 룰렛 칸 6개의 기획 값(RouletteSlotSpec)과 하루 무료 횟수를 담는 테이블 에셋
[CreateAssetMenu(fileName = "RouletteTable", menuName = "CapybaraClicker/Roulette Table")]
public class RouletteTableSO : ScriptableObject
{
    [SerializeField] private List<RouletteSlotSpec> _slots = new List<RouletteSlotSpec>();
    [SerializeField] private int _dailySpinCount = 3;

    // 칸 0부터 5까지의 기획 값. 코드에서는 읽기만 한다
    public IReadOnlyList<RouletteSlotSpec> Slots => _slots;

    // 하루 무료 횟수
    public int DailySpinCount => _dailySpinCount;
}
