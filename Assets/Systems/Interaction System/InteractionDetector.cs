using UnityEngine;

public class InteractionDetector : MonoBehaviour
{
	private IInteractable interactableInRange = null;
	[SerializeField] private Transform cameraRoot;
	[SerializeField] private GameObject interactionIcon;
	[SerializeField] private float maxInteractionDistance = 2.5f;

	private LayerMask layerMask;

	private void Awake()
	{
		layerMask = LayerMask.GetMask("Player");
	}
	
	private void Start()
	{
		interactionIcon.SetActive(false);
	}

	private void FixedUpdate()
	{
		FindInteractable();
	}

	public void OnInteract()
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
			Debug.DrawRay(cameraRoot.position, cameraRoot.TransformDirection(Vector3.forward) * hit.distance, Color.blue);
			// Handle case where we found the interactable we're currently interacting with. Only check if it CanInteract AFTER we hit it with our raycast.
			if (interactable.CanInteract()) interactableInRange = interactable;
			interactionIcon.SetActive(true);
		}
		else
		{
			Debug.DrawRay(cameraRoot.position, cameraRoot.TransformDirection(Vector3.forward) * maxInteractionDistance, Color.orange);
			interactableInRange = null;
			interactionIcon.SetActive(false);
		}
	}
}
