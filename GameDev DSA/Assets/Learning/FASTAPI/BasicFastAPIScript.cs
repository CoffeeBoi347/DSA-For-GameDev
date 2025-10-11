using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class BasicFastAPIScript : MonoBehaviour
{
    public string url;
    public TMP_Text downloadHandlerText;

    private void Start()
    {
        StartCoroutine(SendRequest());
    }

    private IEnumerator SendRequest()
    {
        UnityWebRequest request = new UnityWebRequest(url, "GET");
        request.downloadHandler = new DownloadHandlerBuffer();

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            downloadHandlerText.text = request.downloadHandler.text;
        }

        else
        {
            downloadHandlerText.text = request.error;
        }
    }
}