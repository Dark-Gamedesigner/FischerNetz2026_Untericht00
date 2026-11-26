using System.Collections;
using FishNet.Object;
using UnityEngine;

public class Selfdestruction : NetworkBehaviour
{
   public float SecondsBeforeRespawn = 5f;

   public override void OnStartServer(){
      base.OnStartServer();
      StartCoroutine(DespawnAfterSeconds());
   }

   private IEnumerator DespawnAfterSeconds(){                     // Coroutine haben als Return Wert IEnumerator.
                                                                  // Das ist, was der Unity Engine erlaubt die Funktion zu "pausieren" 
                                                                  
      yield return new WaitForSeconds(SecondsBeforeRespawn);      // Yield übersetzt sich in "Abgeben" oder "Freisetzen"
                                                                  // die Funktion löst sich vom Callstack, ohne sich selber zu zerstören
                                                                  
      Despawn();                                                  // Entfernt das Objekt aus dem Server
   }
}
