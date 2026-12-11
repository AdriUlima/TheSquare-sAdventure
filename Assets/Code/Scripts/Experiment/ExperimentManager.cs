using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using static Adri888.Adri888Core;
using Random = UnityEngine.Random;
//using UnityEngine.AddressableAssets;
//using UnityEngine.ResourceManagement.AsyncOperations;

public class ExperimentManager : MonoBehaviour, IUpdatable
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    public static ExperimentManager Instance { get; private set; }
    public RenderTexture renderCam;
    [SerializeField] private LevelController levelController;
    public int CurrentIndex => levelController.GetCurrentIndex();
    private const string API_URL = "https://bjtluwyzkeqlyzameqpx.supabase.co/rest/v1/";
    private ParticipantData participant;
    public long SessionId { get; private set; }
    public long ParticipantId { get; private set; }
    private List<LevelResultsData> ResultsData = new();
    private int SequenceId = 0;

    void Start() => Instance = this;

    public async Task<long> SubmitConsent(ParticipantData participant, ConsentData consent)
    {
        var payload = new SubmitParticipantConsent
        {
            p_participant = participant,
            p_consent = consent
        };
        string json = JsonUtility.ToJson(payload);

        var request = await API_Post("rpc/submit_participant_consent", json);
        return long.Parse(request.downloadHandler.text, CultureInfo.InvariantCulture);
    }

    public void SetParticipant(string[] values) => participant = new(values[0], values[1], values[2], values[3]);

    public Task SessionReady { get; private set; }
    public Task CreateSessionAsync() => SessionReady ??= CreateSessionInternal();
    private async Task CreateSessionInternal()
    {
        //GetSequence
        SequenceId = Random.Range(0, 5);
        levelController.SetSequence(SequenceId);
    }

    public async void StartExperiment()
    {
        await SessionReady;
        //FireSession = new(FirebaseManager.Uid);
        //CurrentIndex = 0;
        core.NextScene();
    }

    public void TakeScreenshot()
    {
        Camera cam = Camera.main;
        cam.targetTexture = renderCam;
        cam.Render();
        cam.targetTexture = null;
    }

    public void SubmitMiniPXI(LevelResultsData data)
    {
        ResultsData.Add(data);
        if (true) core.PreviousScene();
        //else core.NextScene();
    }

    public async void CompleteExperiment()
    {
        Wrapper<LevelResultsData> data = new()
        {
            items = ResultsData
        };
        string json = JsonUtility.ToJson(data);

        ExportCsv<LevelResultsData>(json);
        //await API_Post("rpc/register_session", json);
    }

    public void ExportCsv<T>(string json)
    {
        Debug.Log(json);
        Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(json);

        List<T> data = wrapper.items;

        if (data == null || data.Count == 0)
        {
            Debug.LogWarning("No hay datos para exportar.");
            return;
        }

        FieldInfo[] fields = typeof(T).GetFields(
            BindingFlags.Public | BindingFlags.Instance
        );

        StringBuilder csv = new();

        // Encabezados
        csv.AppendLine(string.Join(",",
            Array.ConvertAll(fields, f => f.Name)
        ));

        // Filas
        foreach (T item in data)
        {
            string[] values = Array.ConvertAll(fields, field =>
            {
                object value = field.GetValue(item);
                string text = value?.ToString() ?? "";

                return "\"" + text.Replace("\"", "\"\"") + "\"";
            });

            csv.AppendLine(string.Join(",", values));
        }

        string path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            "resultados.csv"
        );

        File.WriteAllText(path, csv.ToString(), Encoding.UTF8);

        Debug.Log("CSV exportado: " + path);
    }

    private async Task<UnityWebRequest> API_Post(string url, string json)
    {
        string key = "sb_publishable_WQhfafhvopbJAgnLTXJ3bQ_pR8N-LxS";

        using UnityWebRequest request = new(API_URL + url, "POST");

        request.uploadHandler = new UploadHandlerRaw(
            Encoding.UTF8.GetBytes(json)
        );
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("apikey", key);
        request.SetRequestHeader("Authorization", $"Bearer {key}");
        request.SetRequestHeader("Content-Type", "application/json");

        await request.SendWebRequest();
        Debug.Log("HTTP: " + request.responseCode);
        Debug.Log("Result: " + request.downloadHandler.text);
        if (request.result != UnityWebRequest.Result.Success) 
            Debug.Log("Error: " + request.error);
        //throw new Exception(request.downloadHandler.text);
        return request;
    }

    public async void QuitExperiment()
    {
        //await FirebaseManager.ParticipantUploaded;
        core.QuitGame();
    }

    private float timer;
    public void OnUpdate() => timer += Time.deltaTime;
    public void PauseSession() => UpdateManager.UnregisterUpdate(this);
    public void UnpauseSession()
    {
        Resume();
        UpdateManager.RegisterUpdate(this);

        void StartNew()
        {
            MiniPXI.Retries = 0;
            timer = 0f;
        }
        void Resume()
        {
            MiniPXI.Retries++;
        }
    }
    public void SubmitSessionLevel()
    {
        PauseSession();
        MiniPXI.Elapsed = timer;
    }
}

