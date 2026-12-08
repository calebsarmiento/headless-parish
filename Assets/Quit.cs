using UnityEngine;

public class Quit : MonoBehaviour
{
	private void onExit()
	{
		QuitGame();
		print("Quitting the application...");
	}

	public void QuitGame()
	{
		Application.Quit();
	}
}
