using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Transactions;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using TMPro;

public class ballMouvement : MonoBehaviour
{
    [SerializeField] private float forceX,forceY;
    [SerializeField] private TMP_Text player1;
    [SerializeField] private TMP_Text player2;
    private float aeraLimit = 14f;
    private Vector3 initialPosition;
    private Vector3 force;
    private Rigidbody rigidbodyReference;
    private int score1, score2;
      private void updateTextScore(){
        player1.text = score1.ToString();
        player2.text = score2.ToString();
    }
    private void ballLaunch(){
        updateTextScore();

        int newForce = Random.Range(1,4);
            switch (newForce){
                case 1:
                    force = new Vector3(forceX, forceY, 0);
                    break;
                case 2:
                    force = new Vector3(-forceX, forceY, 0);
                    break;
                case 3:
                    force = new Vector3(forceX, -forceY, 0);
                    break;
                case 4:
                    force = new Vector3(-forceX, -forceY, 0);
                    break;
            }
        rigidbodyReference.AddForce(force, ForceMode.Impulse);
    }
    
    // Start is called before the first frame update
    void Start()
    {
        initialPosition = transform.position;
        rigidbodyReference = GetComponent<Rigidbody>();
        ballLaunch();
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.x < -aeraLimit || transform.position.x > aeraLimit){
            if(transform.position.x < -aeraLimit) score2++;
            if(transform.position.x > aeraLimit) score1++;
            rigidbodyReference.velocity = Vector3.zero;
            rigidbodyReference.angularVelocity = Vector3.zero;
            transform.position = initialPosition;
            ballLaunch();
        }
    }
/*
    //Collisions Detection
    void OnCollisionEnter(Collision collision)
    {
        foreach (GameObject otherObjects in collisions){
            if(collision.collider.gameObject == otherObjects){
                force = Vector3.Reflect(rigidbodyReference.velocity, collision.contacts[0].normal);
            }
        }
    }
*/
}
