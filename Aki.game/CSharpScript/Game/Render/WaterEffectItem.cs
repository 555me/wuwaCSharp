using AkiClient.Game.Aki.Render.RuntimeBP.Effect.WaterInteraction;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class WaterEffectItem
{
	public double SpeedThreshold;

	public TSoftObjectPtr<UEffectModelBase>? EffectDataPath;

	public TSoftObjectPtr<UEffectModelBase>? AudioEffectDataPath;

	public void Init(SWaterEffectItem configData)
	{
		SpeedThreshold = configData.Speed;
		EffectDataPath = configData.EffectDataRef;
		AudioEffectDataPath = configData.AudioEffectDataRef;
	}
}
