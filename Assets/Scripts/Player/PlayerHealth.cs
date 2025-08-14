using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : DamageableObject
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override IEnumerator Die()
    {


        Component[] components = GetComponents<Component>();
        foreach (Component component in components)
        {
            if (component is MonoBehaviour mono && component != this)
            {
                mono.enabled = false;
            }
        }
        Time.timeScale = 0f;
        yield return new WaitForSeconds(2);
        // now can play death effects safely

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
