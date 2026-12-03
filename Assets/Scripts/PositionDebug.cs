using UnityEngine;
using TMPro;

public class PositionDebug : MonoBehaviour
{
    [SerializeField] private TMP_Text pozycjaL;
    [SerializeField] private TMP_Text predkosc;
    [SerializeField] private TMP_Text pozycjaR;
    [SerializeField] private PlayerAccelerator playerAccelerator;

    private void Start()
    {
        if (PositionDetector.Instance != null)
        {
            PositionDetector.Instance.OnPositionChanged += UpdateUI;
        }
    }

    private void OnDisable()
    {
        if(PositionDetector.Instance != null)
        {
            PositionDetector.Instance.OnPositionChanged -= UpdateUI;
        }
    }

    private void UpdateUI()
    {
        PositionDetector detector = PositionDetector.Instance;

        pozycjaL.text = playerAccelerator.distanceL.ToString();
        predkosc.text = "prêdkoœæ: " + playerAccelerator.speed.ToString();
        pozycjaR.text = playerAccelerator.distanceR.ToString();

    }
}
