using UnityEngine;

public class PropellerSpinner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private float propellerSpeed = 1500;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, propellerSpeed * Time.deltaTime);
    }
}
