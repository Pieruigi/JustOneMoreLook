using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace JOML
{
    [VolumeComponentMenu("Post-processing/Custom/Phase Transition")]
    [SupportedOnRenderPipeline(typeof(HDRenderPipelineAsset))]
    public sealed class PhaseTransitionPostProcess : CustomPostProcessVolumeComponent, IPostProcessComponent
    {
        public BoolParameter enabledEffect = new BoolParameter(false);

        private static readonly int SourceId = Shader.PropertyToID("_InputTexture");
        private static readonly int InterferenceId = Shader.PropertyToID("_Interference");
        private static readonly int EnvelopeId = Shader.PropertyToID("_Envelope");
        private static readonly int NoiseIrregularityId = Shader.PropertyToID("_NoiseIrregularity");

        private Material material;
        private MaterialPropertyBlock properties;

        public override CustomPostProcessInjectionPoint injectionPoint => CustomPostProcessInjectionPoint.AfterPostProcess;
        public override bool visibleInSceneView => false;

        public bool IsActive()
        {
            var effect = TransitionEffect.Active;
            return enabledEffect.value && material != null && effect != null && effect.Intensity > 0f;
        }

        public override void Setup()
        {
            var shader = Resources.Load<Shader>("PhaseTransition");
            if (shader != null)
            {
                material = CoreUtils.CreateEngineMaterial(shader);
                properties = new MaterialPropertyBlock();
            }
        }

        public override void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination)
        {
            var effect = TransitionEffect.Active;
            properties.SetTexture(SourceId, source.rt);
            properties.SetVector(InterferenceId, effect.Interference);
            properties.SetVector(EnvelopeId, effect.Envelope);
            properties.SetFloat(NoiseIrregularityId, effect.NoiseIrregularity);
            HDUtils.DrawFullScreen(cmd, material, destination, properties);
        }

        public override void Cleanup()
        {
            CoreUtils.Destroy(material);
            material = null;
            properties = null;
        }
    }
}
