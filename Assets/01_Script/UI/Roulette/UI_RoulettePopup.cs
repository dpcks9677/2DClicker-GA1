using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 휠 6칸에 보상을 채워 보여 주고, 돌리기 연출과 남은 횟수·결과 문구를 표시하는 룰렛 창
public class UI_RoulettePopup : MonoBehaviour
{
    // 칸 0이 Pin(위쪽) 아래에 오는 휠 각도. 칸이 하나 늘 때마다 시계 방향으로 60도씩 더 돈다
    private const float FirstSlotAngle = -30f;

    // 칸 하나가 차지하는 각도
    private const float SlotAngle = 360f / Roulette.SlotCount;

    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _spinButton;
    [SerializeField] private RectTransform _wheel;
    [SerializeField] private Image[] _slotIcons;
    [SerializeField] private TextMeshProUGUI[] _slotAmounts;
    [SerializeField] private TextMeshProUGUI _remainingText;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private UI_Currency _currencyView;
    [SerializeField] private float _spinDuration = 3f;
    [SerializeField] private int _extraTurns = 5;

    // 룰렛 기록과 재화 지급을 묶은 유스케이스
    private readonly SpinRouletteUseCase _spinRouletteUseCase = new SpinRouletteUseCase();

    // 돌아가고 있는 휠 트윈 (없으면 null)
    private Tween _spinTween;

    // 이미 지급했지만 HUD 표시를 늦추고 있는 보상 (없으면 null)
    private Currency? _heldReward;

    // 창을 켠다 (꺼져 있어도 밖에서 부를 수 있다)
    public void Open()
    {
        // 창 오브젝트를 켠다 (처음 켜질 때 Awake, 켜질 때마다 OnEnable이 불린다)
        gameObject.SetActive(true);
    }

    // 칸 수를 확인하고 닫기·돌리기 버튼을 연결한다
    private void Awake()
    {
        // 아이콘과 개수 텍스트가 휠의 칸 수만큼 연결돼 있어야 한다
        int iconCount = _slotIcons == null ? 0 : _slotIcons.Length;
        int amountCount = _slotAmounts == null ? 0 : _slotAmounts.Length;
        if (iconCount != Roulette.SlotCount || amountCount != Roulette.SlotCount)
        {
            throw new InvalidOperationException($"룰렛 칸은 {Roulette.SlotCount}개가 연결돼야 합니다: 아이콘 {iconCount}개, 개수 {amountCount}개");
        }

        // 보상 표시를 늦출 HUD 재화 UI가 연결돼 있어야 한다
        if (_currencyView == null)
        {
            throw new InvalidOperationException("룰렛 창에 HUD의 UI_Currency가 연결되지 않았습니다.");
        }

        // 닫기 버튼을 누르면 창을 끄도록 연결한다
        _closeButton.onClick.AddListener(Close);

        // 돌리기 버튼을 누르면 룰렛을 돌리도록 연결한다
        _spinButton.onClick.AddListener(OnSpinButtonClicked);
    }

    // OnRouletteChanged를 구독한다
    private void Start()
    {
        // 룰렛이 바뀌면 남은 횟수를 다시 적도록 매니저 이벤트를 구독한다
        RouletteManager.Instance.OnRouletteChanged += OnRouletteChanged;
    }

