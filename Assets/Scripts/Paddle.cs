using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Paddle : MonoBehaviour
{
    protected Rigidbody2D _rigid;
    public float speed = 10.0f;
    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
    }

    public void ResetPos()
    {
        _rigid.position = new(_rigid.position.x, 0.0f);
        _rigid.linearVelocity = new(0f, 0f);
    }

}
