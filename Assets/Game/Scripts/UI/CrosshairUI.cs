using UnityEngine;
using UnityEngine.UI;

public class CrosshairUI : MonoBehaviour
{
    [SerializeField]
    private Color _normalColor = Color.white;

    [SerializeField]
    private Color _highLightColor = Color.white;

    [SerializeField]
    private Image _crosshairImage;


    private void Awake()
    {
        SetHighlight(false);
    }


    public void SetHighlight(bool value)
    {
        if(value == true)
        {
            _crosshairImage.color = _highLightColor;
        }
        else
        {
            _crosshairImage.color= _normalColor;
        }
    }
}
