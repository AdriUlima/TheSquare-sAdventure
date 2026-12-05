using Adri888;
using UnityEngine;
using static Adri888.Adri888Core;

public class Consentimiento : MonoBehaviour
{
    public void OnClick()
    {
        ((AudioManager)audioManager).SetParameter(ParamEnum.GameState, 0);
        core.NextScene();
    }
}