using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
public class DiceSideCalculator : MonoBehaviour
{
    public Transform[] diceFaces;
    public Rigidbody rb;
    //private int _diceIndex = -1;
    [SerializeField]
    private bool _hasStoppedRolling;
    private bool _delayFinished;

    public static UnityAction<int, int> OnDiceResult;
    
    public int pasos;   //opcional Efren
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (!_delayFinished && !_hasStoppedRolling && rb.linearVelocity.sqrMagnitude == 0f)
        {
            _delayFinished = true;
            _hasStoppedRolling = true;
            GetNumberOnTopFace();
        }
    }

    [ContextMenu("Get Top Face")]
    public int GetNumberOnTopFace() 
    {
        
        if (diceFaces == null) return -1;

        var topFace = 0;
        var lastYPosition = diceFaces[0].position.y;

        for (int i = 0; i < diceFaces.Length; i++)
        {
            if (diceFaces[i].position.y > lastYPosition)
            {
                lastYPosition = diceFaces[i].position.y;
                topFace = i;
            }
        }

        // return topFace +1;
        return pasos;
    }
}
