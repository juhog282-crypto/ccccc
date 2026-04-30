using UnityEngine;
using UnityEngine.InputSystem;

public class VineGrow : MonoBehaviour
{
    public float growSpeed = 3f;
    public float maxLength = 8f;

    private bool isGrowing = false;

    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E 눌림");
            isGrowing = true;
        }

        if (isGrowing)
        {
            GrowVine();
        }
    }

    void GrowVine()
    {
        Vector3 scale = transform.localScale;

        if (scale.x < maxLength)
        {
            scale.x += growSpeed * Time.deltaTime;
            transform.localScale = scale;
        }
    }
}