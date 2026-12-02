using Unity.VisualScripting;
using UnityEngine;

public class KK_TestText : MonoBehaviour
{
    KK_TextScirpt theText;
    public GameObject TextCloneTemplate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        theText = FindAnyObjectByType<KK_TextScirpt>();
        
    }

    // Update is called once per frame
    void Update()
    {   
        if (Input.GetKeyDown(KeyCode.Return)){
            GameObject newTextGO = Instantiate(TextCloneTemplate);
            theText = newTextGO.GetComponentInChildren<KK_TextScirpt>();
            
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            theText.ShowText(UnityEngine.Random.Range(0, 10).ToString());
            theText.EditPosition((float)UnityEngine.Random.Range(0, 100), (float)UnityEngine.Random.Range(0, 100));
            theText.ChangeSize(UnityEngine.Random.Range(20, 70));
            theText.ChangeColor(Color.darkSlateBlue);
        }
    }
}
