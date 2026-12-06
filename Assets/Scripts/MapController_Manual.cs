using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Unity.ProjectAuditor.Editor;
using UnityEngine;
using UnityEngine.UI;

public class MapController_Manual : MonoBehaviour
{
    public static MapController_Manual Instance { get; set; }

    public GameObject mapParent;
    List<Image> mapImages;

    public Color hightlightColour = Color.yellow;
    public Color dimmedColour = new Color(1f, 1f, 1f, 0.5f);

    public RectTransform playerIconTransform;

    private void Awake()
    {
        if (Instance != null&& Instance!=this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance= this;
        }
        mapImages = mapParent.GetComponentsInChildren<Image>(true).ToList();
    }

    public void HightlightArea(string AreaName)
    {
        foreach (Image area in mapImages)
        {
            area.color=dimmedColour;
        }
        Image currentArea = mapImages.Find(x=>x.name==AreaName);

        if (currentArea != null)
        {
            currentArea.color=hightlightColour;

            playerIconTransform.position = currentArea.GetComponent<RectTransform>().position;

        }
        else
        {
            Debug.LogWarning("Area not found" + AreaName);
        }
    }
}
