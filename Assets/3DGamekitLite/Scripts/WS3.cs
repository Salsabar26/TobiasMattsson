using UnityEngine;

public class WS3 : MonoBehaviour
{
    
    private int myNumber = 7;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(myNumber);
    }

    // Update is called once per frame
    void Update()
    {
        AddNumberToTotal(12);
    }

    private void AddNumberToTotal(int numberToAdd)
    {
        myNumber += 12;
        Debug.Log(myNumber);
    }
}
