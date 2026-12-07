using System.Collections;
using UnityEngine;

public class DisplayDamage : MonoBehaviour
{
    // The Canvas on the Impact UI object (a Scene object).
    [SerializeField] Canvas impactCanvas;
    [SerializeField] float impactTime = 1.5f;

    void Start()
    {
        if (impactCanvas == null)
        {
            Debug.LogError("Assign the Impact Canvas in the Inspector.", this);
            return;
        }

        impactCanvas.enabled = false;
    }


    public void ShowDamageImpact()
    {
        // First line inside ShowDamageImpact()
        Debug.Log("ShowDamageImpact called");

        if (impactCanvas == null)
        {
            Debug.LogError("Impact Canvas is missing.", this);
            return;
        }

        Debug.Log(
            $"Damage effect called. Canvas active: {impactCanvas.gameObject.activeInHierarchy}"
        );

        StartCoroutine(ShowSplatter());
    }


    // A coroutine can pause partway through: show the image, wait, then hide it.
    IEnumerator ShowSplatter()
    {
        impactCanvas.enabled = true;
        yield return new WaitForSeconds(impactTime);
        impactCanvas.enabled = false;
    }
}
