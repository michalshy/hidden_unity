using UnityEngine;
using UnityEngine.UI;

public class UIVisibility : MonoBehaviour
{
    [SerializeField] private PlayerVisibility source;
    private Slider slider;
    void Start()
    {
        slider = GetComponent<Slider>();
        slider.maxValue = 1.0f;
    }

    void Update()
    {
        slider.value = source.Value;
    }
}
