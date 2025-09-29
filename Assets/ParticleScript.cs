using UnityEngine;

public class ParticleScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var cloud = GetComponent<ParticleSystem>();
        cloud.Play();


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
