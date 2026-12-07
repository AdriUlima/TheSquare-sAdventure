using Adri888;
using System;
using UnityEngine;

public enum ScenesEnum : int
{
    Consentimiento = 1,
    Gameplay = 4,
    MiniPXI = 6,
    PXI
}

public sealed class Core : Core8<ScenesEnum>
{
    //[OdinSerialize, RequiredChild] private readonly GameObject gameplayOnly;
    //public static void SetSelectedGO(GameObject go) => EventSystem.current.SetSelectedGameObject(go);

    //[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private void ResetStatics()
    {
        isLoading = false;
    }
    public bool isLoading { get; private set; }

    public void Win()
    {
        ExperimentManager.Instance.SubmitSessionLevel();
        isLoading = true;
        NextScene();
    }

    public void Validate(Action onValidated, params (Func<bool> cond, string log, Action<string> debug)[] rules)
    {
        foreach (var (cond, log, debug) in rules)
        {
            if (cond())
            {
                debug(log);
                return;
            }
        }
        onValidated();
    }

    public override int GetLevelSelector() => (int)ScenesEnum.Consentimiento;

    public override bool IsGameplay() => CurrentSceneIndex == (int)ScenesEnum.Gameplay;
}