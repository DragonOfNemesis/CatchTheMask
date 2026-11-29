using UnityEngine;

public class AnimationSync : MonoBehaviour
{
    private float _globalTime;
    private const float _IDLE_TIME = 2f;

    private void Awake()
    {
        _globalTime = 0;
    }

    void Update()
    {
        _globalTime += Time.deltaTime;
        if(_globalTime >= 100) Mathf.Repeat(_globalTime, _IDLE_TIME);
    }

    public float GetAnimationIdleStartPoint()
    {
        return _globalTime / _IDLE_TIME;
    }
}
