using FishNet.Object;
using UnityEngine;

public class PlayerCamera2 : NetworkBehaviour
{
    [SerializeField] private Camera _cameraPreFab;
    [SerializeField] private Transform _cameraHolder;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void OnStartClient(){
        // Diese Methode wird aufgerufen, sobald dieses Objekt auf dem Client Startet, ähnlich wie Monobehaviour.Start 
        if (IsOwner){
            Instantiate(_cameraPreFab,_cameraHolder);  //Instanziiere das PreFab auf dem CameraHolder
        }
    }
}


