using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
	public void ChangeScene(string nextSceneName)
	{
		SceneManager.LoadScene(nextSceneName);
	}
}
