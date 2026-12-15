using TMPro;
using UnityEngine;

// 재화 변경 이벤트를 구독해 골드와 젬 텍스트를 갱신하는 UI. 연출 중에는 일부 금액의 표시를 늦출 수 있다
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    // 재화 종류마다 표시를 늦추고 있는 금액 (실제 잔액에서 이만큼 빼고 보여 준다)
    private readonly Currency[] _heldAmounts = CreateEmptyAmounts();

    // amount만큼의 표시를 늦춘다 (이미 지급된 금액을 연출이 끝날 때까지 HUD에서 빼고 보여 준다)
    public void HoldDisplay(Currency amount)
    {
        // 같은 종류의 늦출 금액에 더한다
        int index = (int)amount.Type;
        _heldAmounts[index] += amount;

        // 늦춘 금액을 빼고 다시 그린다
        Refresh();
    }

    // HoldDisplay로 늦춘 amount만큼의 표시를 푼다
    public void ReleaseDisplay(Currency amount)
    {
        // 같은 종류의 늦출 금액에서 뺀다 (0 밑으로는 내려가지 않는다)
        int index = (int)amount.Type;
        _heldAmounts[index] -= amount;

        // 풀린 금액을 더해 다시 그린다
        Refresh();
    }

    private void Start()
    {
        // 재화가 바뀔 때마다 갱신하도록 구독한다
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;

        // 시작 값을 한 번 표시한다
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 남아 있으면 구독을 해제한다
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        // 매니저가 아직 없으면(시작 전에 Hold가 불린 경우) 그리지 않는다
        if (CurrencyManager.Instance == null)
        {
            return;
        }

        // 실제 잔액에서 늦추고 있는 금액을 뺀 값을 줄여 적는다
        _goldText.text = GetDisplayed(CurrencyType.Gold).ToString();
        _gemText.text = GetDisplayed(CurrencyType.Gem).ToString();
    }

    // type의 실제 잔액에서 늦추고 있는 금액을 뺀 표시 값
    private Currency GetDisplayed(CurrencyType type)
    {
        // 뺄셈은 0 밑으로 내려가지 않는다
        return CurrencyManager.Instance.Get(type) - _heldAmounts[(int)type];
    }

    // 재화 종류마다 0을 담은 배열을 만든다
    private static Currency[] CreateEmptyAmounts()
    {
        // 종류마다 같은 종류의 0으로 채운다 (default는 모두 골드라 종류가 맞지 않는다)
        Currency[] amounts = new Currency[(int)CurrencyType.Count];
        for (int i = 0; i < amounts.Length; i++)
        {
            amounts[i] = new Currency((CurrencyType)i, 0);
        }

        return amounts;
    }
}
