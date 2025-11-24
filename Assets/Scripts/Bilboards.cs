using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class Bilboards : MonoBehaviour
{

    private const string webImage1 = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/15/Cat_August_2010-4.jpg/2560px-Cat_August_2010-4.jpg";


    void Start()
    {
        
    }

    public IEnumerator DownloadImage(Action<Texture2D> callback)
    {

        UnityWebRequest request = UnityWebRequestTexture.GetTexture(webImage1);
        yield return request.SendWebRequest();
        callback(DownloadHandlerTexture.GetContent(request));

    }
}
