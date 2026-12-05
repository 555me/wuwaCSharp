using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using UnrealEngine;

public interface IQteResource
{
	ULGUITexturePackerSpriteData? Icon { get; set; }

	EffectScreenPlayData_C? ScreenEffect1 { get; set; }

	EffectModelPostProcess? ScreenEffect2 { get; set; }

	UClass? CameraShake { get; set; }

	UKuroForceFeedbackEffect? GamepadShake { get; set; }

	UCurveFloat? ScaleCurve { get; set; }
}
