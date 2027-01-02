using System.Collections.Generic;
using UnityEngine;

namespace JOML
{
    internal static class AnomalyVariants
    {
        internal static bool AreIndependent(IReadOnlyList<GameObject> variants, Transform owner)
        {
            for (int i = 0; i < variants.Count; i++)
            {
                var variant = variants[i];
                if (variant == null || owner.IsChildOf(variant.transform))
                    return false;

                var parent = variant.transform.parent;
                if (parent != null && !parent.gameObject.activeInHierarchy)
                    return false;

                // A reference can point to a sibling branch that has its own randomizers.
                foreach (var behaviour in variant.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (behaviour is IAnomalyRandomizer)
                        return false;
                }

                for (int j = 0; j < i; j++)
                {
                    var other = variants[j].transform;
                    if (variant.transform.IsChildOf(other) || other.IsChildOf(variant.transform))
                        return false;
                }
            }

            return true;
        }
    }
}
