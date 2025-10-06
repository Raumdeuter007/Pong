using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{
    private Rigidbody2D _rigid;
    public float speed = 200.0f;

    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
    }
    private void Start()
    {
        ResetPos();
        AddStartForce();
    }

    public void AddStartForce()
    {
        float x = Random.value < 0.5f ? -1.0f : 1.0f;
        float y = Random.value < 0.5f ? Random.Range(-1.0f, 0.5f) : Random.Range(0.5f, 1.0f);
        Vector2 dir = new(x, y);
        _rigid.AddForce(dir * speed);
    }
    public void AddForce(Vector2 force)
    {
        _rigid.AddForce(force);
    }

    public void ResetPos()
    {
        _rigid.position = Vector2.zero;
        _rigid.linearVelocity = Vector2.zero;
    }
}
