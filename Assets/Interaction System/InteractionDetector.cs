using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
	private IInteractable interactableInRange = null;
	[SerializeField] private Transform cameraRoot;
	[SerializeField] private GameObject interactionIcon;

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

	private void OnInteract()
	{
		interactableInRange?.Interact();
	}

	private void FindInteractable()
	{
		// Check if the player is looking at something that is interactable
		if
		(
			Physics.Raycast(cameraRoot.position, cameraRoot.TransformDirection(Vector3.forward), out RaycastHit hit, Mathf.Infinity, ~layerMask)
			&& hit.transform.gameObject.TryGetComponent(out IInteractable interactable)
			&& interactable.CanInteract()
		)
		{
			Debug.DrawRay(cameraRoot.position, cameraRoot.TransformDirection(Vector3.forward) * hit.distance, Color.blue);
			interactableInRange = interactable;
			interactionIcon.SetActive(true);
		}
		else
		{
			Debug.DrawRay(cameraRoot.position, cameraRoot.TransformDirection(Vector3.forward) * 128.0f, Color.orange);
			interactableInRange = null;
			interactionIcon.SetActive(false);
		}
	}
}
