using System;
using System.Collections.Generic;
using UnrealEngine;

public class GameplayCueBeam : GameplayCueBase
{
	protected TsBaseCharacter? InstigatorActor;

	protected List<FName>? Sockets;

	protected GameplayCueBeamCommonItem? BeamItem;

	protected override void OnInit()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		string[] array = CueConfig.Socket.Split('#');
		Sockets = new List<FName>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			Sockets.Add(FNameUtil.GetDynamicFName(text).Value);
		}
		EntityHandle? instigator = Instigator;
		object instigatorActor;
		if (instigator == null)
		{
			instigatorActor = null;
		}
		else
		{
			WorldEntity? entity = instigator.Entity;
			instigatorActor = ((entity == null) ? null : ((Entity)entity).CheckGetComponent<CharacterActorComponent>()?.Actor);
		}
		InstigatorActor = (TsBaseCharacter?)instigatorActor;
		ValidateBeamConfig();
	}

	protected override void OnTick(float delta)
	{
		if (BeamItem != null)
		{
			if (ShouldHideBeam())
			{
				BeamItem.GetOwner().SetActorHiddenInGame(true);
				return;
			}
			BeamItem.GetOwner().SetActorHiddenInGame(false);
			BeamItem.Tick(GetBeamPoints(), delta);
		}
	}

	protected override void OnCreate()
	{
		BeamItem = GameplayCueBeamCommonItem.Spawn(GetBeamOwner(), CueConfig.Path);
	}

	protected override void OnDestroy()
	{
		if (BeamItem != null)
		{
			BeamItem.Destroy();
			BeamItem = null;
		}
	}

	public new static bool IsSingleInstance()
	{
		return false;
	}

	protected virtual void ValidateBeamConfig()
	{
		if (Instigator == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)29, "无法获取Buff特效连线创建者", default(ReadOnlySpan<(string, object)>));
		}
		if ((object)InstigatorActor == ActorInternal)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)29, "Buff特效连线两端不能是同一个人", default(ReadOnlySpan<(string, object)>));
		}
	}

	protected virtual bool ShouldHideBeam()
	{
		if (!((AActor)InstigatorActor).bHidden)
		{
			return ((AActor)ActorInternal).bHidden;
		}
		return true;
	}

	protected virtual ABaseCharacter GetBeamOwner()
	{
		return (ABaseCharacter)(object)InstigatorActor;
	}

	protected virtual FVectorDouble[] GetBeamPoints()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return new FVectorDouble[2]
		{
			GetInstigatorPoint(),
			GetActorPoint()
		};
	}

	protected FVectorDouble GetInstigatorPoint()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!(Sockets[0] != FName.op_Implicit((string)null)))
		{
			return ((AActor)InstigatorActor).D_K2_GetActorLocation();
		}
		return ((USceneComponent)((ACharacter)InstigatorActor).Mesh).D_GetSocketLocation(Sockets[0]);
	}

	protected FVectorDouble GetActorPoint()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!(Sockets[1] != FName.op_Implicit((string)null)))
		{
			return ((AActor)ActorInternal).D_K2_GetActorLocation();
		}
		return ((USceneComponent)((ACharacter)ActorInternal).Mesh).D_GetSocketLocation(Sockets[1]);
	}

	protected bool HasExternalInstigator()
	{
		TsBaseCharacter? instigatorActor = InstigatorActor;
		if (instigatorActor != null && ((UnrealObject)instigatorActor).IsValid())
		{
			return (object)InstigatorActor != ActorInternal;
		}
		return false;
	}
}
