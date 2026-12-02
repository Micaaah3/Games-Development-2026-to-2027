using UnityEngine;
using TMPro;

public class KK_TextScirpt : MonoBehaviour
{

     TMP_Text displayText;

    public void ShowText(string message)
    {
        displayText.text = message;
    }

    public void EditPosition(float x, float y)
    {
        displayText.rectTransform.anchoredPosition = new Vector2(x, y);
    }

    public void ClearText()
    {
        displayText.text = "";
    }

    public void ChangeSize(int size)
    {
        displayText.fontSize = size;
    }

    public void ChangeColor(Color color)
    {
        displayText.color = color;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        displayText = GetComponent<TMP_Text>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
