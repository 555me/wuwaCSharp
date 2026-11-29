using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickTimeAction;

public class IQtaPromptResource
{
	public List<long>? CueIds;

	public EffectScreenPlayData_C? ScreenEffect1;

	public EffectModelPostProcess? ScreenEffect2;

	public string? ScreenEffect2Path;

	public UClass? CameraShake;

	public UKuroForceFeedbackEffect? GamepadShake;

	public string? Audio;
}
