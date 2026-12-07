using Pause;
using StarterAssets;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Speaker : MonoBehaviour, IInteractable
{
	private DialogueSystem dialogueSystem;

	[SerializeField] private StarterAssetsInputs starterAssetsInputs;
	[SerializeField] private InputActionAsset playerInputActions;

	[SerializeField] private Dialogue dialogue;

	private int currentLineIndex;
	private bool isSpeaking, isActive;

	[SerializeField] private float breathDelay = 0.15f;
	[SerializeField] private float punctuationDelay = 0.25f;

	public bool interacted = false;

	// The speaker makes a voice sound per every x amount of characters typed.
	private float voiceFrequency = 2.0f;

	private void Start()
	{
		dialogueSystem = DialogueSystem.Instance;
	}

	public bool CanInteract()
	{
		return !isActive;
	}

	public Dialogue GetDialogue()
	{
		return dialogue;
	}

	public void Interact()
	{
		// If no dialogue data or the game is paused while the dialogue isn't active.
		if (dialogue == null || (PauseSystem.IsGamePaused && !isActive)) return;

		if (isActive)
		{
			// Only let the user go to the next line if the current one is already fully typed out.
			// OR let them skip to the end, then retry the next line attempt.
			if (dialogueSystem.GetTextMaxCharacters() == dialogue.lines[currentLineIndex].line.Length)
			{
				NextLine();
			}
			else
			{
				dialogueSystem.SetTextMaxCharacters(dialogue.lines[currentLineIndex].line.Length);
			}
		}
		else
		{
			StartDialogue();
		}
	}

	private void StartDialogue()
	{
		isActive = true;

		currentLineIndex = 0;

		dialogueSystem.SetInfo(dialogue.speakerName);
		dialogueSystem.ShowUI(true);

		PauseSystem.SetPause(true);

		DisplayCurrentLine();
	}

	private void DisplayCurrentLine()
	{
		StopAllCoroutines();
		StartCoroutine(TypeLine());
	}

	private IEnumerator TypeLine()
	{
		isSpeaking = true;

		string currentLine = dialogue.lines[currentLineIndex].line;

		dialogueSystem.SetTextMaxCharacters(0);
		dialogueSystem.SetText(currentLine);

		while (dialogueSystem.GetTextMaxCharacters() < currentLine.Length)
		{
			dialogueSystem.SetTextMaxCharacters(dialogueSystem.GetTextMaxCharacters() + 1);

			int currentMaxChars = dialogueSystem.GetTextMaxCharacters();
			char currentChar = currentLine[currentMaxChars - 1];
			bool isBreath = dialogueSystem.GetBreathChars().Contains(currentChar);
			bool isPunctuation = dialogueSystem.GetPunctuationChars().Contains(currentChar);
			bool playVoice = currentMaxChars % voiceFrequency == 0;

			// if (playVoice && !isBreath && !isPunctuation)
				// AudioSystem.PlayVoice(dialogue.speakerVoice, dialogue.voicePitch);

			float typingSpeed = dialogue.typingSpeed;
			if (isBreath)
			{
				typingSpeed = breathDelay;
			}
			else if (isPunctuation)
			{
				typingSpeed = punctuationDelay;
			}

			yield return new WaitForSeconds(typingSpeed);
		}

		// The line has been typed out
		isSpeaking = false;

		// Start the next line if the current one wants to
		if (dialogue.lines[currentLineIndex].autoProgress)
		{
			yield return new WaitForSeconds(dialogue.autoProgressDelay);
			NextLine();
		}
	}

	private void NextLine()
	{
		if (isSpeaking)
		{
			// Next line while currently typing skips to the end of the current line
			StopAllCoroutines();
			dialogueSystem.SetTextMaxCharacters(dialogue.lines[currentLineIndex].line.Length);
			isSpeaking = false;
		}

		// Clear any choices
		dialogueSystem.ClearChoices();

		// See if the current line ends the dialogue
		if (dialogue.lines[currentLineIndex].endDialogue)
		{
			EndDialogue();
			return;
		}

		// If decisions exist, display the choices for it
		if (dialogue.lines[currentLineIndex].playerChoices.Length > 0)
		{
			foreach (Choice choice in dialogue.lines[currentLineIndex].playerChoices)
			{
				DisplayChoices(choice);
			}

			// Wait for player choice.
			return;
		}

		// If more lines exist, type the next one
		if (++currentLineIndex < dialogue.lines.Length)
		{
			DisplayCurrentLine();
		}
		else
		{
			EndDialogue();
		}
	}

	// TODO: Figure out why this is public
	public void EndDialogue()
	{
		StopAllCoroutines();
		isActive = false;
		dialogueSystem.SetText(string.Empty);
		dialogueSystem.ShowUI(false);
		PauseSystem.SetPause(false);

		// Lock the mouse for FPS control
		// The starterAssetsInputs automatically makes the cursor locked whenever the app is in focus
		starterAssetsInputs.SetCursorState(true);

		interacted = true;
	}

	private void DisplayChoices(Choice choice)
	{
		// Enable cursor control for choice selection
		starterAssetsInputs.SetCursorState(false);

		int nextIndex = choice.destination;
		string choiceText = choice.text;
		dialogueSystem.CreateChoiceButton(choiceText, () => ChooseOption(nextIndex));

		// Disable player input action map to avoid blocking the OnClick() that the Button listens for
		playerInputActions.FindActionMap("player").Disable();
	}

	private void ChooseOption(int nextIndex)
	{
		// Disable cursor control after choice is made
		starterAssetsInputs.SetCursorState(true);

		currentLineIndex = nextIndex;
		dialogueSystem.ClearChoices();
		DisplayCurrentLine();

		// Enable player action map if it was disabled by any choice buttons
		playerInputActions.FindActionMap("player").Enable(); // PHEW!
	}
}
