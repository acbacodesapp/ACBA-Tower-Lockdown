
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    [Serializable]
    public class ACBADialogueLine
    {
        public string speakerName;
        [TextArea(2, 5)]
        public string dialogueText;
        public Sprite speakerPortrait;
        public AudioClip voiceClip;
        public bool skippable = true;
    }

    public class ACBADialogueSystem : MonoBehaviour
    {
        public List<ACBADialogueLine> dialogueLines =
            new List<ACBADialogueLine>();

        public int currentLine;
        public bool isPlaying;

        public event Action<ACBADialogueLine> OnDialogueLineChanged;
        public event Action OnDialogueEnded;

        public void StartDialogue()
        {
            if (dialogueLines.Count == 0)
                return;

            currentLine = 0;
            isPlaying = true;
            ShowCurrentLine();
        }

        public void NextLine()
        {
            if (!isPlaying)
                return;

            currentLine++;

            if (currentLine >= dialogueLines.Count)
            {
                EndDialogue();
                return;
            }

            ShowCurrentLine();
        }

        public void SkipDialogue()
        {
            if (!isPlaying)
                return;

            if (!dialogueLines[currentLine].skippable)
                return;

            NextLine();
        }

        public void EndDialogue()
        {
            isPlaying = false;
            currentLine = 0;
            OnDialogueEnded?.Invoke();
        }

        private void ShowCurrentLine()
        {
            if (currentLine < 0 ||
                currentLine >= dialogueLines.Count)
                return;

            OnDialogueLineChanged?.Invoke(
                dialogueLines[currentLine]);
        }
    }
}
