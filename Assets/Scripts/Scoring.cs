using UnityEngine;
using UnityEngine.EventSystems;
public class Scoring : MonoBehaviour
{
    public EventTrigger.TriggerEvent scoreTrig;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Ball ball = collision.gameObject.GetComponent<Ball>();
        if (ball != null)
        {
            BaseEventData data = new(EventSystem.current);
            scoreTrig.Invoke(data);
        }
    }
}
