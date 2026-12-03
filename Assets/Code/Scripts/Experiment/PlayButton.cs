using UnityEngine;
using static Adri888.Adri888Core;

public class PlayButton : MonoBehaviour
{
    private bool isLoading;

    public void OnClick() => core.NextScene();
    public void OnClose()
    {
        if (isLoading) return;
        isLoading = true;
        ExperimentManager.Instance.QuitExperiment();
    }
}