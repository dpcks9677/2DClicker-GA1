using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창의 7칸 상태와 보상 글, 메시지, 수령 버튼 활성 여부를 그리고 창을 여닫는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    private const string ClaimableMessage = "오늘 출석 보상을 받으세요.";
    private const string ClaimedMessage = "오늘 보상을 받았어요. 내일 또 오세요!";

    // 이번에 넣지 않는 수령 연출의 오브젝트 이름. 프리팹에 켜진 채로 있다.
    private static readonly string[] EffectNames = { "Confetti", "Sparkle", "FxSparkle", "FxGlow", "FxRays" };

    // Slot1부터 Slot7까지 순서대로 넣는다.
    [SerializeField] private Transform[] _slots;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();

    private void Awake()
    {
        // 수령 연출 오브젝트를 모두 끈다.
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (Array.IndexOf(EffectNames, child.name) >= 0)
            {
                child.gameObject.SetActive(false);
            }
        }

        // Slot2의 Day 글은 프리팹에 「오늘 칸」 견본(흰 글씨)으로 저장돼 있어 이웃 칸의 모양으로 맞춘다.
        TextMeshProUGUI sample = _slots[2].Find("Day").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI day2 = _slots[1].Find("Day").GetComponent<TextMeshProUGUI>();
        day2.color = sample.color;
        day2.fontSharedMaterial = sample.fontSharedMaterial;
    }

    private void OnEnable()
    {
        // 닫아 둔 사이 날짜가 바뀔 수 있어 열릴 때마다 다시 그린다. 매니저가 아직 없으면 Start에서 그린다.
        if (AttendanceManager.Instance != null)
        {
            Refresh();
        }
    }

    private void Start()
    {
        // 출석 변경 이벤트를 구독하고 수령 버튼과 닫기 버튼을 연결한다.
        AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;
        _claimButton.onClick.AddListener(Claim);
        _closeButton.onClick.AddListener(Close);

        // 현재 상태로 한 번 그린다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (AttendanceManager.Instance == null)
        {
            return;
        }

        // 출석 변경 이벤트 구독을 해제한다.
        AttendanceManager.Instance.OnAttendanceChanged -= OnAttendanceChanged;
    }

    public void Open()
    {
        // 창을 연다. 다시 그리기는 OnEnable이 맡는다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 창을 닫는다.
        gameObject.SetActive(false);
    }

    private void Claim()
    {
        // 수령을 맡긴다. 결과는 변경 이벤트로 다시 그린다.
        _claimUseCase.Execute();
    }

    private void OnAttendanceChanged(IReadOnlyAttendance attendance)
    {
        // 출석 상태가 바뀌면 현재 값으로 다시 그린다.
        Refresh();
    }

    private void Refresh()
    {
        // 보상 표를 아직 못 받았으면 그리지 않는다. 받으면 변경 이벤트로 다시 온다.
        if (!AttendanceManager.Instance.IsRewardLoaded)
        {
            return;
        }

        // 칸을 그릴 값을 읽는다.
        int checkedCount = AttendanceManager.Instance.CheckedCount;
        int? claimableDay = AttendanceManager.Instance.ClaimableDay;

        // 7칸을 차례로 그린다.
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            RefreshSlot(_slots[i], day, day <= checkedCount, claimableDay == day);
        }

        // 받을 수 있는지에 따라 메시지와 수령 버튼을 맞춘다.
        bool canClaim = _claimUseCase.CanExecute();
        _messageText.text = canClaim ? ClaimableMessage : ClaimedMessage;
        _claimButton.interactable = canClaim;
    }

    private void RefreshSlot(Transform slot, int day, bool isChecked, bool isReady)
    {
        // 보상 표에서 이 칸의 보상을 읽는다.
        Currency reward = AttendanceManager.Instance.GetReward(day);
        bool isGold = reward.Type == CurrencyType.Gold;

        // Day는 Amount로 이어지는 글(Linked)이라 두 줄을 Day에 적으면 둘째 줄이 Amount 자리에 그려진다.
        string unit = isGold ? "골드" : "젬";
        slot.Find("Day").GetComponent<TextMeshProUGUI>().text = $"{day}일차\n+{reward.ToFormattedString()} {unit}";

        // 보상 종류의 그림으로 바꾼다. 프리팹의 Slot1 동전만 흐리게 저장돼 있어 색을 되돌린다.
        Image coin = slot.Find("Coin").GetComponent<Image>();
        coin.sprite = isGold ? _goldIcon : _gemIcon;
        coin.color = Color.white;

        // 오늘 받을 칸은 Highlight, 받은 칸은 Check를 켠다.
        slot.Find("Highlight").gameObject.SetActive(isReady);
        slot.Find("Check").gameObject.SetActive(isChecked);
    }
}
