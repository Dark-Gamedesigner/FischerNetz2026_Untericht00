using System;
using System.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float _flatDistance;
    [SerializeField] private float _heightOffSet;
    [SerializeField] private Transform _target = null;

    [SerializeField] private Transform _myPlayer;

    private float nextTargetAcquisition = 1; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        AquireTarget();
       
    }

    IEnumerator PerpetualTargetAcquisition(){
        while (true){
            yield return new WaitForSeconds(2);
            AquireTarget();
        }
    }




    private void AquireTarget(){
        _myPlayer = GetComponentInParent<PlayerMovement>().transform;
        // Finde eine Komponente in den Eltern, um diesen als eigenen Spieler zu markieren

        // Hole alle Spieler in der Szene
        var allPlayers = GameObject.FindGameObjectsWithTag("Player");

        foreach (var player in allPlayers){
            if (player.transform == _myPlayer){
                //Wenn der eigene Spieler gefunden wurde, gehe in die nächste Ilteration, da ich mich nicht selber als Ziel haben kann.
                continue;
            }

            _target = player.transform;
            break;
        }
    }

// Update is called once per frame
    void Update(){
        if (nextTargetAcquisition < Time.time){
            AquireTarget();
            nextTargetAcquisition = Time.time + 2;
        }
        
        if (_target == null || _myPlayer == null){ }

        transform.LookAt(_target);

        Vector3 fromTargetToPlayer = _myPlayer.position - _target.position;

        fromTargetToPlayer = Vector3.ProjectOnPlane(fromTargetToPlayer, Vector3.up);
        // Abgeflacht, sodass wir in der X/Z Ebene bleiben.

        Vector3 cameraOffSet = fromTargetToPlayer.normalized * _flatDistance;
        // neuer Vector mit der selben Richtung wie fromTargetToPlayer, aber mit einer Länge, die floatDistance entspricht.

        cameraOffSet += Vector3.up * _heightOffSet;
        // Schiebe um _hightOffSet nach oben.

        transform.position = _myPlayer.position + cameraOffSet;
    }
}