// By Caleb Sarmiento
// Adapted from Game Code Library's "Top Down Tutorial Series - Unity 2D" on YouTube

using UnityEngine;

[CreateAssetMenu(fileName = "Dialogue", menuName = "Dialogue System/Dialogue")]
public class Dialogue : ScriptableObject
{
	[Header("Speaker Information")]
	public string speakerName;
	public Sprite speakerPortrait;
	public AudioClip speakerVoice;

	[Header("Speaker Behavior")]
	public float voicePitch = 1.0f;
	public float typingSpeed = 0.03f;
	public float autoProgressDelay = 0.1f;

	[Header("Dialogue Lines")]
	public DialogueLine[] lines;

}

[System.Serializable]
public struct DialogueLine
{
	[TextArea] public string line;
	public bool autoProgress;
	public bool endDialogue;
	public Choice[] playerChoices;
}

[System.Serializable]
public struct Choice
{
	[TextArea] public string text;
	public int destination;
}
