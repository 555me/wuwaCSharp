using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using UnrealEngine;

public sealed class SceneInteractionEffectParameterBinding(SceneInteractionActor interactionActor, string referenceActorKey, FName parameterName)
{
	private readonly SceneInteractionActor InteractionActor = interactionActor;

	private readonly string ReferenceActorKey = referenceActorKey;

	private readonly FName ParameterName = parameterName;

	private readonly HashSet<int> AppliedEffectHandles = new HashSet<int>();

	private Func<OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent>, bool>? ApplyParameter;

	private Action<OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent>>? ClearParameter;

	public void StartBinding()
	{
		EventSystem.Instance.AddWithTarget<int>(InteractionActor, EEventName.OnSceneInteractionEffectPlayStarted, OnEffectPlayStarted);
	}

	public bool SetIntParameter(int value)
	{
		ApplyParameter = (OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> handle) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			handle.SetIntParameter(in ParameterName, value);
			return true;
		};
		ClearParameter = null;
		return ApplyToCurrentEffect();
	}

	public bool SetFloatParameter(float value)
	{
		ApplyParameter = (OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> handle) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			handle.SetFloatParameter(in ParameterName, value);
			return true;
		};
		ClearParameter = null;
		return ApplyToCurrentEffect();
	}

	public bool SetVectorParameter(FVector value)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ApplyParameter = (OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> handle) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			handle.SetVectorParameter(in ParameterName, in value);
			return true;
		};
		ClearParameter = null;
		return ApplyToCurrentEffect();
	}

	public bool SetColorParameter(FLinearColor value)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ApplyParameter = (OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> handle) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			handle.SetColorParameter(in ParameterName, in value);
			return true;
		};
		ClearParameter = null;
		return ApplyToCurrentEffect();
	}

	public bool SetObjectParameter(UClassStackOnlyPtr declaredClass, UObject? value)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		UClass objectClass = declaredClass.ToUClass();
		UClass val = objectClass;
		if (val == null || !((UnrealObject)val).IsValid() || (value != null && (!((UnrealObject)value).IsValid() || !((UnrealUObject)value).IsA(declaredClass))))
		{
			return false;
		}
		ApplyParameter = (OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> handle) =>
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			if (!((UnrealObject)objectClass).IsValid() || (value != null && !((UnrealObject)value).IsValid()))
			{
				return false;
			}
			handle.SetVariableTypedObject(in ParameterName, UClass.op_Implicit(objectClass), value);
			return true;
		};
		ClearParameter = (OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> handle) =>
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			if (((UnrealObject)objectClass).IsValid())
			{
				handle.SetVariableTypedObject(in ParameterName, UClass.op_Implicit(objectClass), null);
			}
		};
		return ApplyToCurrentEffect();
	}

	public void ClearBinding(bool clearAppliedParameter = true)
	{
		EventSystem.Instance.RemoveWithTarget<int>(InteractionActor, EEventName.OnSceneInteractionEffectPlayStarted, OnEffectPlayStarted);
		if (clearAppliedParameter)
		{
			ClearAppliedParameters();
		}
		AppliedEffectHandles.Clear();
		ApplyParameter = null;
		ClearParameter = null;
	}

	private bool ApplyToCurrentEffect()
	{
		if (InteractionActor.GetActorByKey(ReferenceActorKey) is BP_EffectActor_C bP_EffectActor_C && ((UnrealObject)bP_EffectActor_C).IsValid())
		{
			return ApplyToEffect(bP_EffectActor_C.EffectComponent);
		}
		return false;
	}

	private void OnEffectPlayStarted(int effectHandle)
	{
		if (InteractionActor.GetActorByKey(ReferenceActorKey) is BP_EffectActor_C bP_EffectActor_C && ((UnrealObject)bP_EffectActor_C).IsValid() && bP_EffectActor_C.EffectComponent == effectHandle)
		{
			ApplyToEffect(effectHandle);
		}
	}

	private bool ApplyToEffect(int effectHandle)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (ApplyParameter == null || !EffectSystem.Instance.IsValid(effectHandle))
		{
			return false;
		}
		OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> niagaraComponent = EffectSystem.Instance.GetNiagaraComponent(effectHandle);
		if (!niagaraComponent.IsValid() || !ApplyParameter(niagaraComponent))
		{
			return false;
		}
		AppliedEffectHandles.RemoveWhere((int id) => !EffectSystem.Instance.IsValid(id));
		AppliedEffectHandles.Add(effectHandle);
		return true;
	}

	private void ClearAppliedParameters()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (ClearParameter == null)
		{
			return;
		}
		foreach (int appliedEffectHandle in AppliedEffectHandles)
		{
			if (EffectSystem.Instance.IsValid(appliedEffectHandle))
			{
				OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> niagaraComponent = EffectSystem.Instance.GetNiagaraComponent(appliedEffectHandle);
				if (niagaraComponent.IsValid())
				{
					ClearParameter(niagaraComponent);
				}
			}
		}
	}
}
