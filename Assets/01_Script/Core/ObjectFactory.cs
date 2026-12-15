using Lean.Pool;
using UnityEngine;

// 어떤 프리팹이든 LeanPool로 꺼내고 반납하는 팩토리
public static class ObjectFactory
{
    public static T Create<T>(T prefab, Vector3 position) where T : Component
    {
        // 풀에서 꺼내거나 없으면 새로 만들어 지정한 위치에 둔다
        return LeanPool.Spawn(prefab, position, Quaternion.identity);
    }

    public static void Release<T>(T instance) where T : Component
    {
        // 바로 풀로 돌려보낸다
        LeanPool.Despawn(instance);
    }

    public static void Release<T>(T instance, float delay) where T : Component
    {
        // delay초 뒤에 풀로 돌려보낸다
        LeanPool.Despawn(instance, delay);
    }
}
