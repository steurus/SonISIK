using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] Camera FPCamera;
    [SerializeField] float range = 100f;
    [SerializeField] float damage = 30f;
    [SerializeField] ParticleSystem muzzleFlash;
    [SerializeField] GameObject hitEffect;
    [SerializeField] Ammo ammoSlot;
    [SerializeField] AmmoType ammoType;
    [SerializeField] float timeBetweenShots = 0.5f;
    [SerializeField] TextMeshProUGUI ammoText;
    
    [SerializeField] AudioClip shootSound; 
    [SerializeField] [Range(0f, 1f)] float shootVolume = 1f; // Tabanca sesi şiddeti
    
    [SerializeField] AudioClip impactSound; 
    [SerializeField] [Range(0f, 1f)] float impactVolume = 1f; // Çarpma sesi şiddeti

    bool canShoot = true;

    private void OnEnable()
    {
        canShoot = true;
    }

    void Update()
    {
        DisplayAmmo();
        if(Input.GetMouseButtonDown(0) && canShoot == true)
        {
            StartCoroutine(Shoot());
        }
    }

    private void DisplayAmmo()
    {
        int currentAmmo = ammoSlot.GetCurrentAmmo(ammoType);
        ammoText.text = currentAmmo.ToString();
    }

    IEnumerator Shoot()
    {
        canShoot = false;
        if(ammoSlot.GetCurrentAmmo(ammoType) > 0)
        {
            PlayShootSound();
            PlayMuzzleFlash();
            ProcessRaycast();
            ammoSlot.ReduceCurrentAmmo(ammoType);
        }
        yield return new WaitForSeconds(timeBetweenShots);
        canShoot = true;
    }
    
    private void PlayShootSound()
    {
        AudioSource sesCalar = GetComponent<AudioSource>();
        if (sesCalar != null && shootSound != null)
        {
            sesCalar.PlayOneShot(shootSound, shootVolume);
        }
    }

    private void PlayMuzzleFlash()
    {
        muzzleFlash.Play();
    }

    private void ProcessRaycast()
    {
        RaycastHit hit;
        if (Physics.Raycast(FPCamera.transform.position, FPCamera.transform.forward, out hit, range))
        {
            // 1. görsel efekt çalışsın
            CreateHitImpact(hit);
            
            EnemyHealth target = hit.transform.GetComponent<EnemyHealth>();
            
            // 2. eğer hit zombiyse
            if (target != null) 
            {
                target.TakeDamage(damage);
                // Zombiye vurduk
            }
            // 3. eğer hit zombi değilse
            else 
            {
                // Çarpma / Sekme sesini burada çalıyor
                if (impactSound != null)
                {
                    AudioSource.PlayClipAtPoint(impactSound, hit.point, impactVolume);
                }
            }
        }
    }

    private void CreateHitImpact(RaycastHit hit)
    {
        GameObject impact = Instantiate(hitEffect,hit.point,Quaternion.LookRotation(hit.normal));
        Destroy(impact,1);
    }
}
