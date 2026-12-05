using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class EffectNiagaraParameters : EffectParametersBase
{
	public EffectNiagaraParameters(Dictionary<FName, FKuroCurveFloat>? floats = null, Dictionary<FName, FKuroCurveVector>? vectors = null, Dictionary<FName, FKuroCurveLinearColor>? colors = null)
	{
		if (floats != null)
		{
			FloatCurveMap = floats;
		}
		if (vectors != null)
		{
			VectorCurveMap = vectors;
		}
		if (colors != null)
		{
			LinearColorCurveMap = colors;
		}
		if (floats != null || vectors != null || colors != null)
		{
			HasCurveParameters = true;
		}
	}
}
