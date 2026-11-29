using UnrealEngine;

namespace CSharpScript.Game.Effect;

public static class NiagaraComponentHandleExtension
{
	public static bool IsValid(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self)
	{
		if (self.IsT1)
		{
			return self.AsT1.IsValid();
		}
		if (self.IsT2)
		{
			return ((UnrealObject)self.AsT2).IsValid();
		}
		return false;
	}

	public static bool GetForceSolo(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self)
	{
		if (self.IsT1)
		{
			return self.AsT1.bForceSolo;
		}
		if (self.IsT2)
		{
			return self.AsT2.bForceSolo;
		}
		return false;
	}

	public static void SetForceSolo(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self, bool value)
	{
		if (self.IsT1)
		{
			self.AsT1.bForceSolo = value;
		}
		else if (self.IsT2)
		{
			self.AsT2.SetForceSolo(value);
		}
	}

	public static void SetNiagaraVariableFloat(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self, string inVariableName, float inValue)
	{
		if (self.IsT1)
		{
			self.AsT1.SetNiagaraVariableFloat(inVariableName, inValue);
		}
		else if (self.IsT2)
		{
			self.AsT2.SetNiagaraVariableFloat(inVariableName, inValue);
		}
	}

	public static void SetNiagaraVariableVec3(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self, string inVariableName, in FVector inValue)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			self.AsT1.SetNiagaraVariableVec3(inVariableName, in inValue);
		}
		else if (self.IsT2)
		{
			self.AsT2.SetNiagaraVariableVec3(inVariableName, inValue);
		}
	}

	public static void SetIntParameter(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self, in FName inParameterName, int inParam)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			self.AsT1.SetIntParameter(in inParameterName, inParam);
		}
		else if (self.IsT2)
		{
			((UFXSystemComponent)self.AsT2).SetIntParameter(inParameterName, inParam);
		}
	}

	public static void SetFloatParameter(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self, in FName inParameterName, float inParam)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			self.AsT1.SetFloatParameter(in inParameterName, inParam);
		}
		else if (self.IsT2)
		{
			((UFXSystemComponent)self.AsT2).SetFloatParameter(inParameterName, inParam);
		}
	}

	public static void SetColorParameter(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self, in FName inParameterName, in FLinearColor inParam)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			self.AsT1.SetColorParameter(in inParameterName, in inParam);
		}
		else if (self.IsT2)
		{
			((UFXSystemComponent)self.AsT2).SetColorParameter(inParameterName, inParam);
		}
	}

	public static void SetVectorParameter(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self, in FName inParameterName, in FVector inParam)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			self.AsT1.SetVectorParameter(in inParameterName, in inParam);
		}
		else if (self.IsT2)
		{
			((UFXSystemComponent)self.AsT2).SetVectorParameter(inParameterName, inParam);
		}
	}

	public static void SetCastShadow(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self, bool castShadow)
	{
		if (self.IsT1)
		{
			self.AsT1.SetCastShadow(castShadow);
		}
		else if (self.IsT2)
		{
			((UPrimitiveComponent)self.AsT2).SetCastShadow(castShadow);
		}
	}

	public static void SetKuroNiagaraEmitterFloatParam(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self, string inEmitterName, string inVariableName, float value)
	{
		if (self.IsT1)
		{
			self.AsT1.SetKuroNiagaraEmitterFloatParam(inEmitterName, inVariableName, value);
		}
		else if (self.IsT2)
		{
			self.AsT2.SetKuroNiagaraEmitterFloatParam(inEmitterName, inVariableName, value);
		}
	}

	public static void SetKuroNiagaraEmitterVectorParam(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self, string inEmitterName, string inVariableName, in FVector4 value)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			self.AsT1.SetKuroNiagaraEmitterVectorParam(inEmitterName, inVariableName, in value);
		}
		else if (self.IsT2)
		{
			self.AsT2.SetKuroNiagaraEmitterVectorParam(inEmitterName, inVariableName, value);
		}
	}

	public static void SetNiagaraVariableLinearColor(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self, string variableName, in FLinearColor value)
	{
		if (self.IsT1)
		{
			self.AsT1.SetNiagaraVariableLinearColor(variableName, in value);
		}
		else if (self.IsT2)
		{
			self.AsT2.SetNiagaraVariableLinearColor(variableName, ref value);
		}
	}

	public static void SetVariableTypedObject(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self, in FName inVariableName, UClassStackOnlyPtr typeClass, UObject? inObject)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (self.IsT1)
		{
			self.AsT1.SetVariableTypedObject(in inVariableName, typeClass, inObject);
		}
		else if (self.IsT2)
		{
			self.AsT2.SetVariableTypedObject(inVariableName, typeClass, inObject);
		}
	}

	public static void SetKuroNiagaraEmitterCustomTexture(this OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> self, string inEmitterName, string inVariableName, UTexture inTexture)
	{
		if (self.IsT1)
		{
			self.AsT1.SetKuroNiagaraEmitterCustomTexture(inEmitterName, inVariableName, inTexture);
		}
		else if (self.IsT2)
		{
			self.AsT2.SetKuroNiagaraEmitterCustomTexture(inEmitterName, inVariableName, inTexture);
		}
	}
}
