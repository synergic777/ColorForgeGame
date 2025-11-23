using UnityEngine;

public class CheatCode : MonoBehaviour
{
    public string[] konomiCode = new string[] { "up", "up", "down", "down", "left", "right", "left", "right", "b", "a" };
    private int index = 0;

    public EnemySpawner enemySpawner; // referencja do skryptu spawnera

    void Update()
    {
        foreach(KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
        {
            if(Input.GetKeyDown(key))
            {
                string keyName = key.ToString().ToLower();

                if(keyName == konomiCode[index])
                {
                    index++;

                    if(index >= konomiCode.Length)
                    {
                        ActivateCheat();
                        index = 0;
                    }
                }
                else
                {
                    index = 0; // reset jeśli wpisano źle
                }
            }
        }
    }

    void ActivateCheat()
    {
        if(enemySpawner != null)
        {
            enemySpawner.enabled = false; // wyłącza spawner
            Debug.Log("KONOMI CODE ACTIVATED! EnemySpawner disabled.");
        }
    }
}
