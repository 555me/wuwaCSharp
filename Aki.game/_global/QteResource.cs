using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using UnrealEngine;

public class QteResource : IQteResource
{
	public ULGUITexturePackerSpriteData? Icon { get; set; }

	public EffectScreenPlayData_C? ScreenEffect1 { get; set; }

	public EffectModelPostProcess? ScreenEffect2 { get; set; }

	public UClass? CameraShake { get; set; }

	public UKuroForceFeedbackEffect? GamepadShake { get; set; }

	public UCurveFloat? ScaleCurve { get; set; }
}
