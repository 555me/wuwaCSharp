using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using UnrealEngine;

public class NpcPawnPassThroughComponent : EntityComponent
{
	[StaticVariableRuleIgnore]
	private static readonly ECollisionChannel[] PASS_THROUGH_CHANNELS = new ECollisionChannel[4]
	{
		(ECollisionChannel)(int)KuroCollisionChannel.Pawn,
		(ECollisionChannel)(int)KuroCollisionChannel.PawnPlayer,
		(ECollisionChannel)(int)KuroCollisionChannel.PawnMonster,
		(ECollisionChannel)(int)KuroCollisionChannel.Vehicle
	};

	private const float MIN_DITHER_ALPHA = 0.3f;

	private BaseCharacterComponent? ActorComp;

	private UCapsuleComponent? Capsule;

	private float ReferenceRadius;

	private readonly HashSet<BaseCharacterComponent> OverlapActorComps = new HashSet<BaseCharacterComponent>();

	private readonly List<ECollisionChannel> DowngradedChannels = new List<ECollisionChannel>();

	private int? DisableHandle;

	private readonly Vector SelfPointA = Vector.Create();

	private readonly Vector SelfPointB = Vector.Create();

	private readonly Vector TmpSeg = Vector.Create();

	private readonly Vector OtherPointA = Vector.Create();

