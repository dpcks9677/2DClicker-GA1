using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼을 눌러 출석 창을 여는 UI 클래스.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    private void Start()
    {
        // 버튼을 누르면 창을 연다.
        _button.onClick.AddListener(_popup.Open);
    }
}
