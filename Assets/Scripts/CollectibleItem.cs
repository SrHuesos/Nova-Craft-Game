using UnityEngine;
using TMPro;

/// <summary>
/// Handles reliable item collection with the F key, manages the pickup prompt UI,
/// and notifies HUD, Level, and FieldDiscovery systems.
/// </summary>
public class CollectibleItem : MonoBehaviour
{
    [Header("Item Info")]
    public string itemIdPrefix = "especie";
    public string itemName = "Endemic Plant";
    public string discoveryDescription = "Especie vegetal registrada durante la exploración en el ecosistema.";
    public float interactionDistance = 5.0f;
    public float destroyDelay = 1.0f;

    [Header("UI Prompt")]
    public GameObject interactionPromptUI;
    public TMP_Text promptLabelText;
    public string promptMessage = "Oprima F para recoger";

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip collectSound;

    private Transform playerTransform;
    private Animator playerAnimator;
    private bool isPlayerInRange = false;
    private bool isTriggerTouchingPlayer = false;
    private bool isCollected = false;

    void Start()
    {
        RefreshPlayerReference();
        SetPromptVisible(false);
    }

    private void RefreshPlayerReference()
    {
        if (playerTransform != null && playerTransform.gameObject.activeInHierarchy)
            return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            playerAnimator = player.GetComponentInChildren<Animator>();
            if (playerAnimator == null)
            {
                playerAnimator = player.GetComponent<Animator>();
            }
        }
    }

    void Update()
    {
        if (isCollected) return;

        RefreshPlayerReference();

        bool withinDistance = false;
        if (playerTransform != null)
        {
            Vector3 itemFlat = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 playerFlat = new Vector3(playerTransform.position.x, 0f, playerTransform.position.z);
            withinDistance = Vector3.Distance(itemFlat, playerFlat) <= interactionDistance;
        }

        bool shouldShowPrompt = withinDistance || isTriggerTouchingPlayer;

        if (shouldShowPrompt != isPlayerInRange)
        {
            isPlayerInRange = shouldShowPrompt;
            SetPromptVisible(isPlayerInRange);
        }

        if (isPlayerInRange && Input.GetKeyDown(KeyCode.F))
        {
            CollectItem();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;
        if (other.CompareTag("Player") || other.GetComponentInParent<PlayerMovement>() != null)
        {
            isTriggerTouchingPlayer = true;
            SetPromptVisible(true);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (isCollected) return;
        if (other.CompareTag("Player") || other.GetComponentInParent<PlayerMovement>() != null)
        {
            isTriggerTouchingPlayer = true;
            if (!isPlayerInRange)
            {
                isPlayerInRange = true;
                SetPromptVisible(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.GetComponentInParent<PlayerMovement>() != null)
        {
            isTriggerTouchingPlayer = false;
        }
    }

    private void SetPromptVisible(bool visible)
    {
        if (promptLabelText != null)
        {
            if (visible)
            {
                promptLabelText.text = promptMessage;
            }
            promptLabelText.gameObject.SetActive(visible);
        }

        if (interactionPromptUI != null)
        {
            interactionPromptUI.SetActive(visible);
        }
    }

    /// <summary>
    /// Forces collection of this item cleanly when needed.
    /// </summary>
    public void ForceCollect()
    {
        if (!isCollected)
        {
            CollectItem();
        }
    }

    private void CollectItem()
    {
        if (isCollected) return;

        isCollected = true;
        isPlayerInRange = false;
        isTriggerTouchingPlayer = false;
        SetPromptVisible(false);

        if (audioSource != null && collectSound != null)
        {
            audioSource.PlayOneShot(collectSound);
        }

        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("PickUp");
        }

        if (FieldDiscovery.Instance != null)
        {
            string cleanPrefix = string.IsNullOrEmpty(itemIdPrefix) ? "especie" : itemIdPrefix.ToLower().Replace(" ", "_");
            string cleanName = itemName.ToLower().Replace(" ", "_");
            FieldDiscovery.Instance.AddDiscovery(
                cleanPrefix + "_" + cleanName,
                itemName,
                discoveryDescription,
                FieldDiscoveryCategory.Especie
            );
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.NotifyNewItemCollected();
        }
        else
        {
            Debug.LogWarning("[CollectibleItem] UIManager.Instance is null in this scene.");
        }

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.AddCollectible();
        }
        else
        {
            Debug.LogWarning("[CollectibleItem] LevelManager.Instance is null in this scene.");
        }

        foreach (MeshRenderer m in GetComponentsInChildren<MeshRenderer>())
        {
            m.enabled = false;
        }

        foreach (Collider c in GetComponentsInChildren<Collider>())
        {
            c.enabled = false;
        }

        Destroy(gameObject, destroyDelay);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}