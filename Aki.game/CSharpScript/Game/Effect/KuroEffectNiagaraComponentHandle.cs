using UnrealEngine;

namespace CSharpScript.Game.Effect;

public class KuroEffectNiagaraComponentHandle
{
	private readonly int Id;

	private readonly UNiagaraComponent? NiagaraComponentInternal;

	public UNiagaraComponent? NiagaraComponent => NiagaraComponentInternal;

	public bool bForceSolo
	{
		get
		{
			return UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_GetForceSolo(Id);
		}
		set
		{
			UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetForceSolo(Id, value);
		}
	}

	public KuroEffectNiagaraComponentHandle(int id)
	{
		Id = id;
	}

	public KuroEffectNiagaraComponentHandle(UNiagaraComponent niagaraComponent)
	{
		NiagaraComponentInternal = niagaraComponent;
	}

	public bool IsValid()
	{
		return UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_IsValid(Id);
	}

	public void SetNiagaraVariableFloat(string inVariableName, float inValue)
	{
		UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetNiagaraVariableFloat(Id, inVariableName, inValue);
	}

	public void SetNiagaraVariableVec3(string inVariableName, in FVector inValue)
	{
		UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetNiagaraVariableVec3(Id, inVariableName, ref inValue);
	}

	public void SetIntParameter(in FName parameterName, int param)
	{
		UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetIntParameter(Id, ref parameterName, param);
	}

	public void SetFloatParameter(in FName parameterName, float param)
	{
		UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetFloatParameter(Id, ref parameterName, param);
	}

	public void SetColorParameter(in FName parameterName, in FLinearColor param)
	{
		UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetColorParameter(Id, ref parameterName, ref param);
	}

	public void SetVectorParameter(in FName parameterName, in FVector param)
	{
		UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetVectorParameter(Id, ref parameterName, ref param);
	}

	public void SetCastShadow(bool castShadow)
	{
		UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetCastShadow(Id, castShadow);
	}

	public void SetEnviInteractionComp(UKuroEnviInteractionComponent eIComp)
	{
		UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetEnviInteractionComp(Id, eIComp);
	}

	public void SetKuroNiagaraEmitterFloatParam(string inEmitterName, string inVariableName, float value)
	{
		UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetKuroNiagaraEmitterFloatParam(Id, inEmitterName, inVariableName, value);
	}

	public void SetKuroNiagaraEmitterVectorParam(string inEmitterName, string inVariableName, in FVector4 inVector)
	{
		UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetKuroNiagaraEmitterVectorParam(Id, inEmitterName, inVariableName, ref inVector);
	}

	public void SetNiagaraVariableLinearColor(string variableName, in FLinearColor value)
	{
		UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetNiagaraVariableLinearColor(Id, variableName, ref value);
	}

	public void SetVariableTypedObject(in FName inVariableName, UClassStackOnlyPtr typeClass, UObject? inObject)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetVariableTypedObject(Id, ref inVariableName, typeClass, inObject);
	}

	public void SetKuroNiagaraEmitterCustomTexture(string inEmitterName, string inVariableName, UTexture inTexture)
	{
		UKuroEffectSystemHandleHelperLibrary.NiagaraComponentHandle_SetKuroNiagaraEmitterCustomTexture(Id, inEmitterName, inVariableName, inTexture);
	}
}
