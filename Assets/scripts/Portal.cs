using UnityEngine;

public class Portal : MonoBehaviour
{
    public GameObject outroPortal;
    public bool portalAtivo;

    void teleportarPlayer(Collider objeto)
    {

        CharacterController controlador = objeto.GetComponent<CharacterController>();

        if (controlador != null)
        {
            controlador.enabled = false;

            // Inverto a direção do player ao entrar no portal
            Vector3 direcaoDoPlayer = objeto.transform.forward;
            Vector3 direcaoLocal = transform.InverseTransformDirection(direcaoDoPlayer);

            direcaoLocal = Quaternion.Euler(0, 180, 0) * direcaoLocal;
            Vector3 novaDirecaoDoPlayer = outroPortal.transform.TransformDirection(direcaoLocal);

            Quaternion targetRotation;

            /*
                    Aqui faço o produto escalar para corrigir o bug do personagem sair do portal deitado,
                    se ele estiver olhando totalmente para cima corrijo a direção para o topo do portal de saida
                */
            if (Mathf.Abs(Vector3.Dot(novaDirecaoDoPlayer.normalized, Vector3.up)) > 0.9f)
                targetRotation = Quaternion.LookRotation(novaDirecaoDoPlayer, outroPortal.transform.up);
            else
                targetRotation = Quaternion.LookRotation(novaDirecaoDoPlayer, Vector3.up);

            objeto.transform.rotation = targetRotation;
            objeto.transform.rotation = Quaternion.Euler(0, objeto.transform.rotation.eulerAngles.y, 0);
            objeto.transform.position = outroPortal.transform.position + outroPortal.transform.forward * 1.5f;

            controlador.enabled = true;
        }
    }

    void OnTriggerEnter(Collider objeto)
    {
        if (!portalAtivo || !outroPortal.GetComponent<Portal>().portalAtivo) return;

        if (objeto.CompareTag("Player"))
        {
            teleportarPlayer(objeto);
        }

        else if (objeto.gameObject.layer == LayerMask.NameToLayer("Iter"))
        {
            Rigidbody corpo = objeto.GetComponent<Rigidbody>();

            // Se o produto escalar for maior que 0 o objeto se move para a mesma direção
            // em que o portal esta virado (pra evitar o bug de sair se teleportando variás vezess)
            float produto = Vector3.Dot(transform.forward, corpo.linearVelocity);

            // Só para evitar do objeto estar quase parando
            if (produto < 0.1f)
            {
                TeleportObject(corpo, objeto);
            }
        }
    }

    void TeleportObject(Rigidbody rb, Collider col)
    {
        Vector3 posicaoLocal = transform.InverseTransformPoint(rb.transform.position);
        posicaoLocal = Quaternion.Euler(0, 180, 0) * posicaoLocal;

        //Raio do objeto
        float objectSize = col.bounds.extents.z;

        //Maior face do objeto

        float maiorLado = Mathf.Max(col.bounds.extents.x, col.bounds.extents.y, col.bounds.extents.z);
        Vector3 gapDeSaida = outroPortal.transform.forward * (maiorLado + 0.2f);

        rb.transform.position = outroPortal.transform.TransformPoint(posicaoLocal) + gapDeSaida;

        Vector3 velocidadeLocal = transform.InverseTransformDirection(rb.linearVelocity);
        velocidadeLocal = Quaternion.Euler(0, 180, 0) * velocidadeLocal;

        rb.linearVelocity = outroPortal.transform.TransformDirection(velocidadeLocal);

    }
}