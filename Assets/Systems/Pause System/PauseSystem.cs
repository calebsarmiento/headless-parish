using UnityEngine;

namespace Pause
{
	public class PauseSystem
	{
		public static bool IsGamePaused { get; private set; } = false;
		public static void SetPause(bool pause)
		{
			IsGamePaused = pause;
		}
	}
}

