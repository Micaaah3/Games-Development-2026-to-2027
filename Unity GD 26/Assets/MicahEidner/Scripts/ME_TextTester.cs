using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
[CustomEditor(typeof(KK_TextScirpt))]
public class ME_TextTester : Editor
{
    public override void OnInspectorGUI()
    {
        KK_TextScirpt textScript = (KK_TextScirpt)target;
        if (GUILayout.Button("Clear Text"))
            textScript.ClearText();

        if (GUILayout.Button("Random Position"))
        {
            int x = Random.Range(-255, 255);
            int y = Random.Range(-255, 255);

            textScript.EditPosition(x,y);
        }
        if (GUILayout.Button("Random Size"))
            textScript.ChangeSize(Random.Range(0, 100));
        if (GUILayout.Button("Random Text"))
            textScript.ShowText(RandomString(1,1000));
        if (GUILayout.Button("Random Color")){
            Color randColor = RandomColor();

            textScript.ChangeColor(randColor);
        }
        GUILayout.Space(20);
        if (GUILayout.Button("Randomize All"))
        {
            int x = Random.Range(-255, 255);
            int y = Random.Range(-255, 255);

            textScript.EditPosition(x, y);
            textScript.ChangeSize(Random.Range(0, 100));
            textScript.ShowText(RandomString(1, 1000));
            Color randColor = RandomColor();

            textScript.ChangeColor(randColor);
        }
        base.OnInspectorGUI();
    }

    public Color RandomColor()
    {
        float r  = Random.Range(0, 255);
        float g = Random.Range(0, 255);
        float b = Random.Range(0, 255);
        return new Color(r/255f, g / 255f, b / 255f,1f);
    }

    public string RandomString(int minCharAmount, int maxCharAmount)
    {
        string glyphs = "abcdefghijklmnopqrstuvwxyz0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ!£$%^&*()_+{}[]";
        StringBuilder sb = new StringBuilder();
        int charAmount = Random.Range(minCharAmount, maxCharAmount);
        for (int i = 0; i < charAmount; i++)
        {
            sb.Append(glyphs[Random.Range(0, glyphs.Length)]);
        }

        return sb.ToString();
    }
}
