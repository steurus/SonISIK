using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float hitPoints =100f;
    [SerializeField] bool isBoss = false;
    
    [SerializeField] AudioClip hitSound;
    
    bool isDead = false;

    public bool IsDead()
    {
        return isDead;
    }

    public void TakeDamage(float damage)
    {
        
        BroadcastMessage("OnDamageTaken");
        hitPoints -=damage;
        
        AudioSource zombiSesCalar = GetComponent<AudioSource>();
        
        //Eğer zombi ölmediyse ve bir ses dosyası koyduysak sesi çal
        if (zombiSesCalar != null && hitSound != null)
        {
            zombiSesCalar.PlayOneShot(hitSound);
        }
        
        if(hitPoints <=0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }
        isDead = true;
        GetComponent<Animator>().SetTrigger("Die");
        
        if (isBoss == true)
        {
            GameObject.Find("BackgroundMusic").GetComponent<AudioSource>().Stop();
        }
    }
}
