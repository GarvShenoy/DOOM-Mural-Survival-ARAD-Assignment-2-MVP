//https://chatgpt.com/share/6b240902-40b4-83ec-86b8-c67deb2046fa
// https://chatgpt.com/share/6b2408d5-9100-83ec-a72f-b4046e575880
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class PlayerShooting : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera arCamera;
    [SerializeField] private TMP_Text ammoText;

    [Header("Shooting Settings")]
    [SerializeField] private float shootingRange = 20f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float shootingCooldown = 0.4f;

    [Header("Ammunition")]
    [SerializeField] private int magazineSize = 30;

    private int currentAmmo;
    private float nextShotTime;

    private void Start()
    {
        currentAmmo = magazineSize;
        UpdateAmmoUI();
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
                return;

            Shoot();
        }
    }

    private void Shoot()
    {
        if (Time.time < nextShotTime)
            return;

        if (currentAmmo <= 0)
        {
            Debug.Log("Out of ammunition!");
            return;
        }

        nextShotTime = Time.time + shootingCooldown;

        currentAmmo--;

        UpdateAmmoUI();

        // Create a ray from the centre of the camera.
        Ray ray = arCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            shootingRange)) //used a normal raycast instead of the ar one as getting a response from the ar planes is not what we are looking for, but rather just from the enemy object
        {
            EnemyHealth enemy =
                hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Debug.Log("Enemy hit!");
            }
        }
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text =
                "AMMO: " + currentAmmo + " / " + magazineSize;
        }
    }
}
