using UnityEngine;

public class Move : MonoBehaviour
{
    [SerializeField] Transform startTrans;
    [SerializeField] Transform endTrans;

    Vector3 startPosition;
    Vector3 endPosition;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = startTrans.position;
        endPosition = endTrans.position;
    }

    // Update is called once per frame
    void Update()
    {
        float theta = Time.time % 360;
        transform.position = Vector3.Lerp(startPosition, endPosition, Mathf.Sin(theta));
    }
}