/*public class ExperimentManager : MonoBehaviour, IUpdatable
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    //private readonly DateTime EndDate = new(2026, 7, 17, 5, 0, 0, DateTimeKind.Utc);
    public static ExperimentManager Instance { get; private set; }
    public RenderTexture renderCam;
    [SerializeField] private LevelController levelController;
    private FireParticipant participant;
    private FireConfig fireConfig;
    private readonly Random rng = new();
    //private List<LevelData> SessionLevels;
    public int TotalLevels { get; private set; }
    public int CurrentIndex { get; private set; }
    public FireSession FireSession;

    async void Start()
    {
        //if (!IsActive()) EndExperiment();
        await FirebaseManager.InitializeAsync();
        if (FirebaseManager.FireConfig == null) EndExperiment();
        //DontDestroyOnLoad(gameObject);
        if (Instance == null) Instance = this;
        fireConfig = FirebaseManager.FireConfig;

        static void EndExperiment()
        {
            Debug.Log("Experiment ended");
            core.QuitGame();
        }
    }
    //private bool IsActive() => DateTime.UtcNow < EndDate;

    public void SetParticipant(int[] values) => participant = new(values[0], values[1], values[2]);

    public Task SessionReady { get; private set; }
    public Task CreateSessionAsync() => SessionReady ??= CreateSessionInternal();
    private async Task CreateSessionInternal()
    {
        List<string> aux = new();
        FireLevels fireLevels = await FirebaseManager.GetLevels();
        Subfolders.Initialize(fireConfig, fireLevels);
        PickSessionLevels();
        //await LoadLevels();
        levelController.SelectExperimentLevels(aux);
        //TotalLevels = levelController.GetTotalExperimentLevels();
        //CurrentIndex = 0;

        void PickSessionLevels()
        {
            foreach (var sub in Subfolders.All)
            {
                aux.AddRange(PickByAmount(FilterByMargin(sub.Levels), sub.Amount));
            }
            ShuffleLevels();
        }

        List<string> FilterByMargin(Dictionary<string,FireLevel> levels)
        {
            int max = levels.Values.Min(l => l.usageCount) + fireConfig.balanceMargin;

            return levels.Where(l => l.Value.usageCount <= max)
                         .Select(l => l.Key).ToList();
        }

        HashSet<string> PickByAmount(List<string> pool, int amount)
        {
            HashSet<string> selected = new(amount);
            for (int i = 0; i < amount; i++)
            {
                int n = rng.Next(pool.Count);
                selected.Add(pool[n]);
                pool.RemoveAt(n);
            }
            return selected;
        }

        void ShuffleLevels()
        {
            for (int i = aux.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (aux[i], aux[j]) = (aux[j], aux[i]);
            }
        }

        /*async Task LoadLevels()
        {
            for (int i = 0; i < aux.Count; i++)
            {
                LevelData levelData = aux[i];
                AsyncOperationHandle<LevelSO> handle = Addressables.LoadAssetAsync<LevelSO>(levelData.Name);
                LevelSO levelSO = await handle.Task;
                //levelData.Json = jsonAsset.text;
                Addressables.Release(handle);
            }
        }
    }

    public async void StartExperiment()
    {
        await SessionReady;
        FireSession = new(FirebaseManager.Uid);
        //CurrentIndex = 0;
        core.NextScene();
    }

    public void TakeScreenshot()
    {
        Camera cam = Camera.main;
        cam.targetTexture = renderCam;
        cam.Render();
        cam.targetTexture = null;
    }

    public void SubmitMiniPXI()
    {
        if (true) core.PreviousScene();
        else core.NextScene();
    }

    public void CompleteExperiment() => FirebaseManager.UploadParticipantAsync(participant, FireSession);

    public async void QuitExperiment()
    {
        await FirebaseManager.ParticipantUploaded;
        core.QuitGame();
    }

    private float timer;
    public void OnUpdate() => timer += Time.deltaTime;
    public void PauseSession() => UpdateManager.UnregisterUpdate(this);
    public void UnpauseSession()
    {
        Resume();
        UpdateManager.RegisterUpdate(this);

        void StartNew()
        {
            MiniPXI.Retries = 0;
            timer = 0f;
        }
        void Resume()
        {
            MiniPXI.Retries++;
        }
    }
    public void SubmitSessionLevel()
    {
        PauseSession();
        MiniPXI.Elapsed = timer;
    }
}

/*[Serializable]
public class LevelData
{
    public string Name, Json;

    public LevelData(string name)
    {
        Name = name;
    }
}*/

