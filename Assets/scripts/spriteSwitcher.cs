using UnityEngine;
using UnityEngine.UI;

public class spriteSwitcher : MonoBehaviour
{
    [SerializeField] private Sprite spriteTrue;
    [SerializeField] private Sprite spriteFalse;

    private Image image;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    public void SetState(bool state)
    {
        if (state)
        {
            image.sprite = spriteTrue;
        }
        else
        {
            image.sprite = spriteFalse;
        }
    }
}
