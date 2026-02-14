using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class AzureBlobUploader : MonoBehaviour
{
    [Header("SAS Upload URL (後端產生)")]
    [TextArea]
    public string uploadSasUrl;

    [Header("本地圖片路徑")]
    public string imagePath = "test.png";
    // 範例：
    // StreamingAssets/test.png
    // 或 Application.persistentDataPath + "/test.png"

    public void StartUpload()
    {
        StartCoroutine(UploadImage());
    }

    IEnumerator UploadImage()
    {
        string fullPath = System.IO.Path.Combine(
            Application.streamingAssetsPath,
            imagePath
        );

        if (!System.IO.File.Exists(fullPath))
        {
            Debug.LogError($"找不到圖片檔案：{fullPath}");
            yield break;
        }

        byte[] imageBytes = System.IO.File.ReadAllBytes(fullPath);

        using UnityWebRequest req = UnityWebRequest.Put(uploadSasUrl, imageBytes);

        // ⚠️ 必加，否則 Azure Blob 會拒絕
        req.SetRequestHeader("x-ms-blob-type", "BlockBlob");

        // 建議明確指定 Content-Type
        req.SetRequestHeader("Content-Type", "image/png");
        // 若是 jpg：
        // req.SetRequestHeader("Content-Type", "image/jpeg");

        req.timeout = 30;

        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("✅ Blob 上傳成功");
            Debug.Log($"HTTP Code: {req.responseCode}");
        }
        else
        {
            Debug.LogError("❌ Blob 上傳失敗");
            Debug.LogError($"HTTP Code: {req.responseCode}");
            Debug.LogError(req.error);
            Debug.LogError(req.downloadHandler?.text);
        }
    }
}
