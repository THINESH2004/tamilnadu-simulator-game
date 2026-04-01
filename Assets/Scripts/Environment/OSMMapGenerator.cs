using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Xml;

public class OSMMapGenerator : MonoBehaviour
{
    [Header("OpenStreetMap Data Configuration")]
    [Tooltip("Longitude & Latitude bounding box [minLon, minLat, maxLon, maxLat]")]
    public float minLon = 80.20f; // E.g., Chennai bounds
    public float minLat = 13.00f;
    public float maxLon = 80.25f;
    public float maxLat = 13.05f;

    [Header("Generation Settings")]
    public float scaleFactor = 1000f; // Multiplier to scale geographic coordinates to Unity meters
    public Material roadMaterial;
    
    // In a real application, you would parse the huge OSM XML and build a custom mesh or instantiate prefabs.
    public void StartOsmDownload()
    {
        StartCoroutine(DownloadOsmData());
    }

    private IEnumerator DownloadOsmData()
    {
        string overpassQuery = 
            "[out:xml];" +
            $"way({minLat},{minLon},{maxLat},{maxLon})[highway];" +
            "out geom;";
        
        string encodedQuery = System.Uri.EscapeDataString(overpassQuery);
        string url = "https://overpass-api.de/api/interpreter?data=" + encodedQuery;

        Debug.Log("Downloading Chennai Road Data via OpenStreetMap...");

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error downloading map data: " + request.error);
            }
            else
            {
                Debug.Log("<color=green>Map Data Downloaded Successfully!</color> Parsing XML...");
                ParseOsmXml(request.downloadHandler.text);
            }
        }
    }

    private void ParseOsmXml(string xmlData)
    {
        XmlDocument doc = new XmlDocument();
        doc.LoadXml(xmlData);

        var ways = doc.GetElementsByTagName("way");
        Debug.Log($"Found {ways.Count} roads to generate in Unity.");

        // NOTE: This is a placeholder for actual mesh generation
        // To build full roads matching Euro Truck Simulator quality,
        // you would use a tool like EasyRoads3D or a custom Spline mesh generator
        // hooked up to these nodes.
        foreach (XmlNode wayNode in ways)
        {
            // For each road, parse the nodes:
            /*
            foreach (XmlNode child in wayNode.ChildNodes)
            {
                if (child.Name == "nd")
                {
                    float lat = float.Parse(child.Attributes["lat"].Value);
                    float lon = float.Parse(child.Attributes["lon"].Value);
                    // Convert to Unity Vector3:
                    // Vector3 position = new Vector3((lon - minLon) * scaleFactor, 0, (lat - minLat) * scaleFactor);
                }
            }
            */
        }
        
        Debug.Log("Parsing complete. In a full pipeline, spline roads would be generated here.");
    }
}
