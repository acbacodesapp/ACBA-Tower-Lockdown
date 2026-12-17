
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACBA
{
    [Serializable]
    public class ACBARecording
    {
        public string recordingId;
        public string recordingName;
        public string description;
        public string cameraId;
        public float duration;
        public bool discovered;
        public bool played;
    }

    public class ACBARecordingSystem : MonoBehaviour
    {
        public List<ACBARecording> recordings =
            new List<ACBARecording>();

        public ACBARecording currentRecording;
        public bool isPlaying;

        public event Action<ACBARecording> OnRecordingStarted;
        public event Action<ACBARecording> OnRecordingEnded;

        public bool PlayRecording(string id)
        {
            if (isPlaying)
                return false;

            ACBARecording recording =
                recordings.Find(r => r.recordingId == id);

            if (recording == null || !recording.discovered)
                return false;

            currentRecording = recording;
            currentRecording.played = true;
            isPlaying = true;

            OnRecordingStarted?.Invoke(recording);
            return true;
        }

        public void DiscoverRecording(string id)
        {
            ACBARecording recording =
                recordings.Find(r => r.recordingId == id);

            if (recording == null)
                return;

            recording.discovered = true;
        }

        public void StopPlayback()
        {
            if (!isPlaying)
                return;

            ACBARecording previous = currentRecording;

            isPlaying = false;
            currentRecording = null;

            OnRecordingEnded?.Invoke(previous);
        }

        public bool HasDiscovered(string id)
        {
            ACBARecording recording =
                recordings.Find(r => r.recordingId == id);

            return recording != null && recording.discovered;
        }
    }
}
