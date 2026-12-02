using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ControllerCalibration : MonoBehaviour
{
    Vector3 realPosition;
    [SerializeField] List<GameObject> calibrationPoints = new List<GameObject>();
    GameObject currentPoint;

    List<Vector3> pointRays = new List<Vector3>();

    Vector3 averagePoint = Vector3.zero;

    int currentPointIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPoint = calibrationPoints[0];

    }

    // Update is called once per frame
    void Update()
    {
        var pad = UnityEngine.InputSystem.PS5.DualSenseGamepad.GetBySlotIndex(0);

        if (pad.rightTrigger.wasPressedThisFrame)
        {
            Vector3 calibrationRay = pad.orientation.value * currentPoint.transform.forward;

            pointRays.Add(calibrationRay);

            currentPoint.GetComponent<Image>().color = Color.white;
            currentPoint = calibrationPoints[currentPointIndex];
            currentPoint.GetComponent<Image>().color = Color.green;
            currentPointIndex++;
        }
        if(currentPointIndex >= 4) 
        {
            for (int i  = 0; i < pointRays.Count; i++) 
            {
                for (int j = 0; j < pointRays.Count; j++) 
                {
                    Vector3 point1;
                    Vector3 point2;
                    if (ClosestPointsOnTwoLines(out point1, out point2, pointRays[i], pointRays[j], calibrationPoints[i].transform.position, calibrationPoints[j].transform.position)) 
                    {
                        if(i == 0 && j == 0)
                        {
                            averagePoint = (point1 + point2) / 2;
                        }
                        else 
                        {
                            averagePoint = (averagePoint + point1 + point2) / 3;
                        }
                    }
                }
            }
            transform.position = averagePoint;
        }
    }

    public Vector3 GetControllerRealPosition() 
    {
        return realPosition;
    }

    public static bool ClosestPointsOnTwoLines(out Vector3 closestPointLine1, out Vector3 closestPointLine2, Vector3 linePoint1, Vector3 lineVec1, Vector3 linePoint2, Vector3 lineVec2)
    {

        closestPointLine1 = Vector3.zero;
        closestPointLine2 = Vector3.zero;

        float a = Vector3.Dot(lineVec1, lineVec1);
        float b = Vector3.Dot(lineVec1, lineVec2);
        float e = Vector3.Dot(lineVec2, lineVec2);

        float d = a * e - b * b;

        //lines are not parallel
        if (d != 0.0f)
        {

            Vector3 r = linePoint1 - linePoint2;
            float c = Vector3.Dot(lineVec1, r);
            float f = Vector3.Dot(lineVec2, r);

            float s = (b * f - c * e) / d;
            float t = (a * f - c * b) / d;

            closestPointLine1 = linePoint1 + lineVec1 * s;
            closestPointLine2 = linePoint2 + lineVec2 * t;

            return true;
        }

        else
        {
            return false;
        }
    }
}
