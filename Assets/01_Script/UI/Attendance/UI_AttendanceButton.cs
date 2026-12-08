using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼으로 출석 창을 열고, 받을 수 있을 때 RedDot을 켜는 UI 클래스.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
    [SerializeField] private GameObject _redDot;

    private void Start()
    {
        // 버튼을 누르면 창을 연다.
        _button.onClick.AddListener(_popup.Open);

        // 출석 변경 이벤트를 구독하고 현재 값으로 한 번 그린다.
        AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;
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

    private void OnAttendanceChanged(IReadOnlyAttendance attendance)
    {
        // 출석 상태가 바뀌면 현재 값으로 다시 그린다.
        Refresh();
    }

    private void Refresh()
    {
        // 받을 수 있을 때만 RedDot을 켠다.
        _redDot.SetActive(AttendanceManager.Instance.CanClaim);
    }
}
