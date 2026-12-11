using UnityEngine;

public class BasicFollow : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float followPower;
    public Transform target;
    Vector3 _startPos;
    Vector3 _targetStartPos;
    void Start()
    {
        _startPos = transform.position;
        _targetStartPos = target.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = _startPos + (target.position-_targetStartPos)*followPower;
    }
}
