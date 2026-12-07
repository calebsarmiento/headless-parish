using UnityEngine;

public class ToggleVisibility : MonoBehaviour
{
	[SerializeField] private GameObject visibleGameObject;
	public void SetVisibility(bool visibility)
	{
		visibleGameObject.SetActive(visibility);
	}
}
