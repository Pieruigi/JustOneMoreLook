using System.Collections.Generic;
using UnityEngine;

namespace JOML
{
    public class AnomalyManager : MonoBehaviour
    {
        [SerializeField, Range(0f, 100f)] private float anomalyChance = 50f;

        public Component LastGeneratedRandomizer { get; private set; }

        public void ClearLastAnomaly()
        {
            if (LastGeneratedRandomizer != null && LastGeneratedRandomizer is IAnomalyRandomizer randomizer)
                randomizer.ClearOriginalState();

            LastGeneratedRandomizer = null;
        }

        public bool TryGenerateAnomaly(GameObject room)
        {
            ClearLastAnomaly();

            float roll = Random.value * 100f;
            if (anomalyChance < 100f && roll >= anomalyChance)
                return false;

            var candidates = new List<IAnomalyRandomizer>();
            if (room != null && room.activeInHierarchy)
            {
                var behaviours = room.GetComponentsInChildren<MonoBehaviour>(true);
                var nonTerminal = new HashSet<Transform>();
                foreach (var behaviour in behaviours)
                {
                    if (!(behaviour is IAnomalyRandomizer))
                        continue;

                    for (var parent = behaviour.transform.parent; parent != null && parent.IsChildOf(room.transform); parent = parent.parent)
                        nonTerminal.Add(parent);
                }

                foreach (var behaviour in behaviours)
                {
                    if (behaviour is IAnomalyRandomizer randomizer && behaviour.isActiveAndEnabled
                        && !nonTerminal.Contains(behaviour.transform) && randomizer.CanGenerateAnomaly())
                    {
                        candidates.Add(randomizer);
                    }
                }
            }

            if (candidates.Count == 0)
            {
                Debug.LogWarning("No eligible anomaly randomizers in the current room.", this);
                return false;
            }

            var selected = candidates[Random.Range(0, candidates.Count)];
            if (!selected.TryGenerateAnomaly())
                return false;

            LastGeneratedRandomizer = (Component)selected;
            return true;
        }
    }
}
