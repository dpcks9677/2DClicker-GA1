using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD의 피버 게이지를 그리는 UI 클래스.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fillImage;
    [SerializeField] private TextMeshProUGUI _percentText;
    [SerializeField] private Sprite _normalFillSprite;
    [SerializeField] private Sprite _feverFillSprite;
    [SerializeField] private GameObject _banner;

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
        // 모으는 중에는 모은 비율, 피버 중에는 남은 시간 비율만큼 채운다.
        _fillImage.fillAmount = fever.GaugeRatio;

        // 퍼센트 글자를 넣는다.
        _percentText.text = fever.PercentText;

        // 피버 중인지에 맞춰 게이지 그림을 바꾼다.
        _fillImage.sprite = fever.IsActive ? _feverFillSprite : _normalFillSprite;

        // 배너는 피버 중에만 켠다.
        _banner.SetActive(fever.IsActive);
    }
}
