using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.SceneManagement;

// 출석 상태를 들고, 오늘 날짜로 계산한 값을 내어 주는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    // 에셋 표. 넣어 두면 서버에서 받기 전과 서버가 실패했을 때 이 표를 쓴다.
    // 씬에 이미 연결된 값이 끊기지 않도록 옛 필드 이름을 남긴다.
    [FormerlySerializedAs("_rewardTable")]
    [SerializeField] private AttendanceRewardTableSO _rewardTableAsset;

    [SerializeField] private string _rewardTableUrl = "http://127.0.0.1:8000/tables/attendance";

    // 지금 쓰는 보상 표. 에셋이나 서버 중 하나가 준비되기 전에는 null이다.
    private IAttendanceRewardTable _rewardTable;

    private Attendance _attendance;
    private IDateProvider _dateProvider;
    private IAttendanceRepository _repository;

    // 구독자가 마지막으로 알고 있는 「받을 수 있는가」.
    private bool _wasClaimable;

    // 출석 상태가 바뀔 때 호출되는 이벤트.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 아래 세 값은 읽을 때마다 오늘 날짜로 계산한다.
    public bool CanClaim => _attendance.CanClaim(_dateProvider.Today);

    public int? ClaimableDay => _attendance.GetClaimableDay(_dateProvider.Today);

    public int CheckedCount => _attendance.GetCheckedCount(_dateProvider.Today);

    // 보상 표가 준비됐는가(에셋이거나 서버에서 받아 검사를 마친 표).
    public bool IsRewardLoaded => _rewardTable != null;

    public Currency GetReward(int day)
    {
        // 보상 표에서 그 일차의 보상을 읽는다.
        return _rewardTable.GetReward(day);
    }

    // 오늘 칸을 받고 저장한 뒤 변경 이벤트를 낸다.
    public bool TryClaim()
    {
        // 날짜를 한 번 읽어 수령한다. 오늘 이미 받았으면 저장과 이벤트가 없다.
        if (!_attendance.TryClaim(_dateProvider.Today))
        {
            return false;
        }

        // 저장한다. 저장소가 없으면 건너뛴다.
        _repository?.Save(_attendance);
        _wasClaimable = false;

        // 바뀐 출석 상태를 구독자에게 알린다.
        OnAttendanceChanged?.Invoke(_attendance);
        return true;
    }

    protected override void OnAwake()
    {
        // 에셋 표가 있으면 값이 틀렸을 때 시작할 때 알리고, 맞으면 먼저 쓴다.
        if (_rewardTableAsset != null)
        {
            IReadOnlyList<string> errors = _rewardTableAsset.Validate();
            if (errors.Count > 0)
            {
                throw new InvalidOperationException("출석 보상 표가 잘못됐습니다.\n" + string.Join("\n", errors));
            }

            _rewardTable = _rewardTableAsset;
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
            _wasClaimable = CanClaim;
            return;
        }

        // 로그인한 계정의 출석 상태를 불러온다.
        _repository = new PlayerPrefsAttendanceRepository(account.Email);
        _attendance = _repository.Load();
        _wasClaimable = CanClaim;

        // 보상 표는 서버에서도 받는다. 기다리지 않고 받는 대로 에셋 표를 바꿔 쓴다.
        LoadRewardTableAsync().Forget();
    }

    private async UniTaskVoid LoadRewardTableAsync()
    {
        // 서버에 보상 표를 요청한다. 실패하면 오류를 남기고 지금 표를 그대로 둔다(에셋이 없으면 비어 있다).
        using UnityWebRequest request = UnityWebRequest.Get(_rewardTableUrl);
        try
        {
            await request.SendWebRequest().WithCancellation(this.GetCancellationTokenOnDestroy());
        }
        catch (UnityWebRequestException exception)
        {
            Debug.LogError($"출석 보상 표를 받지 못했습니다: {exception.Result}, {exception.Error}");
            return;
        }

        // 받은 JSON을 표로 바꾸고, 값이 틀리면 오류를 남기고 쓰지 않는다.
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(request.downloadHandler.text);
        IReadOnlyList<string> errors = table.Validate();
        if (errors.Count > 0)
        {
            Debug.LogError("출석 보상 표가 잘못됐습니다.\n" + string.Join("\n", errors));
            return;
        }

        // 표를 채우고 화면이 다시 그리도록 알린다.
        _rewardTable = table;
        OnAttendanceChanged?.Invoke(_attendance);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱으로 돌아온 때만 본다. 시작이 예외로 끝났으면 상태가 없다.
        if (!hasFocus || _attendance == null)
        {
            return;
        }

        // 날짜가 바뀌어 받을 수 있는지가 달라졌을 때만 알린다.
        bool canClaim = CanClaim;
        if (canClaim == _wasClaimable)
        {
            return;
        }

        _wasClaimable = canClaim;
        OnAttendanceChanged?.Invoke(_attendance);
    }
}
