using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] float hitPoints =100f;
    
    [SerializeField] AudioClip hasarSesi;

    public void TakeDamage(float damage)
    {
        hitPoints -=damage;
        
        AudioSource oyuncuSesCalar = GetComponent<AudioSource>();
        if (oyuncuSesCalar != null && hasarSesi != null)
        {
            oyuncuSesCalar.PlayOneShot(hasarSesi);
        }
        
        if(hitPoints <=0)
        {
            GetComponent<DeathHandler>().HandleDeath();
        }
    }
}
