using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    private PlayerControls playerControls;

    private bool inFrontOfPartyMember;
    private GameObject joinableMember;
    private List<GameObject> overworldCharacters = new List<GameObject>();

    private const string NPC_JOINABLE_TAG = "NPCJoinable";

    private void Awake()
    {
        playerControls = new PlayerControls();
    }
    private void Start()
    {
        playerControls.Player.Interact.performed += _ => Interact();
        SpawnOverworldMembers();
    }
    private void OnEnable()
    {
        playerControls.Enable();
    }
    private void OnDisable()
    {
        playerControls.Disable();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == NPC_JOINABLE_TAG)
        {
            inFrontOfPartyMember = true;
            joinableMember = other.gameObject;
            joinableMember.GetComponent<JoinableCharacter>().ShowInteractPrompt(true);

        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == NPC_JOINABLE_TAG)
        {
            inFrontOfPartyMember=false;
            joinableMember.GetComponent<JoinableCharacter>().ShowInteractPrompt(false);
            joinableMember=null;
        }
    }

    private void Interact()
    {
        if (inFrontOfPartyMember == true && joinableMember != null)
        {
            MemberJoined(joinableMember.GetComponent<JoinableCharacter>().MemberToJoin);
            inFrontOfPartyMember = false;
            joinableMember = null;
        }
    }

    private void MemberJoined(PartyMemberInfo partyMember)
    {
        FindFirstObjectByType<PartyManager>().AddMemberToParty(partyMember.MemberName);
        joinableMember.GetComponent<JoinableCharacter>().CheckIfJoined();

        SpawnOverworldMembers();
    }

    private void SpawnOverworldMembers()
    {
        for(int i =0;i<overworldCharacters.Count;i++)
        {
            Destroy(overworldCharacters[i]);
        }
        overworldCharacters.Clear();

        List<PartyMember> currentParty = FindFirstObjectByType<PartyManager>().GetCurrentParty();

        for(int i =0;i<currentParty.Count;i++)
        {
            if (i == 0)
            {
                GameObject player = gameObject;
                
                GameObject playerVisual = Instantiate(currentParty[i].MemberOverworldPrefab,player.transform.position+Vector3.up,Quaternion.identity);

                playerVisual.transform.SetParent(player.transform);

                player.GetComponent<PlayerController>().SetOverworldVisuals(playerVisual.GetComponent<Animator>(),
                      playerVisual.GetComponent<SpriteRenderer>());

               // playerVisual.GetComponent<MemberFollow>().enabled = false;
                overworldCharacters.Add(playerVisual);
            }
            else
            {
                Vector3 positionToSpawn = transform.position;
                positionToSpawn.x -= i;

                GameObject tempFollower = Instantiate(currentParty[i].MemberOverworldPrefab, positionToSpawn, Quaternion.identity);

               tempFollower.GetComponent<MemberFollow>().SetFollowDistance(i);
                overworldCharacters.Add(tempFollower);
            }
        }
    }

}
