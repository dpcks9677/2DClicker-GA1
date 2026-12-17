// 게임 API 서버에 요청을 보내고 응답(ServerResponse)를 반환하는 정적 클래스

using System;
using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;

public static class ServerApi
{
    // 서버의 주소
    private const string BaseUrl = "http://127.0.0.1:8000";

    // 응답 없는 서버를 실패로 판정하기까지 기다리는 시간(초)
    private const int TimeoutSeconds = 5;

    // 유니태스크란 기존 C# 태스크를 좀 더 유니티에 맞게 개조한 외부 라이브러리
    // - 클래스 대신 구조체를 씀으로써 매번 메모리 힙 할당 X
    // - 유니티 이벤트 사이클에 맞춘 여러 추가 비동기 함수들이 있음
    public async static UniTask<ServerResponse> GetAsync(string path, string accessToken = null)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만든다.
        string finalUrl = BaseUrl + path;

        // 2. GET 요청을 만든다.
        using (UnityWebRequest request = UnityWebRequest.Get(finalUrl))
        {
            request.timeout = TimeoutSeconds;
            if (!string.IsNullOrEmpty(accessToken))
            {
                request.SetRequestHeader("Authorization", "Bearer " + accessToken);
            }

            // 3. 요청을 보낸다. (비동기 함수이기때문에 기다려야 한다.)
            try
            {
                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception e)
            {
                Debug.LogError($"서버 요청에 실패 했습니다.: {path}, {e.Message}");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    public async static UniTask<ServerResponse> PostAsync(string path, string json, string accessToken = null)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만든다.
        string finalUrl = BaseUrl + path;

        // 2. POST 요청을 만든다.
        using (UnityWebRequest request = UnityWebRequest.Post(finalUrl, json, "application/json"))
        {
            request.timeout = TimeoutSeconds;
            if (!string.IsNullOrEmpty(accessToken))
            {
                request.SetRequestHeader("Authorization", "Bearer " + accessToken);
            }

            // 3. 요청을 보낸다. (비동기 함수이기때문에 기다려야 한다.)
            try
            {
                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception e)
            {
                Debug.LogError($"서버 요청에 실패 했습니다.: {path}, {e.Message}");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }
}