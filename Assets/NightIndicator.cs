using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class NightIndicator : MonoBehaviour
{
	[SerializeField] private UnityEvent eventsToToggle;

	public InputAction nightAction;

	void Start()
	{
		nightAction.Enable();
	}

	void Update()
	{
		if (nightAction.triggered)
		{
			eventsToToggle.Invoke();
			print("night action performed!");
		}
	}
}
