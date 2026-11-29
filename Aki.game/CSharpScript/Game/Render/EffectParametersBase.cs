using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class EffectParametersBase
{
	protected Dictionary<FName, FKuroCurveFloat> FloatCurveMap = new Dictionary<FName, FKuroCurveFloat>();

	protected Dictionary<FName, FKuroCurveLinearColor> LinearColorCurveMap = new Dictionary<FName, FKuroCurveLinearColor>();

	protected Dictionary<FName, FKuroCurveVector> VectorCurveMap = new Dictionary<FName, FKuroCurveVector>();

	protected Dictionary<FName, float> FloatConstMap = new Dictionary<FName, float>();

	protected Dictionary<FName, FLinearColor> LinearColorConstMap = new Dictionary<FName, FLinearColor>();

	protected Dictionary<FName, FVector> VectorConstMap = new Dictionary<FName, FVector>();

	protected bool HasCurveParameters;

	public virtual void CollectFloatCurve(FName name, FKuroCurveFloat value)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		HasCurveParameters = true;
		if (value.bUseCurve)
		{
			FloatCurveMap[name] = value;
		}
		else
		{
			CollectFloatConst(name, value.Constant);
		}
	}

	public virtual void CollectFloatConst(FName name, float value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FloatConstMap[name] = value;
	}

	public virtual void CollectLinearColorCurve(FName name, FKuroCurveLinearColor value)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		HasCurveParameters = true;
		if (value.bUseCurve)
		{
			LinearColorCurveMap[name] = value;
		}
		else
		{
			CollectLinearColorConst(name, value.Constant);
		}
	}

	public virtual void CollectLinearColorConst(FName name, FLinearColor value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		LinearColorConstMap[name] = value;
	}

	public virtual void CollectVectorCurve(FName name, FKuroCurveVector value)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		HasCurveParameters = true;
		if (value.bUseCurve)
		{
			VectorCurveMap[name] = value;
		}
		else
		{
			CollectVectorConst(name, value.Constant);
		}
	}

	public virtual void CollectVectorConst(FName name, FVector value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		VectorConstMap[name] = value;
	}

	public virtual void RemoveFloatCurveOrConst(FName name)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		FloatCurveMap.Remove(name);
		FloatConstMap.Remove(name);
	}

	public virtual void RemoveLinearColorCurveOrConst(FName name)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		LinearColorCurveMap.Remove(name);
		LinearColorConstMap.Remove(name);
	}

	public virtual void RemoveVectorCurveOrConst(FName name)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		VectorCurveMap.Remove(name);
		VectorConstMap.Remove(name);
	}

	public virtual void Apply(UObject? target, float time, bool forceApply)
	{
		if (target != null && (forceApply || HasCurveParameters))
		{
			UMaterialInstanceDynamic val = (UMaterialInstanceDynamic)(object)((target is UMaterialInstanceDynamic) ? target : null);
			if (val != null)
			{
				ApplyMaterial(val, time, forceApply);
			}
		}
	}

	protected void ApplyNiagara(UNiagaraComponent? NiagaraComponent, float Time, bool bForceApply)
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (NiagaraComponent == null)
		{
			return;
		}
		if (bForceApply)
		{
			foreach (KeyValuePair<FName, float> item in FloatConstMap)
			{
				NiagaraComponent.SetNiagaraVariableFloat(((object)item.Key/*cast due to constrained. prefix*/).ToString(), item.Value);
			}
			foreach (KeyValuePair<FName, FLinearColor> item2 in LinearColorConstMap)
			{
				string? text = ((object)item2.Key/*cast due to constrained. prefix*/).ToString();
				FLinearColor value = item2.Value;
				NiagaraComponent.SetNiagaraVariableLinearColor(text, ref value);
			}
			foreach (KeyValuePair<FName, FVector> item3 in VectorConstMap)
			{
				NiagaraComponent.SetNiagaraVariableVec3(((object)item3.Key/*cast due to constrained. prefix*/).ToString(), item3.Value);
			}
		}
		foreach (KeyValuePair<FName, FKuroCurveFloat> item4 in FloatCurveMap)
		{
			FKuroCurveFloat value2 = item4.Value;
			float value_Float = UKuroCurveLibrary.GetValue_Float(ref value2, Time);
			NiagaraComponent.SetNiagaraVariableFloat(((object)item4.Key/*cast due to constrained. prefix*/).ToString(), value_Float);
		}
		foreach (KeyValuePair<FName, FKuroCurveVector> item5 in VectorCurveMap)
		{
			FKuroCurveVector value3 = item5.Value;
			FVector value_Vector = UKuroCurveLibrary.GetValue_Vector(ref value3, Time);
			NiagaraComponent.SetNiagaraVariableVec3(((object)item5.Key/*cast due to constrained. prefix*/).ToString(), value_Vector);
		}
		foreach (KeyValuePair<FName, FKuroCurveLinearColor> item6 in LinearColorCurveMap)
		{
			FKuroCurveLinearColor value4 = item6.Value;
			FLinearColor value_LinearColor = UKuroCurveLibrary.GetValue_LinearColor(ref value4, Time);
			NiagaraComponent.SetNiagaraVariableLinearColor(((object)item6.Key/*cast due to constrained. prefix*/).ToString(), ref value_LinearColor);
		}
	}

	protected void ApplyMaterial(UMaterialInstanceDynamic? MaterialInstanceDynamic, float Time, bool bForceApply)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (MaterialInstanceDynamic == null)
		{
			return;
		}
		if (bForceApply)
		{
			foreach (KeyValuePair<FName, float> item in FloatConstMap)
			{
				MaterialInstanceDynamic.SetScalarParameterValue(item.Key, item.Value);
			}
			foreach (KeyValuePair<FName, FVector> item2 in VectorConstMap)
			{
				FVector value = item2.Value;
				MaterialInstanceDynamic.SetVectorParameterValue(item2.Key, new FLinearColor(value.X, value.Y, value.Z, 1f));
			}
			foreach (KeyValuePair<FName, FLinearColor> item3 in LinearColorConstMap)
			{
				MaterialInstanceDynamic.SetVectorParameterValue(item3.Key, item3.Value);
			}
		}
		foreach (KeyValuePair<FName, FKuroCurveFloat> item4 in FloatCurveMap)
		{
			FKuroCurveFloat value2 = item4.Value;
			float value_Float = UKuroCurveLibrary.GetValue_Float(ref value2, Time);
			MaterialInstanceDynamic.SetScalarParameterValue(item4.Key, value_Float);
		}
		foreach (KeyValuePair<FName, FKuroCurveVector> item5 in VectorCurveMap)
		{
			FKuroCurveVector value3 = item5.Value;
			FVector value_Vector = UKuroCurveLibrary.GetValue_Vector(ref value3, Time);
			MaterialInstanceDynamic.SetVectorParameterValue(item5.Key, new FLinearColor(value_Vector.X, value_Vector.Y, value_Vector.Z, 1f));
		}
		foreach (KeyValuePair<FName, FKuroCurveLinearColor> item6 in LinearColorCurveMap)
		{
			FKuroCurveLinearColor value4 = item6.Value;
			FLinearColor value_LinearColor = UKuroCurveLibrary.GetValue_LinearColor(ref value4, Time);
			MaterialInstanceDynamic.SetVectorParameterValue(item6.Key, value_LinearColor);
		}
	}
}
