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

    public sealed class AudioManager : AudioManager8<BGMEnum, SFXEnum, ParamEnum, EventReference, PARAMETER_ID>
    {

    }
}