using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Win : MonoBehaviour
{

    public GameObject winScreen;
    public GameObject other;

    private void OnTriggerEnter(Collider other)
    {
        winScreen.SetActive(true);

    }
}
