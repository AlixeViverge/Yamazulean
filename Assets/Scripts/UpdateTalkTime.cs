using UnityEngine;
using TMPro;

public class UpdateTalkTime : MonoBehaviour
{
    public TMP_InputField talkTimeInput;
    public TMP_Text valueTalkTime;
    public TMP_Text valueMidTalkTime;

    void Start()
    {
        talkTimeInput.onValueChanged.AddListener(UpdateValue);
        UpdateValue(talkTimeInput.text);
    }

    void UpdateValue(string value)
    {
        if (float.TryParse(value, out float talkTime))
        {
            valueTalkTime.text = talkTime + " secondes";

            float mid = talkTime / 2;
            valueMidTalkTime.text = mid + " secondes";
        }
    }
}