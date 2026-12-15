using UnityEngine;

// 일정 간격마다 까피바라를 자동으로 때린다.
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elapsed;

    private void Awake()
    {
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        // 매 프레임 자동 공격을 처리한다.
        HandleAutoHit();
    }

    private void HandleAutoHit()
    {
        // 때릴 까피바라가 없으면 아무것도 하지 않는다.
        if (_capybara == null)
        {
            return;
        }

        // 지난 시간을 쌓는다.
        _elapsed += Time.deltaTime;

        // 간격이 아직 차지 않았으면 기다린다.
        if (_elapsed < _interval)
        {
            return;
        }

        // 시간을 초기화하고 까피바라를 때린다.
        _elapsed = 0f;
        _capybara.Hit(UpgradeManager.Instance.AutoPower, _capybara.transform.position, ClickType.Auto);
    }
}
