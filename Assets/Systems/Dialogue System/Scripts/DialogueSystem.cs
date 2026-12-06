using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DialogueSystem : MonoBehaviour
{
	public static DialogueSystem Instance { get; private set; }

	// Dialogue and Choice UI
	[Header("Dialogue and Choice UI")]
	[SerializeField] private GameObject dialoguePanel;
	[SerializeField] private TMP_Text dialogueText, nameText;
	[SerializeField] private Transform choicePanel;
	[SerializeField] private GameObject choiceButtonPrefab;

	// What characters will make the speaker pause for a split second.
	// Punctuation causes a longer delay.
	[Header("Speaking Behavior")]
	[SerializeField] private string breathChars = ",:;";
	[SerializeField] private string punctuationChars = ".!?";

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		else
		{
			Destroy(gameObject);
		}
	}

	public string GetBreathChars() { return breathChars; }
	public string GetPunctuationChars() { return punctuationChars; }

	public void ShowUI(bool show)
	{
		dialoguePanel.SetActive(show);
	}

	public void SetInfo(string name)
	{
		nameText.text = name;
	}

	public void SetText(string text)
	{
		dialogueText.text = text;
	}

	public int GetTextLength()
	{
		return dialogueText.text.Length;
	}

	public void SetTextMaxCharacters(int maxCharacters)
	{
		dialogueText.maxVisibleCharacters = maxCharacters;
	}

	public int GetTextMaxCharacters()
	{
		return dialogueText.maxVisibleCharacters;
	}

	public void ClearChoices()
	{
		foreach (Transform child in choicePanel)
			Destroy(child.gameObject);
	}

	// Choice Button Constructor
	public GameObject CreateChoiceButton(string choiceText, UnityEngine.Events.UnityAction onClick)
	{
		GameObject choiceButton = Instantiate(choiceButtonPrefab, choicePanel);
		choiceButton.GetComponentInChildren<TMP_Text>().text = choiceText;
		choiceButton.GetComponent<Button>().onClick.AddListener(onClick);

		// Replace null with a specified first focused object if doing stuff with controller input only
		EventSystem.current.SetSelectedGameObject(null);

		return choiceButton;
	}
}
