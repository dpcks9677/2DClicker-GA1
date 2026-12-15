using UnityEngine;

// 자식의 IFeedback들을 모아 두고 한꺼번에 재생하는 클래스
public class FeedbackContainer : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        // 1. 자식에 있는 모든 피드백을 찾아 둔다
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void PlayAll(ClickInfo clickInfo)
    {
        // 1. 모아 둔 피드백을 차례로 재생한다
        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play(clickInfo);
        }
    }
}
