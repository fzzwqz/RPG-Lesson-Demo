using UnityEngine;
using UnityEngine.UI;

public class UI_MiniHealth : MonoBehaviour
{
    private Slider m_HealthSlider;
    private Entity entity;
    private void Awake()
    {
        m_HealthSlider = GetComponentInChildren<Slider>();
        entity = GetComponentInParent<Entity>();
    }
    private void OnEnable()
    {
        entity.OnFlipped += NoFlip;
    }
    private void OnDisable()
    {
        entity.OnFlipped -= NoFlip;
    }
    private void NoFlip()
    {
        m_HealthSlider.transform.rotation = Quaternion.identity;
    }
}
