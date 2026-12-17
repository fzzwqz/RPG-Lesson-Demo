using UnityEngine;

public class Object_CheckPoint : MonoBehaviour,ISaveable
{
    private Object_CheckPoint[] allCheckpoints;
    private Animator anim;

    private void Awake()
    {

        anim = GetComponentInChildren<Animator>();
        allCheckpoints = FindObjectsByType<Object_CheckPoint>(FindObjectsSortMode.None);
    }
    public void ActivateCheckpoint(bool activate)
    {
        anim.SetBool("isActive", activate);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        foreach (var point in allCheckpoints)
            point.ActivateCheckpoint(false);
        SaveManager.instance.GetGameData().savedCheckpoint =transform.position;
        ActivateCheckpoint(true);
    }

    public void LoadData(GameData data)
    {
        bool active=data.savedCheckpoint== transform.position;
        ActivateCheckpoint(active);
        if(active)
        Player.Instance.TeleportPlayer(transform.position);
    }

    public void SaveData(ref GameData data)
    {

    }
}