[System.Serializable]
public class ParticipantData
{
    public string gender;
    public string age;
    public string ability;
    public string location;

    public ParticipantData(string gender, string age, string ability, string location)
    {
        this.gender = gender;
        this.age = age;
        this.ability = ability;
        this.location = location;
    }
}

[System.Serializable]
public class ConsentData
{
    public string full_name;
    public string dni;
    public string email;
    public string cellphone;
    public string date;
    public string signature_path;
}

[System.Serializable]
public class SubmitParticipantConsent
{
    public ParticipantData p_participant;
    public ConsentData p_consent;
}

[System.Serializable]
public class LevelData
{

}

[System.Serializable]
public class LevelResultsData
{
    public long session_id;
    public long level_id;
    public short play_order;
    public short maestry;
    public short inmersion;
    public short challenge;
    public short appeal;
    public short enjoyment;
    public short origin_perception;
    public string comment;
    public bool completed;
    public int actual_moves;
    public int retries;
    public double time_seconds;

    public LevelResultsData(short play_order, short maestry, short inmersion, short challenge, short appeal, short enjoyment, short origin_perception, string comment, bool completed, int actual_moves, int retries, double time_seconds)
    {
        session_id = ExperimentManager.Instance.SessionId;
        level_id = ExperimentManager.Instance.ParticipantId;
        this.play_order = play_order;
        this.maestry = maestry;
        this.inmersion = inmersion;
        this.challenge = challenge;
        this.appeal = appeal;
        this.enjoyment = enjoyment;
        this.origin_perception = origin_perception;
        this.comment = comment;
        this.completed = completed;
        this.actual_moves = actual_moves;
        this.retries = retries;
        this.time_seconds = time_seconds;
    }
}

/*[System.Serializable]
public class LevelResultsList
{
    public List<LevelResultsData> p_level_results;
}*/

[Serializable]
public class Wrapper<T>
{
    public List<T> items;
}