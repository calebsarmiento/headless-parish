using UnityEngine;
using UnityEngine.Events;

public class CollisionTrigger : MonoBehaviour
{
	[SerializeField] private UnityEvent eventsToTrigger;

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
		{
			eventsToTrigger?.Invoke();
		}
	}
}
