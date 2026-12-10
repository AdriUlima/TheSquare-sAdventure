using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MiniPXI : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Elapsed = 0;
        Retries = 0;
    }

    private ExperimentManager experimentManager;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private RawImage img;
    [SerializeField] private ToggleGroup[] toggleGroups;
    [SerializeField] private TMP_InputField inputField;
    private string levelName;
    private short playOrder;
    public static double Elapsed;
    public static int Retries;

    void Start()
    {
        experimentManager = ExperimentManager.Instance;
        img.texture = experimentManager.renderCam;
        levelName = ""; //experimentManager.GetCurrentLevelData().Name;
        playOrder = (short)experimentManager.CurrentIndex;
        text.SetText($"Nivel {playOrder + 1} / 8");
        //Debug.Log($"{levelName} => Tiempo: {Elapsed}\t Retries: {Retries}");
    }

    public void OnClick()
    {
        if (toggleGroups.Any(g => !g.AnyTogglesOn())) return; // ||inputField.text.Equals(string.Empty)) 

        experimentManager.SubmitMiniPXI(new LevelResultsData(playOrder, ToggleValue(0), ToggleValue(1), ToggleValue(2), ToggleValue(3), ToggleValue(4), ToggleValue(5), inputField.text, true, 1, Retries, Elapsed));

        short ToggleValue(int i) => (short)toggleGroups[i].GetFirstActiveToggle().transform.GetSiblingIndex();
    }
}