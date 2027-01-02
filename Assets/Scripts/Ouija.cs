using DG.Tweening;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using UnityEngine;

namespace JOML
{
    public class Ouija : MonoBehaviour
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
            initialPosition = planchette.transform.position;

            // Choose index
            sentenceIndex = Random.Range(0, sentences.Count);

#if UNITY_EDITOR
            if(___sentenceIndex >= 0)
                sentenceIndex = ___sentenceIndex;
#endif

            currentSentence = sentences[sentenceIndex];
            nextSymbolIndex = 0;

            StartCoroutine(MoveToNextSymbol(0));
        }

        private void OnDisable()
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