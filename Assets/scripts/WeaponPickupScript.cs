using UnityEngine;

public class WeaponPickup : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {

            GravityGun gravityGun = other.transform.root.GetComponentInChildren<GravityGun>(true);

            bool pegouAlgo = false;

            if (gravityGun != null)
            {
                gravityGun.enabled = true;
                pegouAlgo = true;
            }

            if (pegouAlgo)
            {
                Destroy(gameObject);
            }
        }
    }
}