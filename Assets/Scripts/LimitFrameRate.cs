using UnityEngine;

public class LimitFrameRate : MonoBehaviour

{
    [SerializeField] private int frameRate = 60;


    private void Start()
    {
        QualitySettings.vSyncCount = 0; 
        Application.targetFrameRate = frameRate;
    }


}
