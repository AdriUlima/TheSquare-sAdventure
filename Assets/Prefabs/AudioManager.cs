using Adri888.Audio;
using FMOD.Studio;
using FMODUnity;

namespace Adri888
{
    public enum BGMEnum
    {
        Menu,
        Game
    }
    public enum SFXEnum
    {
        Moving,
        Undo,
        Reset,
        Win
    }
    public enum ParamEnum
    {
        GameState
    }

    public sealed class AudioManager : CoreAudioManager<BGMEnum, SFXEnum, ParamEnum, EventReference, PARAMETER_ID>
    {
        public override void Initialize()
        {
            throw new System.NotImplementedException();
        }

        public override void StopBGM(bool allowFadeOut = false)
        {
            throw new System.NotImplementedException();
        }
    }
}