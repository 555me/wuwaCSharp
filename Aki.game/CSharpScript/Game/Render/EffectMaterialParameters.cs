using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class EffectMaterialParameters : EffectParametersBase
{
	private bool IsMaterialParameterDirty;

	public EffectMaterialParameters(Dictionary<FName, FKuroCurveFloat>? floats = null, Dictionary<FName, FKuroCurveLinearColor>? colors = null)
	{
		if (floats != null)
		{
			FloatCurveMap = floats;
		}
		if (colors != null)
		{
			LinearColorCurveMap = colors;
		}
		if (floats != null || colors != null)
		{
			HasCurveParameters = true;
		}
	}

	public override void CollectFloatCurve(FName name, FKuroCurveFloat value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.CollectFloatCurve(name, value);
		IsMaterialParameterDirty = true;
	}

	public override void CollectVectorCurve(FName name, FKuroCurveVector value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.CollectVectorCurve(name, value);
		IsMaterialParameterDirty = true;
	}

	public override void CollectLinearColorCurve(FName name, FKuroCurveLinearColor value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.CollectLinearColorCurve(name, value);
		IsMaterialParameterDirty = true;
	}

	public override void CollectFloatConst(FName name, float value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.CollectFloatConst(name, value);
		IsMaterialParameterDirty = true;
	}

	public override void CollectVectorConst(FName name, FVector value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		base.CollectVectorConst(name, value);
		IsMaterialParameterDirty = true;
	}

	public override void CollectLinearColorConst(FName name, FLinearColor value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		base.CollectLinearColorConst(name, value);
		IsMaterialParameterDirty = true;
	}

	public override void RemoveFloatCurveOrConst(FName name)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.RemoveFloatCurveOrConst(name);
		IsMaterialParameterDirty = true;
	}

	public override void RemoveLinearColorCurveOrConst(FName name)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.RemoveLinearColorCurveOrConst(name);
		IsMaterialParameterDirty = true;
	}

	public override void RemoveVectorCurveOrConst(FName name)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.RemoveVectorCurveOrConst(name);
		IsMaterialParameterDirty = true;
	}

	public void Tick(UObject? target, float time)
	{
		Apply(target, time, IsMaterialParameterDirty);
		IsMaterialParameterDirty = false;
	}
}
