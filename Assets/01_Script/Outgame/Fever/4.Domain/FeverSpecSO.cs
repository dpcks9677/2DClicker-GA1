using UnityEngine;

// 피버 기획 값을 들고 있는 ScriptableObject.
[CreateAssetMenu(fileName = "FeverSpec", menuName = "CapybaraClicker/Fever Spec")]
public class FeverSpecSO : ScriptableObject
{
    [SerializeField] private FeverSpec _spec;

    public FeverSpec Spec => _spec;
}
