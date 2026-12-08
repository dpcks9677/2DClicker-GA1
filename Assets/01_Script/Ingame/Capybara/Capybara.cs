using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 대미지(피버 중에는 배수를 곱한다)만큼 골드를 올리고 연출을 모두 재생하며, 손 클릭은 피버 게이지를 채운다.
[RequireComponent(typeof(FeedbackContainer))]
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        // 같은 오브젝트의 연출 묶음을 찾아 둔다.
        _feedbackContainer = GetComponent<FeedbackContainer>();
    }

    public void Hit(ClickInfo clickInfo)
    {
        // 대미지가 0 이하면 아무것도 하지 않는다.
        if (clickInfo.Damage <= 0)
        {
            return;
        }

        // 이번 클릭으로 게이지가 차기 전의 배수를 읽는다.
        double multiplier = FeverManager.Instance.Fever.DamageMultiplier;

        // 배수를 곱한 새 클릭 정보를 만든다.
        ClickInfo multiplied = new ClickInfo(clickInfo.Damage * multiplier, clickInfo.HitPosition, clickInfo.ClickType);

        // 대미지만큼 골드를 올린다.
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, multiplied.Damage));

        // 클릭 정보를 넘겨 연출을 모두 재생한다.
        _feedbackContainer.PlayAll(multiplied);

        // 손 클릭만 피버 게이지를 채운다.
        if (clickInfo.ClickType == ClickType.Manual)
        {
            FeverManager.Instance.TryCharge();
        }
    }
}
