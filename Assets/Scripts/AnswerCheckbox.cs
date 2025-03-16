using UnityEngine;
using UnityEngine.UI;

public class AnswerCheckbox : MonoBehaviour
{
    public int teamID; 
    public int responseID;
    private Toggle toggle;

    private void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(OnToggleValueChanged);
    }

    private void OnDestroy()
    {
        toggle.onValueChanged.RemoveListener(OnToggleValueChanged);
    }

    private void OnToggleValueChanged(bool isOn)
    {
        if (isOn)
        {
            DeselectOtherCheckboxesForTeam();
        }
    }

    private void DeselectOtherCheckboxesForTeam()
    {
        AnswerCheckbox[] allCheckboxes = Object.FindObjectsByType<AnswerCheckbox>(FindObjectsSortMode.None);

        foreach (var checkbox in allCheckboxes)
        {
            if (checkbox != this && checkbox.teamID == teamID)
            {
                checkbox.toggle.isOn = false;
            }
        }
    }
}
