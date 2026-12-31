using System.Collections;
using UnityEngine;
using TMPro;

public class DialogManager : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _textGUI;

    [SerializeField]
    private float _textDelay;

    private string _currentText;

    private bool _isShowing;

    public void Show(string text)
    {
        if (_isShowing) return;

        _currentText = text;

        StartCoroutine(ShowingText());
    }

    public void SkipShowText()
    {
        if (!_isShowing) return;

        _textGUI.text = _currentText;

        _isShowing = false;
    }

    private IEnumerator ShowingText()
    {
        _isShowing = true;

        string text = "";
        for (int i = 0; i < _currentText.Length; i++)
        {
            if (!_isShowing) yield return null;

            text += _currentText[i];

            _textGUI.text = text;
            
            yield return new WaitForSeconds(_textDelay);
        }

        _isShowing = false;
    }
}