    // OnRouletteChanged 구독을 해제한다
    private void OnDestroy()
    {
        // 매니저가 남아 있으면 구독을 해제한다
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
        }
    }

    // 켜질 때마다 칸과 남은 횟수, 버튼, 문구, 휠 위치를 처음 상태로 그린다
    private void OnEnable()
    {
        // 칸마다 재화 아이콘과 개수를 채운다
        IReadOnlyRoulette roulette = RouletteManager.Instance.Get();
        for (int i = 0; i < Roulette.SlotCount; i++)
        {
            Currency reward = roulette.GetReward(i);
            _slotIcons[i].sprite = reward.Type == CurrencyType.Gold ? _goldIcon : _gemIcon;
            _slotAmounts[i].text = reward.ToFormattedString();
        }

        // 남은 횟수가 있으면 문구를 비우고 휠을 기본 위치로 되돌린다 (0이면 마지막으로 멈춘 자리에 둔다)
        if (RouletteManager.Instance.Remaining > 0)
        {
            _messageText.text = string.Empty;
            _wheel.localEulerAngles = Vector3.zero;
        }
        else
        {
            _messageText.text = "내일 다시 돌릴 수 있어요";
        }

        // 남은 횟수와 버튼 상태를 그린다 (회전 중에 꺼졌던 잠금도 여기서 풀린다)
        RefreshRemaining();
        SetButtonsInteractable(true);
    }

    // 꺼질 때 돌던 휠 트윈을 끊고 HUD 표시 늦추기를 푼다 (보상은 누를 때 이미 지급됐다)
    private void OnDisable()
    {
        // 돌던 트윈을 끊는다
        _spinTween?.Kill();
        _spinTween = null;

        // HUD가 늦춘 채로 남지 않게 푼다
        ReleaseHeldReward();
    }

    // SpinButton을 눌렀을 때 유스케이스로 기록·지급한 뒤 휠을 당첨 칸까지 돌린다
    private void OnSpinButtonClicked()
    {
        // 돌리는 중이면 무시한다
        if (_spinTween != null)
        {
            return;
        }

        // 기록과 지급을 실행하고, 실패하면 버튼 상태만 다시 그린다
        if (!_spinRouletteUseCase.Execute(out int slotIndex, out Currency reward))
        {
            SetButtonsInteractable(true);
            return;
        }

        // 이미 지급된 보상은 휠이 멈출 때까지 HUD에서 빼고 보여 준다 (같은 프레임이라 새 잔액은 화면에 나오지 않는다)
        _currencyView.HoldDisplay(reward);
        _heldReward = reward;

        // 줄어든 남은 횟수를 바로 적고, 회전 중에는 돌리기·닫기 버튼을 잠그고 문구를 비운다
        RefreshRemaining();
        SetButtonsInteractable(false);
        _messageText.text = string.Empty;

        // 지금 각도에서 시계 방향으로 몇 바퀴 더 돌아 당첨 칸이 Pin 아래에 오는 각도를 구한다
        float currentAngle = _wheel.localEulerAngles.z;
        float slotAngle = Mathf.Repeat(FirstSlotAngle - (SlotAngle * slotIndex), 360f);
        float distance = Mathf.Repeat(currentAngle - slotAngle, 360f) + (360f * _extraTurns);
        Vector3 targetAngles = new Vector3(0f, 0f, currentAngle - distance);

        // 빠르게 돌다가 점점 느려지며 멈추고, 멈추면 결과를 적는다
        _spinTween = _wheel.DOLocalRotate(targetAngles, _spinDuration, RotateMode.FastBeyond360)
            .SetEase(Ease.OutCubic)
            .OnComplete(() => OnSpinCompleted(reward));
    }

    // 휠이 멈췄을 때 HUD 숫자를 올리고 결과 문구를 적은 뒤 버튼 잠금을 푼다
    private void OnSpinCompleted(Currency reward)
    {
        // 트윈이 끝났음을 기록한다
        _spinTween = null;

        // 멈추는 순간 HUD의 재화 숫자가 보상만큼 오르게 늦추기를 푼다
        ReleaseHeldReward();

        // "젬 N개 획득!" 형식으로 결과를 적는다
        string currencyName = reward.Type == CurrencyType.Gold ? "골드" : "젬";
        _messageText.text = $"{currencyName} {reward.ToFormattedString()}개 획득!";

        // 버튼 잠금을 푼다 (남은 횟수가 0이면 돌리기 버튼은 꺼진 채로 둔다)
        SetButtonsInteractable(true);
    }

    // HUD에서 늦추고 있던 보상 표시를 푼다 (늦춘 것이 없으면 아무것도 하지 않는다)
    private void ReleaseHeldReward()
    {
        // 늦춘 보상이 없으면 끝낸다
        if (_heldReward == null)
        {
            return;
        }

        // HUD가 남아 있으면(씬을 내릴 때는 먼저 파괴될 수 있다) 보상만큼 다시 더해 보이게 하고 기록을 비운다
        if (_currencyView != null)
        {
            _currencyView.ReleaseDisplay(_heldReward.Value);
        }

        _heldReward = null;
    }

    // 룰렛이 바뀌었을 때 남은 횟수를 다시 적는다
    private void OnRouletteChanged(IReadOnlyRoulette roulette)
    {
        // 바뀐 남은 횟수를 적는다
        RefreshRemaining();
    }

    // "남은 횟수: N/하루 횟수"를 적는다
    private void RefreshRemaining()
    {
        // 매니저에서 남은 횟수와 하루 횟수를 읽어 적는다
        int dailySpinCount = RouletteManager.Instance.Get().DailySpinCount;
        _remainingText.text = $"남은 횟수: {RouletteManager.Instance.Remaining}/{dailySpinCount}";
    }

    // 닫기 버튼과 돌리기 버튼을 켜거나 잠근다 (돌리기 버튼은 돌릴 수 있을 때만 켠다)
    private void SetButtonsInteractable(bool interactable)
    {
        // 닫기 버튼은 그대로 따른다
        _closeButton.interactable = interactable;

        // 돌리기 버튼은 돌릴 수 있을 때만 켠다
        _spinButton.interactable = interactable && _spinRouletteUseCase.CanExecute();
    }

    // 창을 끈다
    private void Close()
    {
        // 창 오브젝트를 끈다
        gameObject.SetActive(false);
    }
}
