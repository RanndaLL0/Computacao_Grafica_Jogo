using UnityEngine;
using UnityEngine.SceneManagement;

public class IterResetScene: MonoBehaviour
{

    public string groundDead;


    private void OnTriggerEnter(Collider outro)
    {
        ChecaReseta(outro.gameObject);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        ChecaReseta(hit.gameObject);
    }

    void ChecaReseta(GameObject obj)
    {
        int indexDead = LayerMask.NameToLayer(groundDead);

        if (obj.layer == indexDead)
        {
            RestartLevel();
        }
    }

    void RestartLevel()
    {
        Time.timeScale = 1f;
        string cena = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(cena);
    }
}