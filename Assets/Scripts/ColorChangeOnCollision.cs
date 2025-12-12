using UnityEngine;

public class ColorChangeOnCollision : MonoBehaviour
{
    public Color newColor; // The color to change to
    public string colorTag; // The tag of the objects with the same color

    private Renderer rend;

    private void Start()
    {
        rend = GetComponent<Renderer>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(colorTag))
        {
            rend.material.color = newColor;
        }
        if (collision.gameObject.CompareTag(colorTag))
        {
            rend.material.color = newColor;
        }
    }
}
