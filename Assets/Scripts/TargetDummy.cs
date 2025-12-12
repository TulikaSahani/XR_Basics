using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class TargetDummy : MonoBehaviour
{
    [SerializeField] private int health = 100;
    [SerializeField] private Animator dummyAnimator;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Weapon"))
        {
            dummyAnimator.Play("pushed");
            health -= 10;
            if (health <= 0)
            {
                dummyAnimator.Play("died");
                GetComponent<BoxCollider>().enabled = false;
            }
        }
    }

    public void ActivateDummy()
    {
        dummyAnimator.Play("Activate");
        GetComponent<BoxCollider>().enabled = true;
        health = 100;
    }
}
