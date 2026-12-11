using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 목표: 웹(HTTP)서버가 제공해주는 텍스처를 받아온다
public class TextureRequestTest : MonoBehaviour
{
    [SerializeField] private string _url = "https://i.pinimg.com/1200x/00/3c/06/003c06d5335a39359cc81083c08f1b82.jpg";

    [SerializeField] private RawImage _rawImage;

    private void Start()
    {
        StartCoroutine(GetTexture());
    }

    private IEnumerator GetTexture()
    {
        // HTTP 웹 서버는 요청을 보내면 응답을 주는 약속을 가지고 있다.
        // (Hyper Text Transfer Protocol, 문자열 전송 약속)

        // 0. URL : 특정 데이터가 있는 주소

        // 1. 주소로 보낼 요청 객체를 만든다
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(_url);

        // 2. 요청을 보내고 응답을 기다린다 (비동기)
        yield return request.SendWebRequest();

        // 3. 요청이 실패한다면 이유를 확인
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(request.error);
            yield break;
        }

        // 응답이 왔는지 확인한다
        Debug.Log(request.downloadHandler.text);
        _rawImage.texture = DownloadHandlerTexture.GetContent(request);
        _rawImage.SetNativeSize();
    }
}
