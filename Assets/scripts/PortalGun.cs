using System.Diagnostics;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

public class PortalGun : MonoBehaviour
{
    public GameObject leftPortal, rightPortal, iterable;

    public float minDistance = 2.0f;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            ThrowPortal(leftPortal, rightPortal);
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            ThrowPortal(rightPortal, leftPortal);
        }
    }

    bool validarColisao(RaycastHit hit)
    {
        if (hit.collider.gameObject == leftPortal || hit.collider.gameObject == rightPortal)
            return true;

        int layerIter = LayerMask.NameToLayer("Iter");
        int unPortal = LayerMask.NameToLayer("unPortal");

        if (hit.collider.gameObject.layer == layerIter || hit.collider.gameObject.layer == unPortal)
            return true;

        return false;
    }

    void ThrowPortal(GameObject spawn, GameObject outroPortal)
    {
        int x = Screen.width / 2;
        int y = Screen.height / 2;

        Ray ray = Camera.main.ScreenPointToRay(new Vector3(x, y));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {

            bool invalido = validarColisao(hit);

            if (invalido)
                return;

            if (outroPortal.GetComponent<Portal>().portalAtivo)
            {
                float distanceToOther = Vector3.Distance(hit.point, outroPortal.transform.position);
                if (distanceToOther < minDistance) return;
            }

            if (spawn.GetComponent<Portal>().portalAtivo)
            {
                float distanciaEntrePortais = Vector3.Distance(hit.point, spawn.transform.position);
                if (distanciaEntrePortais < 0.5f) return;
            }

            spawn.GetComponent<Portal>().portalAtivo = true;
            spawn.transform.position = hit.point + (hit.normal * 0.01f);


            if (Mathf.Abs(Vector3.Dot(hit.normal, Vector3.up)) > 0.99f)
            {
                spawn.transform.rotation = Quaternion.LookRotation(hit.normal, Camera.main.transform.up);
            }
            else
            {
                spawn.transform.rotation = Quaternion.LookRotation(hit.normal);
            }
        }
    }
}