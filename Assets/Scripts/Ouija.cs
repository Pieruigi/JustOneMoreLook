using DG.Tweening;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using UnityEngine;

namespace JOML
{
    public class Ouija : MonoBehaviour, IAnomalyRandomizer
    {
        [System.Serializable]
        class Sentence
        {
            [SerializeField]
            public Transform[] symbols;
        }


        [SerializeField]
        GameObject planchette;

        [SerializeField]
        List<Sentence> sentences;

        [SerializeField] private bool allowAnomaly = true;
        [SerializeField] private Transform revealCameraPivot;

        private Sentence originalSentence;

        int sentenceIndex = -1;

        Sentence currentSentence;

        int nextSymbolIndex = -1;

        float moveSpeed = .3f;

        Vector3 initialPosition;
        private readonly object tweenId = new object();

#if UNITY_EDITOR
        [Header("Debug - Editor Only")]
        [SerializeField]
        int ___sentenceIndex = -1;
#endif

        public bool AllowAnomaly => allowAnomaly;
        public Transform RevealCameraPivot => revealCameraPivot;

        private bool CanChangeSentence => AllowAnomaly && isActiveAndEnabled && planchette != null
            && originalSentence == null && IsPlayable(currentSentence);

        public bool CanGenerateAnomaly()
        {
            return CanChangeSentence && GetPlayableSentenceIndices(currentSentence).Any();
        }

        public bool TryGenerateAnomaly()
        {
            if (!CanChangeSentence)
                return false;

            var alternatives = GetPlayableSentenceIndices(currentSentence).ToArray();
            if (alternatives.Length == 0)
                return false;

            int alternative = alternatives[Random.Range(0, alternatives.Length)];
            originalSentence = currentSentence;
            StopPlayback();
            PlaySentence(alternative);
            return true;
        }

        public bool TryRestoreOriginalState()
        {
            if (!isActiveAndEnabled || planchette == null || !IsPlayable(originalSentence) || sentences == null)
                return false;

            int index = sentences.IndexOf(originalSentence);
            if (index < 0)
                return false;

            StopPlayback();
            PlaySentence(index);
            return true;
        }

        public void ClearOriginalState()
        {
            originalSentence = null;
        }

        private IEnumerable<int> GetPlayableSentenceIndices(Sentence excluded = null)
        {
            if (sentences == null)
                yield break;

            for (int i = 0; i < sentences.Count; i++)
            {
                var sentence = sentences[i];
                if (IsPlayable(sentence) && (excluded == null || !HasSameSymbols(sentence, excluded)))
                    yield return i;
            }
        }

        private static bool IsPlayable(Sentence sentence)
        {
            return sentence?.symbols != null && sentence.symbols.Length > 0 && sentence.symbols.All(symbol => symbol != null);
        }

        private static bool HasSameSymbols(Sentence first, Sentence second)
        {
            if (first.symbols.Length != second.symbols.Length)
                return false;

            for (int i = 0; i < first.symbols.Length; i++)
            {
                var firstSymbol = first.symbols[i];
                var secondSymbol = second.symbols[i];
                if (firstSymbol != secondSymbol && !firstSymbol.position.Equals(secondSymbol.position))
                    return false;
            }

            return true;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if (sentenceIndex < 0) return;


        }

        private void OnEnable()
        {
            if (planchette == null)
                return;

            initialPosition = planchette.transform.position;

            var available = GetPlayableSentenceIndices().ToArray();
            if (available.Length == 0)
                return;

            int selected = available[Random.Range(0, available.Length)];

#if UNITY_EDITOR
            if (available.Contains(___sentenceIndex))
                selected = ___sentenceIndex;
#endif

            PlaySentence(selected);
        }

        private void PlaySentence(int index)
        {
            sentenceIndex = index;
            currentSentence = sentences[sentenceIndex];
            nextSymbolIndex = 0;

            StartCoroutine(MoveToNextSymbol(0));
        }

        private void OnDisable()
        {
            StopPlayback();
        }

        private void StopPlayback()
        {
            StopAllCoroutines();
            DOTween.Kill(tweenId, complete: false);
        }

        void MoveCrazy(int step)
        {
            if(step == 0)
            {
                nextSymbolIndex = 0;
                StartCoroutine(MoveToNextSymbol(1f));
            }
            else
            {
                var r = Random.insideUnitCircle * Random.Range(.05f, 0.1f);
                var nextPosition = initialPosition + new Vector3(r.x, 0f, r.y);
                var time = Vector3.Distance(planchette.transform.position, nextPosition);
                planchette.transform.DOMove(nextPosition, time).SetId(tweenId).SetEase(Ease.OutElastic).OnComplete(() =>
                {
                    MoveCrazy(step-1);
                });
                planchette.transform.DORotate(Vector3.up * Random.Range(-180f, 180f), time * 0.9f).SetId(tweenId).SetEase(Ease.OutElastic);
            }
            
        }

        IEnumerator MoveToNextSymbol(float delay)
        {
            yield return new WaitForSeconds(delay);

            if (nextSymbolIndex == currentSentence.symbols.Length) // Restart
            {
                MoveCrazy(30);
            }
            else //if (currentSentence.symbols[nextSymbolIndex] != null) // Not blank space
            {
                float minTime = .25f;
                float maxTime = .50f;

                // Check if it's the same symbol (for example the 'o' in blood)
                bool repeatLast = false;
                if(nextSymbolIndex > 0 && currentSentence.symbols[nextSymbolIndex-1] == currentSentence.symbols[nextSymbolIndex])
                    repeatLast = true;

                var nextPosition = currentSentence.symbols[nextSymbolIndex].position;

                if (!repeatLast)
                {
                    var time = Vector3.Distance(planchette.transform.position, nextPosition) / moveSpeed;

                    if (time < 1) time = 1;
                    time = Mathf.Clamp(time, minTime, maxTime);
                    //time = 1f;

                    planchette.transform.DOMove(nextPosition, time).SetId(tweenId)/*.SetEase(Ease.InOutQuad)*/.OnComplete(() =>
                    {
                        planchette.transform.position = nextPosition;
                        nextSymbolIndex++;

                        StartCoroutine(MoveToNextSymbol(.5f));
                    });
                    planchette.transform.DORotate(new Vector3(0, Random.Range(-180f, 180f), 0), time * 0.8f).SetId(tweenId);//.SetEase(Ease.InOutQuad);
                }
                else
                {
                    var r = Random.insideUnitCircle * 0.05f;
                    var bouncePos = nextPosition + new Vector3(r.x, 0, r.y);
                    var time = r.magnitude / moveSpeed;
                    time = Mathf.Clamp(time, minTime, maxTime);
                    //time = 1f;
                    planchette.transform.DOMove(bouncePos, time).SetId(tweenId)/*.SetEase(Ease.InOutQuad)*/.OnComplete(() =>
                    {
                        planchette.transform.position = bouncePos;

                        time = Vector3.Distance(bouncePos, nextPosition) / moveSpeed;
                        time = Mathf.Clamp(time, minTime, maxTime);
                        //time = 1f;

                        planchette.transform.DOMove(nextPosition, time).SetId(tweenId)/*.SetEase(Ease.InOutQuad)*/.OnComplete(() =>
                        {
                            planchette.transform.position = nextPosition;
                            nextSymbolIndex++;

                            StartCoroutine(MoveToNextSymbol(.5f));
                        });

                    });
                }
                
            }
            //else // Blank space
            //{
               
            //}
        }
    }
}
