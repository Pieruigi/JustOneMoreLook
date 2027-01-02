using UnityEngine;

namespace JOML
{
    public interface IAnomalyRandomizer
    {
        bool AllowAnomaly { get; }
        Transform RevealCameraPivot { get; }
        bool CanGenerateAnomaly();
        bool TryGenerateAnomaly();
        bool TryRestoreOriginalState();
        void ClearOriginalState();
    }
}
