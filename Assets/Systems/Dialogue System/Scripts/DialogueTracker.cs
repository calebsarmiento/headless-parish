using UnityEngine;
using UnityEngine.Events;

public class DialogueTracker : MonoBehaviour
{
	/*
	 * The list of speakers that must be interacted with before the event to trigger can be triggered
	 */
	[SerializeField] private Speaker[] speakerTrackingList;

	[SerializeField] private UnityEvent eventToTrigger;

	private bool interacted;

	private void Update()
	{
		if (speakerTrackingList.Length == 0) return;

		foreach (Speaker speaker in speakerTrackingList)
		{
			if (!speaker.interacted)
			{
				return;
			}
			else
			{
				interacted = true;
			}
		}

		if (interacted)
		{
			eventToTrigger.Invoke();
		}
	}
}
