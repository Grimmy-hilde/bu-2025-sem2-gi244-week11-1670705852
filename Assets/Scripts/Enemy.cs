using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 3f;
    private Rigidbody rb;
    private GameObject player;
    private bool isStunned = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
       player = GameObject.Find("Player");
    }

    private void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!isStunned)
        {
            Vector3 dir = player.transform.position - transform.position;
            dir.Normalize();
            rb.AddForce(dir * speed);
        }
    }

    public void Stunned ()
    {
        isStunned = true;
        
        if (isStunned == true)
        {

            rb.linearVelocity = Vector3.zero;
            if (countdownRoutine != null)
            {
                StopCoroutine(countdownRoutine);
            }
            StartCoroutine(StunnedCountDown());
        }
    }

    private Coroutine countdownRoutine;
    IEnumerator StunnedCountDown()
    {
        
        yield return new WaitForSeconds(5f);
        isStunned = false;
    }
}
