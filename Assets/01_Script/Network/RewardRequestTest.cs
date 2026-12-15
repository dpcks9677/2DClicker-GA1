using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 서버의 출석 보상 테이블(JSON)을 받아 JsonUtility로 읽고 Console에 찍어 보는 테스트
public class RewardRequestTest : MonoBehaviour
{
    [SerializeField] private string _url = "http://127.0.0.1:8000/tables/attendance";

    private async void Start()
    {
        // 주소로 GET 요청을 만든다
        using UnityWebRequest request = UnityWebRequest.Get(_url);

        // 응답이 올 때까지 기다린다. 실패하면 오류를 찍고 JSON을 읽기 전에 끝낸다
        try
        {
            await request.SendWebRequest();
        }
        catch (UnityWebRequestException exception)
        {
            Debug.LogError($"출석 보상 테이블을 받지 못했습니다: {exception.Result}, {exception.Error}");
            return;
        }

        // 응답 본문을 출석 보상 테이블 객체로 바꾼다
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(request.downloadHandler.text);

        // 보상 일곱 줄을 차례로 찍는다
        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            Debug.Log($"{reward.day}일차 보상: {reward.type} {reward.amount}");
        }
    }
}
