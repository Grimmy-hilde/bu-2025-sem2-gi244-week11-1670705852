using UnityEngine;

public class StunPowerUp : MonoBehaviour
{
   
    private void OnTriggerEnter(Collider other)
    {
     
        if (other.CompareTag("Player"))
        {           
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

            foreach (GameObject enemy in enemies)
            {
                Enemy enemyScript = enemy.GetComponent<Enemy>();
                if (enemyScript != null)
                {
                    enemyScript.Stunned(); 
                }
            }
          
            Destroy(gameObject);
        }
    }
}