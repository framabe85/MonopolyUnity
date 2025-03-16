using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartingPoint : MonoBehaviour
{
    public PlayerRoute currentRoute;

    int routePosition;

    public int steps;

    bool isMoving;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && !isMoving)
        {
            steps = Random.Range(1, 7);
            Debug.Log("Dice rolled " + steps);

            StartCoroutine(Move());
        }
    }

    IEnumerator Move()
    {
        if(isMoving)
        {
            yield break;
        }
        isMoving = true;

        while(steps > 0)
        {
            routePosition++;
            routePosition %= currentRoute.childNodeList.Count;

            Vector3 currentPos = currentRoute.childNodeList[routePosition].position;
            Vector3 nextPos = currentRoute.childNodeList[(routePosition + 1) % currentRoute.childNodeList.Count].position;
            Vector3 direction = (nextPos - currentPos).normalized;

            Vector3 intermediatePos = Vector3.Lerp(currentPos, nextPos, Time.deltaTime * 8f);
            transform.position = intermediatePos;

            if(Vector3.Distance(transform.position, nextPos) < 0.01f)
            {
                steps--;
            }

            yield return null;
        }

        isMoving = false;
    }
}
