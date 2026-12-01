using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    void Awake()
    {
        int numberOfInstances = FindObjectsByType<DontDestroy>().Length;

        if (numberOfInstances > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(this);
        }   
    }

    public void DestroyGameObject()
    {
        Destroy(gameObject);
    }
}
