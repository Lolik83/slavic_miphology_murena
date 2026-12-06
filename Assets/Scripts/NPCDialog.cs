    using UnityEngine;

[CreateAssetMenu(fileName ="NewNPCDialogue", menuName ="NPC Dialogue")]

public class NPCDialog : ScriptableObject
{
    public string npcName;
    public Sprite npcPortrait;
    public string[] dialogueLines;
    public bool[] autoProgressLines;
    public bool[] endDialogueLines;
    public float autoProgressDelay = 1.5f;
    public float typingSpeed = 0.05f;
    public AudioClip voiceSound;
    public float voicePitch = 1f;


    public DialogueChoice[] choices;

    public int questInProgressIndex;
    public int questCompletedIndex;
    public Quest quest;

    private void OnValidate()
    {

        if (autoProgressLines == null || autoProgressLines.Length != dialogueLines.Length)
        {

            bool[] newArray = new bool[dialogueLines.Length];


            if (autoProgressLines != null)
            {
                for (int i = 0; i < Mathf.Min(autoProgressLines.Length, newArray.Length); i++)
                {
                    newArray[i] = autoProgressLines[i];
                }
            }
            autoProgressLines = newArray;
        }
        if (endDialogueLines == null || endDialogueLines.Length != dialogueLines.Length)
        {

            bool[] newArray = new bool[dialogueLines.Length];


            if (endDialogueLines != null)
            {
                for (int i = 0; i < Mathf.Min(endDialogueLines.Length, newArray.Length); i++)
                {
                    newArray[i] = endDialogueLines[i];
                }
            }
            endDialogueLines = newArray;
        }
        if (choices != null)
        {
            foreach (DialogueChoice choice in choices)
            {
                // Если массив дает квестов меньше, чем ответов
                if (choice.givesQuest == null || choice.givesQuest.Length != choice.dialogChoices.Length)
                {
                    bool[] newGivesQuest = new bool[choice.dialogChoices.Length];

                    // Переносим старые значения, чтобы галочки не слетали при изменении
                    if (choice.givesQuest != null)
                    {
                        for (int i = 0; i < Mathf.Min(choice.givesQuest.Length, newGivesQuest.Length); i++)
                        {
                            newGivesQuest[i] = choice.givesQuest[i];
                        }
                    }
                    choice.givesQuest = newGivesQuest;
                }
            }
        }
    }
}
[System.Serializable]
public class DialogueChoice
{
    public int dialogueIndex;
    public string[] dialogChoices;
    public int[] nextDialogueIndexes;
    public bool[] givesQuest;
}
