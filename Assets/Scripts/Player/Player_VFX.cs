using System.Collections;
using UnityEngine;

public class Player_VFX : Entity_VFX
{
    [SerializeField] private GameObject fadeVFX;
    [Range(.01f,.2f)] private float imageEchoInterval=.05f;
    private Coroutine coroutine;

    public void CreateEffectOf(GameObject effect,Transform target)
    {
        Instantiate(effect,target.position,Quaternion.identity);
    }
    public void CreateFade(float duration)
    {if(coroutine!=null)
            StopCoroutine(coroutine);
       coroutine= StartCoroutine(EchoCo(duration));
    
    }
    private   IEnumerator EchoCo(float duration)
    {
        float time = 0f;
        while (time < duration)
        {
            CreateImageEcho();
            yield return new WaitForSeconds(imageEchoInterval);
            time += imageEchoInterval;
        }
    }
    private void CreateImageEcho()
    {
        GameObject imageEcho=Instantiate(fadeVFX,transform.position,transform.rotation);
        imageEcho.GetComponentInChildren<SpriteRenderer>().sprite = sr.sprite;
    }
}
