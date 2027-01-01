using UnityEditor;

namespace Sahara.EditorTools
{
    /// While somebody plays in the editor, Unity must not reload the scripts: the whole game is built at runtime and would be dead afterwards.
    /// Changed scripts are loaded as soon as the game is stopped.
    [InitializeOnLoad]
    static class PlayGuard
    {
        static bool locked;

        static PlayGuard() => EditorApplication.playModeStateChanged += s =>
        {
            if (s == PlayModeStateChange.EnteredPlayMode && !locked) { locked = true; EditorApplication.LockReloadAssemblies(); }
            if (s == PlayModeStateChange.EnteredEditMode && locked) { locked = false; EditorApplication.UnlockReloadAssemblies(); }
        };
    }
}
