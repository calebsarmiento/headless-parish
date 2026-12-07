using UnityEngine;
using UnityEngine.UI;

public class InteractionDetector : MonoBehaviour
{
	private IInteractable interactableInRange = null;
	private GameObject interactableGameObject = null;
	[SerializeField] private Transform cameraRoot;

	[SerializeField] private Sprite[] interactionIcons;
	[SerializeField] private GameObject interactionIcon;


	[SerializeField] private float maxInteractionDistance = 2.5f;

	private LayerMask layerMask;

	private void Awake()
	{
		layerMask = LayerMask.GetMask("Player");
	}

	private void Start()
	{
		// Default interaction icon is in the first indice.
		interactionIcon.GetComponent<Image>().sprite = interactionIcons[0];
	}

	private void FixedUpdate()
	{
		FindInteractable();
	}

	// Handle interacting by pressing the 'E' key and left mouse button (hopefully)
	public void OnInteract()
	{
		Interact();
	}

	public void Interact()
	{
		interactableInRange?.Interact();
	}

	private void FindInteractable()
	{
		// Check if the player is looking at something that is interactable
		if
		(
			Physics.Raycast(cameraRoot.position, cameraRoot.TransformDirection(Vector3.forward), out RaycastHit hit, maxInteractionDistance, ~layerMask)
			&& hit.transform.gameObject.TryGetComponent(out IInteractable interactable)
			&& hit.distance < maxInteractionDistance
		)
		{
			// Debug.DrawRay(cameraRoot.position, cameraRoot.TransformDirection(Vector3.forward) * hit.distance, Color.blue);
			// Handle case where we found the interactable we're currently interacting with. Only check if it CanInteract AFTER we hit it with our raycast.
			if (interactable.CanInteract()) interactableInRange = interactable;


			// Hard coded to set interaction image to thought bubble or speech bubble depending on if the speaker has no name or a name, respectively.
			interactableGameObject = hit.transform.gameObject;
			string speakerName = interactableGameObject.GetComponent<Speaker>().GetDialogue().speakerName;
			if (speakerName == null || speakerName == string.Empty)
			{
				interactionIcon.GetComponent<Image>().sprite = interactionIcons[2];
			}
			else
			{
				interactionIcon.GetComponent<Image>().sprite = interactionIcons[1];
			}
		}
		else
		{
			// Debug.DrawRay(cameraRoot.position, cameraRoot.TransformDirection(Vector3.forward) * maxInteractionDistance, Color.orange);
			interactableInRange = null;
			interactionIcon.GetComponent<Image>().sprite = interactionIcons[0];
		}
	}
}
