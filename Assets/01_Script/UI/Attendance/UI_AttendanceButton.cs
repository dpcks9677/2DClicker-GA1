using UnityEngine;
using UnityEngine.UI;

// HUD의 AttendanceButton에 붙어, 누르면 출석 창을 열고 게임에 들어올 때 받을 보상이 있으면 자동으로 여는 클래스
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    // 버튼 클릭을 연결하고, 받을 수 있으면 출석 창을 한 번 자동으로 연다
    private void Start()
    {
        // 누르면 출석 창을 열도록 연결한다
        _button.onClick.AddListener(OnButtonClicked);

        // 매니저나 출석이 아직 준비되지 않았으면(로그인 없이 진입) 자동 열기를 건너뛴다
        AttendanceManager manager = AttendanceManager.Instance;
        if (manager == null || manager.Get() == null)
        {
            return;
        }

        // 오늘 받을 수 있으면(판정은 매니저가 한다) 출석 창을 한 번 연다
        if (manager.CanClaim)
        {
            _popup.Open();
        }
    }

    // 출석 창을 연다
    private void OnButtonClicked()
    {
        // 꺼져 있는 출석 창을 켠다
        _popup.Open();
    }
}
