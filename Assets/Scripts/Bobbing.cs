using UnityEngine;

public class Bobbing : MonoBehaviour
{
    [Header("Bobbing Settings")]
    [SerializeField] private float amplitude = 10f; 
    [SerializeField] private float frequency = 1f; 

    private Vector3 startPos;
    private RectTransform rectTransform;
    private bool isUI;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        isUI = rectTransform != null;

        startPos = isUI ? rectTransform.anchoredPosition : transform.localPosition;
    }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * frequency * Mathf.PI * 2f) * amplitude;

        if (isUI)
        {
            rectTransform.anchoredPosition = startPos + Vector3.up * offset;
        }
        else
        {
            transform.localPosition = startPos + Vector3.up * offset;
        }
    }
}