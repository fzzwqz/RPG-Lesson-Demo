using System.Collections;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour, ISaveable
{
    public static GameManager instance;
    private Vector3 lastPlayerPositon;

    private string lastScenePlayed;
    private bool dataLoaded;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ContinuePlay()
    {
        ChangeScene(lastScenePlayed, RespawnType.None);
    }
    public void RestartScene()
    {
        SaveManager.instance.SaveGame();

        string sceneName=SceneManager.GetActiveScene().name;
        ChangeScene(sceneName, RespawnType.None);
    }
    public void ChangeScene(string sceneName, RespawnType respwanType)
    {
        SaveManager.instance.SaveGame();
        Time.timeScale = 1;
        StartCoroutine(ChangeSceneCo(sceneName, respwanType));
    }
    private IEnumerator ChangeSceneCo(string sceneName, RespawnType respawnType)
    {
        UI_FadeScreen fadeScreen = FindFadeScreenUI();
        fadeScreen.DoFadeOut();
        yield return fadeScreen.fadeeffectCo;

        SceneManager.LoadScene(sceneName);

        dataLoaded = false;
        yield return null;
        while (dataLoaded==false)
        {
            yield return null;
        }

        fadeScreen = FindFadeScreenUI();
        fadeScreen.DoFadeIn();

        Player player = Player.Instance;

        if (player == null) yield break;

        Vector3 position = GetNewPlayerPosition(respawnType);
        if (position != Vector3.zero)
            Player.Instance.TeleportPlayer(position);

    }
    private UI_FadeScreen FindFadeScreenUI()
    {
        if (UI.instance != null)
            return UI.instance.fadeScreenUI;
        else
            return FindFirstObjectByType<UI_FadeScreen>();
    }
    private Vector3 GetNewPlayerPosition(RespawnType type)
    {
        if (type == RespawnType.None)
        {
            var data = SaveManager.instance.GetGameData();
            var checkpoints = FindObjectsByType<Object_CheckPoint>(FindObjectsSortMode.None);
            var unlockedCheckpoints = checkpoints.Where(cp => data.unlockedCheckpoints.TryGetValue(cp.GetCheckpointId(), out bool unlocked) && unlocked).
                Select(cp => cp.GetPosition()).
                ToList();
            var enterWaypoints = FindObjectsByType<Object_Waypoint>(FindObjectsSortMode.None).
                Where(wp => wp.GetWaypointType() == RespawnType.Enter).
                Select(wp => wp.GetPositionAndSetTriggerFalse()).
                ToList();
            var selectedPositions=unlockedCheckpoints.Concat(enterWaypoints).ToList();

            if(selectedPositions.Count==0)
                return Vector3.zero;
            return selectedPositions.OrderBy(position=>Vector3.Distance(position,lastPlayerPositon)).First();
        }
        return GetWaypointPosition(type);
    }
    private Vector3 GetWaypointPosition(RespawnType type)
    {
        var waypoints = FindObjectsByType<Object_Waypoint>(FindObjectsSortMode.None);

        foreach (var waypoint in waypoints)
        {
            if (waypoint.GetWaypointType() == type)
                return waypoint.GetPositionAndSetTriggerFalse();
            
        }
        return Vector3.zero;
    }

    public void LoadData(GameData data)
    {
        lastScenePlayed = data.lastScenePlayed;
        lastPlayerPositon = data.lastPlayerPos;
        if (string.IsNullOrEmpty(lastScenePlayed))
            lastScenePlayed = "Level_0";

        dataLoaded = true;
    }

    public void SaveData(ref GameData data)
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene == "MainMenu")
            return;
        data.lastPlayerPos=Player.Instance.transform.position;
        data.lastScenePlayed = currentScene;
        dataLoaded = false;
    }
}