	private readonly Vector OtherPointB = Vector.Create();

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseCharacterComponent>();
		BaseCharacterComponent? actorComp = ActorComp;
		object obj;
		if (actorComp == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter actor = actorComp.Actor;
			obj = ((actor != null) ? ((ACharacter)actor).CapsuleComponent : null);
		}
		UCapsuleComponent val = (UCapsuleComponent)obj;
		if (ActorComp == null || val == null)
		{
			DisableHandle = ((EntityComponent)this).Disable("PawnPassThrough缺少依赖");
			return true;
		}
		Capsule = val;
		ModelComponent? modelComponent = ActorComp.CreatureData.GetModelComponent();
		Nullable val2;
		if (modelComponent == null)
		{
			val2 = null;
		}
		else
		{
			ICollisionChannelConfig collisionChannelConfig = modelComponent.CollisionChannelConfig;
			if (collisionChannelConfig == null)
			{
				val2 = null;
			}
			else
			{
				IOverrideCollisionChannel overrideCollisionChannel = collisionChannelConfig.OverrideCollisionChannel;
				val2 = ((overrideCollisionChannel != null) ? overrideCollisionChannel.CollisionChannelPreset : ((Nullable)null));
			}
		}
		if (val2 != (Nullable)0)
		{
			DisableHandle = ((EntityComponent)this).Disable("PawnPassThrough未配置可穿透预设");
			return true;
		}
		InitReferenceRadius();
		DowngradeCollision();
		((UPrimitiveComponent)val).SetGenerateOverlapEvents(true);
		((UPrimitiveComponent)val).OnComponentBeginOverlap.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>)OnCapsuleBeginOverlap);
		((UPrimitiveComponent)val).OnComponentEndOverlap.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int>)OnCapsuleEndOverlap);
		DisableHandle = ((EntityComponent)this).Disable("PawnPassThrough初始禁用");
		return true;
	}

	protected override bool OnEnd()
	{
		UCapsuleComponent? capsule = Capsule;
		if (capsule != null && ((UnrealObject)capsule).IsValid())
		{
			((UPrimitiveComponent)Capsule).OnComponentBeginOverlap.Remove((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>)OnCapsuleBeginOverlap);
			((UPrimitiveComponent)Capsule).OnComponentEndOverlap.Remove((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int>)OnCapsuleEndOverlap);
			RestoreCollision();
		}
		ResetSelfDither();
		OverlapActorComps.Clear();
		DowngradedChannels.Clear();
		Capsule = null;
		ActorComp = null;
		DisableHandle = null;
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (OverlapActorComps.Count == 0)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)6, "NpcPawnPassThroughComponent.OnTick时OverlapActorComps为空，可能逻辑有误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		float num = 1f;
		UpdateSelfCapsuleSegment();
		foreach (BaseCharacterComponent overlapActorComp in OverlapActorComps)
		{
			if (!((EntityComponent)overlapActorComp).Active)
			{
				Log instance = Log.Instance;
				TsBaseCharacter actor = overlapActorComp.Actor;
				instance.Warn((ELogModule)29, (ELogAuthor)6, "NpcPawnPassThroughComponent.OnTick Actor非激活状态", new ReadOnlySpan<(string, object)>(("Actor", (object)(((actor != null) ? ((UnrealUObject)actor).GetName() : null) ?? "Unknown"))));
				continue;
			}
			float num2 = CalcDitherAlpha(overlapActorComp);
			if (num2 < num)
			{
				num = num2;
			}
		}
		SetSelfDither(num);
	}

	private void InitReferenceRadius()
	{
		float scaledRadius = ActorComp.ScaledRadius;
		ModelComponent? modelComponent = ActorComp.CreatureData.GetModelComponent();
		float? num;
		if (modelComponent == null)
		{
			num = null;
		}
		else
		{
			ICollisionChannelConfig collisionChannelConfig = modelComponent.CollisionChannelConfig;
			if (collisionChannelConfig == null)
			{
				num = null;
			}
			else
			{
				IOverrideCollisionChannel overrideCollisionChannel = collisionChannelConfig.OverrideCollisionChannel;
				num = ((overrideCollisionChannel != null) ? overrideCollisionChannel.BlurResponseRadius : ((float?)null));
			}
		}
		float? num2 = num;
		float num3 = ((num2.HasValue && num2.GetValueOrDefault() > 0f) ? Math.Min(scaledRadius, num2.Value) : scaledRadius);
		ReferenceRadius = ((num3 > 0f) ? num3 : scaledRadius);
	}

	private void DowngradeCollision()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		ECollisionChannel[] pASS_THROUGH_CHANNELS = PASS_THROUGH_CHANNELS;
		foreach (ECollisionChannel val in pASS_THROUGH_CHANNELS)
		{
			if (((UPrimitiveComponent)Capsule).GetCollisionResponseToChannel(val) == TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)2))
			{
				((UPrimitiveComponent)Capsule).SetCollisionResponseToChannel(val, (ECollisionResponse)1);
				DowngradedChannels.Add(val);
			}
		}
	}

	private void RestoreCollision()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		foreach (ECollisionChannel downgradedChannel in DowngradedChannels)
		{
			((UPrimitiveComponent)Capsule).SetCollisionResponseToChannel(downgradedChannel, (ECollisionResponse)2);
		}
	}

	private void OnCapsuleBeginOverlap(UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp, int otherBodyIndex, bool bFromSweep, FHitResult sweepResult)
	{
		BaseCharacterComponent characterActorComp = GetCharacterActorComp(otherActor);
		if (characterActorComp != null && characterActorComp != ActorComp)
		{
			OverlapActorComps.Add(characterActorComp);
			if (DisableHandle.HasValue)
			{
				((EntityComponent)this).Enable(DisableHandle, "PawnPassThrough存在重叠");
				DisableHandle = null;
			}
		}
	}

	private void OnCapsuleEndOverlap(UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp, int otherBodyIndex)
	{
		BaseCharacterComponent characterActorComp = GetCharacterActorComp(otherActor);
		if (characterActorComp != null && OverlapActorComps.Remove(characterActorComp) && OverlapActorComps.Count == 0)
		{
			ResetSelfDither();
			MarkOverlapEmpty();
		}
	}

	private BaseCharacterComponent? GetCharacterActorComp(AActor? otherActor)
	{
		EntityHandle entityByActor = ActorUtils.GetEntityByActor(otherActor, showLog: false);
		if (entityByActor == null || !entityByActor.Valid)
		{
			return null;
		}
		CharacterActorComponent component = ((Entity)entityByActor.Entity).GetComponent<CharacterActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return null;
		}
		return component;
	}

	private void MarkOverlapEmpty()
	{
		if (!DisableHandle.HasValue)
		{
			DisableHandle = ((EntityComponent)this).Disable("PawnPassThrough无重叠");
		}
	}

	private float CalcDitherAlpha(BaseCharacterComponent otherActorComp)
	{
		float val = GetSegmentDistToOwnCapsule(otherActorComp) - otherActorComp.ScaledRadius;
		return MathUtils.Instance.RangeClamp(Math.Max(0f, val) / ReferenceRadius, 0f, 1f, 0.3f, 1f);
	}

	private void UpdateSelfCapsuleSegment()
	{
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		Vector actorUpProxy = ActorComp.ActorUpProxy;
		float num = Math.Max(0f, ActorComp.ScaledHalfHeight - ActorComp.ScaledRadius);
		actorUpProxy.Multiply((double)num, TmpSeg);
		actorLocationProxy.Addition(TmpSeg, SelfPointA);
		actorLocationProxy.Subtraction(TmpSeg, SelfPointB);
	}

	private float GetSegmentDistToOwnCapsule(BaseCharacterComponent otherActorComp)
	{
		Vector actorLocationProxy = otherActorComp.ActorLocationProxy;
		Vector actorUpProxy = otherActorComp.ActorUpProxy;
		float num = Math.Max(0f, otherActorComp.ScaledHalfHeight - otherActorComp.ScaledRadius);
		actorUpProxy.Multiply((double)num, TmpSeg);
		actorLocationProxy.Addition(TmpSeg, OtherPointA);
		actorLocationProxy.Subtraction(TmpSeg, OtherPointB);
		return (float)MathUtils.Instance.SegmentToSegmentDistance(SelfPointA, SelfPointB, OtherPointA, OtherPointB);
	}

	private void SetSelfDither(float alpha)
	{
		ActorComp?.Actor?.SetDitherEffect(alpha, ECharacterDitherType.CanBePassedThrough);
	}

	private void ResetSelfDither()
	{
		BaseCharacterComponent? actorComp = ActorComp;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			TsBaseCharacter actor = ActorComp.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				ActorComp.Actor.SetDitherEffect(1f, ECharacterDitherType.CanBePassedThrough);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		NpcPawnPassThroughComponent npcPawnPassThroughComponent = (NpcPawnPassThroughComponent)(object)componentTemplate;
		if (npcPawnPassThroughComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (npcPawnPassThroughComponent.Capsule == null)
		{
			Capsule = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Capsule), "Capsule"))
		{
			return false;
		}
		ReferenceRadius = npcPawnPassThroughComponent.ReferenceRadius;
		if (npcPawnPassThroughComponent.OverlapActorComps != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<BaseCharacterComponent>(OverlapActorComps), "OverlapActorComps"))
		{
			return false;
		}
		if (npcPawnPassThroughComponent.DowngradedChannels != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DowngradedChannels), "DowngradedChannels"))
		{
			return false;
		}
		DisableHandle = npcPawnPassThroughComponent.DisableHandle;
		if (npcPawnPassThroughComponent.SelfPointA != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SelfPointA), "SelfPointA"))
		{
			return false;
		}
		if (npcPawnPassThroughComponent.SelfPointB != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SelfPointB), "SelfPointB"))
		{
			return false;
		}
		if (npcPawnPassThroughComponent.TmpSeg != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpSeg), "TmpSeg"))
		{
			return false;
		}
		if (npcPawnPassThroughComponent.OtherPointA != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OtherPointA), "OtherPointA"))
		{
			return false;
		}
		if (npcPawnPassThroughComponent.OtherPointB != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OtherPointB), "OtherPointB"))
		{
			return false;
		}
		return true;
	}

	static NpcPawnPassThroughComponent()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected I4, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
	}
}
