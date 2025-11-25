using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UIAnimations : MonoBehaviour
{
    [SerializeField] private GameObject currentObject;
    [SerializeField] private Vector3 startPos;
    [SerializeField] private RectTransform currentTransform;
    [SerializeField] private Vector2 size;

    [SerializeField] private AudioClip buttonPress;
    
    public void SizeUP(GameObject UIOBJ)
    {
        StartCoroutine(SizeUp(UIOBJ));
    }
    public void SizeDOWN(GameObject UIOBJ)
    {
        StopAllCoroutines();
        currentTransform.localPosition = startPos;
        if(size != new Vector2(0,0)) currentTransform.localScale = size;
    }
    private IEnumerator SizeUp(GameObject UIOBJ)
    {
        currentTransform = UIOBJ.GetComponent<RectTransform>();
        startPos = currentTransform.localPosition;
        float t = 0;
        while (t < 1)
        {
            yield return null;
            t += Time.deltaTime / 2;
            currentTransform.localPosition = Vector3.Slerp(currentTransform.localPosition, new Vector3(startPos.x, startPos.y + 15), t);
        }
    }
    public void CLICK(GameObject UIOBJ)
    {
        StartCoroutine(Click(UIOBJ));
    }
    private IEnumerator Click(GameObject UIOBJ)
    {
        SFXManager.instance.PlaySFX(buttonPress);
        currentTransform = UIOBJ.GetComponent<RectTransform>();
        size = currentTransform.localScale;
        float t = 0;
        while (t < 1)
        {
            yield return null;
            t += Time.deltaTime * 10;
            currentTransform.localScale = Vector3.Lerp(size, (size*.90f), t);
        }
        currentTransform.localScale = size;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}
