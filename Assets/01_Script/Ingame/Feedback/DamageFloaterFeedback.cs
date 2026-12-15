using UnityEngine;

// 맞은 자리에 랜덤한 오프셋을 더해 팩토리로 대미지 플로터를 띄우는 피드백
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private DamageFloater _floaterPrefab;

    [Header("랜덤 오프셋")]
    [SerializeField] private float _offsetX = 0.3f;
    [SerializeField] private float _offsetY = 0.2f;

    public void Play(ClickInfo clickInfo)
    {
        // 1. 프리팹이 비어 있으면 조용히 넘기지 않고 알린다
        if (_floaterPrefab == null)
        {
            Debug.LogError("DamageFloaterFeedback: DamageFloater 프리팹이 연결되지 않았습니다.", this);
            return;
        }

        // 2. 맞은 자리에 랜덤 오프셋을 더한 위치를 구한다
        Vector2 offset = new Vector2(Random.Range(-_offsetX, _offsetX), Random.Range(-_offsetY, _offsetY));
        ClickInfo offsetInfo = new ClickInfo(clickInfo.Damage, clickInfo.HitPosition + offset, clickInfo.ClickType);

        // 3. 팩토리에서 플로터를 받아 연출을 시작하고, 끝나면 팩토리로 반납한다
        DamageFloater floater = ObjectFactory.Create(_floaterPrefab, offsetInfo.HitPosition);
        floater.Show(offsetInfo, ObjectFactory.Release);
    }
}
