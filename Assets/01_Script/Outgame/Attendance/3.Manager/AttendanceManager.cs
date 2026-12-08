using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 상태를 들고, 오늘 날짜로 계산한 값을 내어 주는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private Attendance _attendance;
    private IDateProvider _dateProvider;

    // 출석 상태가 바뀔 때 호출되는 이벤트.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 아래 세 값은 읽을 때마다 오늘 날짜로 계산한다.
    public bool CanClaim => _attendance.CanClaim(_dateProvider.Today);

    public int? ClaimableDay => _attendance.GetClaimableDay(_dateProvider.Today);

    public int CheckedCount => _attendance.GetCheckedCount(_dateProvider.Today);

    public Currency GetReward(int day)
    {
        // 보상 표에서 그 일차의 보상을 읽는다.
        return _rewardTable.GetReward(day);
    }

    protected override void OnAwake()
    {
        // 보상 표가 연결되지 않았거나 값이 틀리면 시작할 때 알린다.
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        IReadOnlyList<string> errors = _rewardTable.Validate();
        if (errors.Count > 0)
        {
            throw new InvalidOperationException("출석 보상 표가 잘못됐습니다.\n" + string.Join("\n", errors));
        }

        // 날짜는 기기 시계에서 읽는다.
        _dateProvider = new DeviceDateProvider();

        // 로그인한 계정이 없으면(GameScene을 바로 플레이) 경고를 남기고 LoginScene을 연다.
        AccountManager account = AccountManager.Instance;
        if (account == null || !account.IsSignedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);

            // 씬이 바뀌기 전까지 다른 컴포넌트가 읽을 수 있게 처음 상태로 둔다.
            _attendance = new Attendance();
            return;
        }

        // 로그인한 계정의 출석 상태를 불러온다.
        IAttendanceRepository repository = new PlayerPrefsAttendanceRepository(account.Email);
        _attendance = repository.Load();
    }
}
