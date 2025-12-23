using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FaceExpressions : MonoBehaviour
{
    [SerializeField] new private SkinnedMeshRenderer renderer;
    [SerializeField] private Texture2D baseFace;
    [SerializeField] private Texture2D baseFaceEmission;
    [SerializeField] private Texture2D blinkTexture;
    [SerializeField] private Texture2D blinkTextureEmission;
    Material faceMat;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IEnumerator Start()
    {
        if (!renderer) renderer = GetComponentInChildren<SkinnedMeshRenderer>();

        List<Material> materials = new List<Material> (renderer.materials);
        faceMat = materials.Find(x => x.name.Contains("Face"));

        //blinking
        while (true)
        {
            float time = Random.Range(1, 6);
            yield return new WaitForSeconds (time);
            faceMat.SetTexture("_BaseMap", blinkTexture);
            faceMat.SetTexture("_EmissionMap", blinkTextureEmission);
            yield return new WaitForSeconds(.1f);
            faceMat.SetTexture("_BaseMap", baseFace);
            faceMat.SetTexture("_EmissionMap", baseFaceEmission);
        }
    }
}
