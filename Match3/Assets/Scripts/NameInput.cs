using TMPro;
using UnityEngine;

public class NameInput : MonoBehaviour
{
    public TMP_InputField input;
    public static string PlayerName = "AAA";

    public string GetName()
    {
        return input.text.ToUpper().Substring(0, Mathf.Min(3, input.text.Length));
    }
}