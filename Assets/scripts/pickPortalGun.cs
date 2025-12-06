using System.Diagnostics;
using UnityEngine;

public class PickPortalGun : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            // A partir da raiz
            PortalGun portalGun = other.transform.root.GetComponentInChildren<PortalGun>(true);

            bool pegouAlgo = false;

            if (portalGun != null)
            {
                portalGun.enabled = true;
                pegouAlgo = true;
            }

            if (pegouAlgo)
            {
                Destroy(gameObject);
            }
        }
    }
}