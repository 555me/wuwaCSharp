using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class GamePlayCueEffectNiagara : GameplayCueEffect
{
	protected override void OnSetMagnitude(float value)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		EffectParameterNiagara effectParameterNiagara = new EffectParameterNiagara();
		int num = 1;
		List<(FName, float)> list = new List<(FName, float)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(FName, float)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (FNameUtil.GetDynamicFName("VisualCount").Value, ToRange(value));
		effectParameterNiagara.UserParameterFloat = list;
		EffectSystem.Instance.SetEffectParameterNiagara(EffectViewHandle, effectParameterNiagara);
	}
}
