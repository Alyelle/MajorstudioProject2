using UnityEngine;

public class BasicShake : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float time;
    public Vector2 distance;
    Vector3 _startPos;
    Vector3 _nextPos;
    Vector3 _lastPos;
    float _t;
    void Start()
    {
        if (time == 0) return;
        
        _startPos = transform.position;
        _lastPos = _startPos;
        _nextPos = GetNewPos();
    }

    // Update is called once per frame
    void Update()
    {

        if (time == 0) return;
        
        transform.position = _lastPos + (_nextPos-_lastPos) * EaseInOutSine(_t/time);
        _t += Time.deltaTime;
        if (_t >= time)
        {
            _t -= time;
            _lastPos = _nextPos;
            _nextPos = GetNewPos();
        }
    }

    Vector3 GetNewPos()
    {
        return _startPos + Vector3.up * Random.Range(-distance.y, distance.y) + Vector3.right * Random.Range(-distance.x, distance.x);
    }

    float EaseInOutSine(float x)
    {
        return - (Mathf.Cos(Mathf.PI * x) - 1) /2;
    }

    // function easeInOutSine(x: number): number {
    // return -(Math.cos(Math.PI * x) - 1) / 2;

    // }
}
