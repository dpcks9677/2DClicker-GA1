using System.Collections.Generic;
using UnityEngine;

// ServerApi로 덧셈 결과와 출석 보상표를 받아 Console에 찍어 보는 테스트
public class ServerApiTest : MonoBehaviour
{
    private async void Start()
    {
        // 1. 두 수를 쿼리 매개변수로 보낸다
        Dictionary<string, string> parameters = new Dictionary<string, string>
        {
            { "number1", "1" },
            { "number2", "2" }
        };

        ServerResponse sum = await ServerApi.GetAsync("/calculate/add", parameters);
        if (sum.IsSuccess)
        {
            Debug.Log($"덧셈 결과: {sum.Body}");
        }

        // 2. 출석 보상표는 경로만 보낸다
        ServerResponse response = await ServerApi.GetAsync("/tables/attendance");
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"출석 보상 테이블을 받지 못했습니다: {response.StatusCode}");
            return;
        }

        // 받은 표에서 젬 보상만 더한다
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(response.Body);

        double gem = 0;
        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            if (reward.type == "Gem")
            {
                gem += reward.amount;
            }
        }

        Debug.Log($"출석 보상 테이블을 받았습니다. 7일 동안 받는 젬: {gem}");
    }
}
