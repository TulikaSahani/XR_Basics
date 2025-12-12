using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HandAnimation : MonoBehaviour
{
    [SerializeField] private InputActionReference gripRefrence;
    [SerializeField] private InputActionReference triggerRefrence;
    [SerializeField] private InputActionReference canvas;
    [SerializeField] private Animator handAnimator;
    // Update is called once per frame
    void Update()
    {
        float gripValue = gripRefrence.action.ReadValue<float>();
        handAnimator.SetFloat("Grip", gripValue); 

        float triggerValue = gripRefrence.action.ReadValue<float>();
        handAnimator.SetFloat("Grip", triggerValue);
    }
}
 