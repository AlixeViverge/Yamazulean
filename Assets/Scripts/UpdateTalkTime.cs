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
        if (int.TryParse(value, out int talkTime))
        {
            valueTalkTime.text = talkTime + " secondes";

            int mid = talkTime / 2;
            valueMidTalkTime.text = mid + " secondes";
        }
    }
}