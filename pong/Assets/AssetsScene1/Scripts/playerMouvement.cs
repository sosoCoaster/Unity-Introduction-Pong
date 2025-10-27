using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerMouvement : MonoBehaviour
{

    [SerializeField] private KeyCode up;
    [SerializeField] private KeyCode down;
    [SerializeField] private float speed;
    private float limitDown = -4.9f, limitUp = 5.2f;
    private void movePlayer(){
            if(Input.GetKey(up)){
                transform.position = new Vector3(transform.position.x, transform.position.y + speed, transform.position.z);
            }
            if(Input.GetKey(down)){
                transform.position = new Vector3(transform.position.x, transform.position.y - speed, transform.position.z);

            }
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.y < limitDown){
            transform.position = new Vector3(transform.position.x, limitDown, transform.position.z);
        }
        if(transform.position.y > limitUp){
            transform.position = new Vector3(transform.position.x, limitUp, transform.position.z);
        }
        else{
            movePlayer();
        }
    }
}
