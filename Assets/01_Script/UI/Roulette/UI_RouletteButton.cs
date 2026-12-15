using UnityEngine;
using UnityEngine.UI;

// HUD의 룰렛 버튼에 붙어, 누르면 룰렛 창을 여는 클래스
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_RoulettePopup _popup;

    // 버튼 클릭을 연결한다
    private void Start()
    {
        // 누르면 룰렛 창을 열도록 연결한다
        _button.onClick.AddListener(OnButtonClicked);
    }

    // 룰렛 창을 연다
    private void OnButtonClicked()
    {
        // 꺼져 있는 룰렛 창을 켠다
        _popup.Open();
    }
}
