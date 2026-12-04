using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 패널의 한 줄을 그리고, 구매 버튼을 UseCase에 연결하는 UI 클래스.
public class UI_UpgradeItem : MonoBehaviour
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private PurchaseUpgradeUseCase _purchaseUseCase;

    private void Start()
    {
        // 구매를 맡을 유스케이스를 만든다.
        _purchaseUseCase = new PurchaseUpgradeUseCase();

        // 레벨과 재화의 변경 이벤트를 구독한다.
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;
        CurrencyManager.Instance.OnCurrencyChanged += OnCurrencyChanged;

        // 구매 버튼을 연결한다.
        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        // 지금 상태로 한 번 그린다.
        Refresh(UpgradeManager.Instance.Get(_type));
    }

    private void OnDestroy()
    {
        // 버튼이 남아 있으면 연결을 끊는다.
        if (_buyButton != null)
        {
            _buyButton.onClick.RemoveListener(OnBuyButtonClicked);
        }

        // 재화 매니저가 남아 있으면 구독을 해제한다.
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= OnCurrencyChanged;
        }

        // 업그레이드 매니저가 이미 사라졌으면 해제할 것이 없다.
        if (UpgradeManager.Instance == null)
        {
            return;
        }

        // 레벨 변경 이벤트 구독을 해제한다.
        UpgradeManager.Instance.OnUpgradeChanged -= OnUpgradeChanged;
    }

    private void OnCurrencyChanged(Currency currency)
    {
        // 잔액이 바뀌면 살 수 있는지가 달라지므로 다시 그린다.
        Refresh(UpgradeManager.Instance.Get(_type));
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        // 이 줄의 업그레이드가 바뀐 경우에만 다시 그린다.
        if (upgrade.Type == _type)
        {
            Refresh(upgrade);
        }
    }

    private void OnBuyButtonClicked()
    {
        // 이 줄의 업그레이드를 산다.
        _purchaseUseCase.Execute(_type);
    }

    private void Refresh(IReadOnlyUpgrade upgrade)
    {
        // 레벨, 이름, 설명, 비용을 적는다.
        _levelText.text = $"Lv.{upgrade.Level}";
        _nameText.text = upgrade.Spec.DisplayName;
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());
        _costText.text = upgrade.IsMaxLevel ? "MAX" : upgrade.Cost.ToFormattedString();

        // 살 수 있을 때만 버튼을 누를 수 있게 한다.
        _buyButton.interactable = _purchaseUseCase.CanExecute(_type);
    }
}
