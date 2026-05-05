using System;
using UnityEngine;

public class PaddelAudioManager : MonoBehaviour
{
   [SerializeField] private AudioSource paddleSfx;

   private void OnCollisionEnter2D(Collision2D other)
   {
      if (other.gameObject.GetComponent<BallMovement>())
      {
         paddleSfx.Play();
      }
   }
}
