using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_Controls : MonoBehaviour
{
    [SerializeField] private GameObject snapTurn;
    [SerializeField] private GameObject ContinousTurn;
    [SerializeField] private GameObject MoveProvider;
    [SerializeField] private GameObject TeleportProvider;
    [SerializeField] private GameObject TeleportInteractor;

    public void Awake()
    {
        snapTurn.SetActive(false);
        ContinousTurn.SetActive(true);

        MoveProvider.SetActive(true);
        TeleportProvider.SetActive(false);
        TeleportInteractor.SetActive(false);
    }

    public void TurnProviderSelect(int index) 
    {
        if (index == 0)
        {
            snapTurn.SetActive(false);
            ContinousTurn.SetActive(true);
        }
        else
        {
            snapTurn.SetActive(true);
            ContinousTurn.SetActive(false);  
        }
    }

    public void MoveProviderSelect(int index)
    {
        if (index == 0)
        {
            MoveProvider.SetActive(true);
            TeleportProvider.SetActive(false);
            TeleportInteractor.SetActive(false);
        }
        else
        {
            MoveProvider.SetActive(false);
            TeleportProvider.SetActive(true);
            TeleportInteractor.SetActive(true);
        }
    }
}
