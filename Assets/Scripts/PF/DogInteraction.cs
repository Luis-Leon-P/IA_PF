using System.Collections;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

public class DogInteraction : MonoBehaviour
{
    private const float InteractionDuration = 5f;

    [SerializeField] private GameObject dialogueCanvas;
    public GameObject Player;

    private BehaviorGraphAgent behaviorAgent;
    private readonly HashSet<Collider2D> playerCollidersInTrigger = new HashSet<Collider2D>();
    private bool isInteracting;

    private void Awake()
    {
        behaviorAgent = GetComponent<BehaviorGraphAgent>();
    }

    private void Start()
    {
        if (dialogueCanvas != null)
            dialogueCanvas.SetActive(false);
    }

    private void Update()
    {
        if (playerCollidersInTrigger.Count > 0 && !isInteracting && Input.GetKeyDown(KeyCode.E))
        {
            if (behaviorAgent == null || dialogueCanvas == null)
                return;

            StartCoroutine(ShowInteraction());
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement playerMovement = other.GetComponentInParent<PlayerMovement>();
        if (IsConfiguredPlayer(playerMovement))
            playerCollidersInTrigger.Add(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerMovement playerMovement = other.GetComponentInParent<PlayerMovement>();
        if (IsConfiguredPlayer(playerMovement))
            playerCollidersInTrigger.Remove(other);
    }

    private bool IsConfiguredPlayer(PlayerMovement playerMovement)
    {
        return Player != null
            && playerMovement != null
            && (playerMovement.transform == Player.transform || playerMovement.transform.IsChildOf(Player.transform));
    }

    private IEnumerator ShowInteraction()
    {
        isInteracting = true;
        bool wasBehaviorEnabled = behaviorAgent.enabled;

        behaviorAgent.enabled = false;
        dialogueCanvas.SetActive(true);

        yield return new WaitForSecondsRealtime(InteractionDuration);

        dialogueCanvas.SetActive(false);
        behaviorAgent.enabled = wasBehaviorEnabled;
        isInteracting = false;
    }
}
