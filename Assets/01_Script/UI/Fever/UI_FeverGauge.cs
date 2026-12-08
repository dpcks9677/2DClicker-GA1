using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD의 피버 게이지를 그리는 UI 클래스.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fillImage;
    [SerializeField] private TextMeshProUGUI _percentText;

    private void Start()
    {
        // 피버 변경 이벤트를 구독한다.
        FeverManager.Instance.OnFeverChanged += Refresh;

        // 현재 값으로 한 번 맞춘다.
        Refresh(FeverManager.Instance.Fever);
    }

    private void OnDestroy()
    {
        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (FeverManager.Instance == null)
        {
            return;
        }

        // 피버 변경 이벤트 구독을 해제한다.
        FeverManager.Instance.OnFeverChanged -= Refresh;
    }

    private void Refresh(IReadOnlyFever fever)
    {
        // 게이지를 모은 비율만큼 채운다.
        _fillImage.fillAmount = fever.GaugeRatio;

        // 퍼센트 글자를 넣는다.
        _percentText.text = fever.PercentText;
    }
}
