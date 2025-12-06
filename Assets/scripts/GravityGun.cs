using UnityEngine;

public class GravityGun : MonoBehaviour
{
    public Transform holdPoint;
    public float distanciaParaPegar = 15f;
    public float speed = 20f;
    public float forca = 15f;
    public LayerMask layerMask;

    private Rigidbody objetoSegurado;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (objetoSegurado == null)
            {
                TryPickupObject();
            }
            else
            {
                DropObject();
            }
        }

        if (Input.GetMouseButtonDown(2) && objetoSegurado != null)
        {
            ThrowObject();
        }
    }

    void FixedUpdate()
    {
        if (objetoSegurado != null)
        {
            MoveObject();
        }
    }

    void TryPickupObject()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, distanciaParaPegar, layerMask))
        {
            if (hit.rigidbody != null)
            {
                objetoSegurado = hit.rigidbody;

                objetoSegurado.useGravity = false;

                objetoSegurado.linearDamping = 10;
                objetoSegurado.constraints = RigidbodyConstraints.FreezeRotation;
            }
        }
    }

    void MoveObject()
    {
        Vector3 direction = holdPoint.position - objetoSegurado.transform.position;
        objetoSegurado.linearVelocity = direction * speed;
    }

    void DropObject()
    {
        objetoSegurado.useGravity = true;
        objetoSegurado.linearDamping = 0;
        objetoSegurado.constraints = RigidbodyConstraints.None;

        objetoSegurado = null;
    }

    void ThrowObject()
    {
        Rigidbody tempRB = objetoSegurado;
        DropObject();

        tempRB.AddForce(transform.forward * forca, ForceMode.Impulse);
    }
}