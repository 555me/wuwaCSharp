using System;
using UnrealEngine;

public class GameplayCueMonsterBeam : GameplayCueBeam
{
	private const float DEFAULT_FALLBACK_FORWARD_OFFSET = 600f;

	private float FallbackForwardOffset = 600f;

	private TsBaseCharacter? TargetActor;

	private string TargetSocketName = string.Empty;

	protected override void OnInit()
	{
		base.OnInit();
		FallbackForwardOffset = ParseParamNumber("FallbackForwardOffset", 600f);
	}

	protected override void OnTick(float delta)
	{
		RefreshTarget();
		base.OnTick(delta);
	}

	protected override void OnCreate()
	{
		RefreshTarget();
		BeamItem = GameplayCueBeamCommonItem.Spawn(GetBeamOwner(), CueConfig.Path, (UNiagaraComponent niagaraComponent) =>
		{
			((UPrimitiveComponent)niagaraComponent).SetRenderInBurst(true);
		});
	}

	protected override void ValidateBeamConfig()
	{
	}

	protected override bool ShouldHideBeam()
	{
		if (!HasTarget())
		{
			return ((AActor)ActorInternal).bHidden;
		}
		if (!((AActor)ActorInternal).bHidden)
		{
			return ((AActor)TargetActor).bHidden;
		}
		return true;
	}

	protected override ABaseCharacter GetBeamOwner()
	{
		if (!HasTarget())
		{
			return ActorInternal;
		}
		return (ABaseCharacter)(object)TargetActor;
	}

	protected override FVectorDouble[] GetBeamPoints()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (!HasTarget())
		{
			return new FVectorDouble[2]
			{
				GetMeshSocketLocation(ActorInternal, Sockets?[0]),
				GetFallbackPoint()
			};
		}
		return new FVectorDouble[2]
		{
			GetMeshSocketLocation(ActorInternal, Sockets?[0]),
			GetTargetPoint()
		};
	}

	private bool HasTarget()
	{
		TsBaseCharacter? targetActor = TargetActor;
		if (targetActor != null && ((UnrealObject)targetActor).IsValid())
		{
			return (object)TargetActor != ActorInternal;
		}
		return false;
	}

	private void RefreshTarget()
	{
		(TsBaseCharacter? Target, string Socket) tuple = ResolveLockOnOrSkillTarget();
		TsBaseCharacter item = tuple.Target;
		string item2 = tuple.Socket;
		TargetActor = item;
		TargetSocketName = item2;
	}

	private (TsBaseCharacter? Target, string Socket) ResolveLockOnOrSkillTarget()
	{
		EntityHandle entityHandle = null;
		string item = string.Empty;
		WorldEntity? entity = EntityHandle.Entity;
		CharacterLockOnComponent characterLockOnComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterLockOnComponent>() : null);
		WorldEntity? entity2 = EntityHandle.Entity;
		CharacterActorComponent characterActorComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterActorComponent>() : null);
		if (characterLockOnComponent != null && characterActorComponent != null && characterActorComponent.IsAutonomousProxy)
		{
			entityHandle = characterLockOnComponent.GetCurrentTarget();
			item = characterLockOnComponent.GetCurrentTargetSocketName();
		}
		if (entityHandle != null)
		{
			WorldEntity? entity3 = entityHandle.Entity;
			if (((entity3 != null) ? new bool?(((ObjectBase)entity3).Valid) : ((bool?)null)) == true)
			{
				goto IL_00b5;
			}
		}
		WorldEntity? entity4 = EntityHandle.Entity;
		CharacterSkillComponent characterSkillComponent = ((entity4 != null) ? ((Entity)entity4).GetComponent<CharacterSkillComponent>() : null);
		if (characterSkillComponent != null)
		{
			entityHandle = characterSkillComponent.SkillTarget;
			item = characterSkillComponent.SkillTargetSocket;
		}
		goto IL_00b5;
		IL_00b5:
		if (entityHandle != null)
		{
			WorldEntity? entity5 = entityHandle.Entity;
			if (((entity5 != null) ? new bool?(((ObjectBase)entity5).Valid) : ((bool?)null)) == true)
			{
				return (Target: ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>()?.Actor, Socket: item);
			}
		}
		return (Target: null, Socket: string.Empty);
	}

	private FVectorDouble GetTargetPoint()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter targetActor = TargetActor;
		USkeletalMeshComponent mesh = ((ACharacter)targetActor).Mesh;
		if (mesh == null)
		{
			return ((AActor)targetActor).D_K2_GetActorLocation();
		}
		Nullable val = ((!string.IsNullOrEmpty(TargetSocketName)) ? FNameUtil.GetDynamicFName(TargetSocketName) : Sockets?[1]);
		if (!val.HasValue || !((USceneComponent)mesh).DoesSocketExist(val.Value))
		{
			val = CharacterNameDefines.Instance.HIT_CASE_NAME;
		}
		return ((USceneComponent)mesh).D_GetSocketLocation(val.Value);
	}

	private FVectorDouble GetFallbackPoint()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((AActor)ActorInternal).D_K2_GetActorLocation();
		FVector actorForwardVector = ((AActor)ActorInternal).GetActorForwardVector();
		float fallbackForwardOffset = FallbackForwardOffset;
		return new FVectorDouble(val.X + (double)(actorForwardVector.X * fallbackForwardOffset), val.Y + (double)(actorForwardVector.Y * fallbackForwardOffset), val.Z + (double)(actorForwardVector.Z * fallbackForwardOffset));
	}

	private static FVectorDouble GetMeshSocketLocation(ABaseCharacter actor, Nullable socket)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent mesh = ((ACharacter)actor).Mesh;
		if (socket.HasValue && mesh != null)
		{
			return ((USceneComponent)mesh).D_GetSocketLocation(socket.Value);
		}
		return ((AActor)actor).D_K2_GetActorLocation();
	}

	private float ParseParamNumber(string key, float defaultValue)
	{
		int parametersLength = CueConfig.ParametersLength;
		string text = key + "=";
		for (int i = 0; i < parametersLength; i++)
		{
			string text2 = CueConfig.Parameters(i);
			if (text2.StartsWith(text))
			{
				if (!float.TryParse(text2.Substring(text.Length), out var result))
				{
					return defaultValue;
				}
				return result;
			}
		}
		return defaultValue;
	}
}
