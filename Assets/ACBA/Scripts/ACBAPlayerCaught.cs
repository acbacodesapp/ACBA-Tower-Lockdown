using UnityEngine;

namespace ACBA
{
    public class ACBAPlayerCaught : MonoBehaviour
    {
        public float escapeStunSeconds = 5f;
        public int tapsRequired = 12;
        public bool IsCaught { get; private set; }
        int taps;
        ACBARot3rcAI hunter;
        public void CaughtBy(ACBARot3rcAI ai) { if(IsCaught) return; hunter=ai; IsCaught=true; taps=0; var c=GetComponent<ACBAPlayerController>(); if(c)c.enabled=false; }
        public void EscapeTap()
        {
            if(!IsCaught) return;
            taps++;
            if(taps>=tapsRequired)
            {
                IsCaught=false; var c=GetComponent<ACBAPlayerController>(); if(c)c.enabled=true;
                if(hunter) hunter.StunFor(escapeStunSeconds);
            }
        }
        public int TapsRemaining => Mathf.Max(0,tapsRequired-taps);
    }
}
