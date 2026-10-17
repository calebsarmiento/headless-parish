using UnityEngine;

public class Speaker : MonoBehaviour, IInteractable
{
	private bool isSpeaking = false;
	public bool CanInteract()
	{
		return !isSpeaking;
	}

	public void Interact()
	{
		Debug.Log("Interacted with Interactable!");
	}
}
