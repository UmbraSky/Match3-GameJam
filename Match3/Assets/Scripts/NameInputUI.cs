using TMPro;
using UnityEngine;

public class NameInputUI : MonoBehaviour
{
    public GameObject panel;
    public TMP_InputField inputField;

    private System.Action<string> onConfirm;

    public void Open(System.Action<string> callback)
    {
        panel.SetActive(true);
        inputField.text = "";
        inputField.ActivateInputField();
        onConfirm = callback;
    }

    public void Confirm()
    {
        string name = inputField.text.ToUpper();

        if (string.IsNullOrEmpty(name))
            name = "AAA";

        name = name.Substring(0, Mathf.Min(3, name.Length));

        panel.SetActive(false);

        onConfirm?.Invoke(name);
    }

    private void Update()
    {
        inputField.text = inputField.text.ToUpper();
    }
}