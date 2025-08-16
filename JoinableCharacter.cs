using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class JoinableCharacter : MonoBehaviour
{
    public PartyMemberInfo MemberToJoin;
    [SerializeField] private GameObject interactPrompt;
    [SerializeField] private GameObject PopUp;
    [SerializeField] private TextMeshProUGUI text;

    private const string JOIN_CAUTION = " Has Joint The Party";
    private void Start()
    {
        CheckIfJoined();
    }

    public void ShowInteractPrompt(bool showPrompt)
    {
        if(showPrompt == true)
        {
            interactPrompt.SetActive(true);
        }
        else
        {
            interactPrompt.SetActive(false);
        }
    }

    public void CheckIfJoined()
    {
        List<PartyMember> currParty = FindFirstObjectByType<PartyManager>().GetCurrentParty();

        for(int i = 0; i < currParty.Count; i++)
        {
            if (currParty[i].MemberName == MemberToJoin.MemberName)
            {
                gameObject.SetActive(false);
                text.text = currParty[i].MemberName+ JOIN_CAUTION;
                PopUp.SetActive(true);
                Invoke("Disappear",2f);
            }
        }
    }

    private void Disappear()
    {
        PopUp.SetActive(false);
    }
}
