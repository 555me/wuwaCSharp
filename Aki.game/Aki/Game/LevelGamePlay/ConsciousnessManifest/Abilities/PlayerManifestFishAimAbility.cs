using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

public sealed class PlayerManifestFishAimAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : PlayerManifestAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly record struct AimCandidate(ConsciousnessRevealEntry Entry, FVectorDouble Point, double Alignment, double DistanceSquared);

	private float _aimHalfAngleDegrees = float.NaN;

	private double _minAimCosSquared;

	private readonly List<AimCandidate> _candidates = new List<AimCandidate>();

	private FHitResult? _hitResult;

	private TArray<AActor>? _ignoreActors;

	public override bool NeedTickInternal => true;

	public override void OnActivated(Entity entity)
	{
		OnTick(entity, 0f);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		ConsciousnessManifestContext context = Component.Context;
		context.AimResult.Reset(context.Mode);
		if (context.IsActive)
		{
			long? num = entity.GetComponent<MechaPerformComponent>()?.GetDriver();
			if (num.HasValue && num.GetValueOrDefault() > 0 && context.ActiveProfile is PDA_ConsciousnessManifestFishProfile_C profile)
			{
				UpdateAim(entity, context, profile);
			}
		}
		ConsciousnessManifestTagUtils.UpdateAim(entity, context);
	}

	public override void OnDeactivated(Entity entity)
	{
		_candidates.Clear();
		_ignoreActors?.Empty(true);
		Component?.Context.AimStateTag.Clear();
	}

	private void UpdateAim(Entity owner, ConsciousnessManifestContext context, PDA_ConsciousnessManifestFishProfile_C profile)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		float aimHalfAngleDegrees = profile.AimHalfAngleDegrees;
		if (!float.IsFinite(aimHalfAngleDegrees) || aimHalfAngleDegrees <= 0f || aimHalfAngleDegrees > 90f)
		{
			return;
		}
		if (!MathUtils.Instance.IsNearlyEqual((double)_aimHalfAngleDegrees, (double)aimHalfAngleDegrees, (double?)null))
		{
			_aimHalfAngleDegrees = aimHalfAngleDegrees;
			double num = Math.Cos((double)aimHalfAngleDegrees * Math.PI / 180.0);
			_minAimCosSquared = num * num;
		}
		if (!ConsciousnessManifestAimUtils.GetCameraRay(out var origin, out var direction, out var end, profile.MaxAimDistance))
		{
			return;
		}
		context.AimResult.AimPoint = end;
		CollectCandidates(owner, context, origin, direction, profile.MaxAimDistance);
		if (_candidates.Count == 0)
		{
			return;
		}
		_candidates.Sort((AimCandidate left, AimCandidate right) =>
		{
			int num2 = right.Alignment.CompareTo(left.Alignment);
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = left.DistanceSquared.CompareTo(right.DistanceSquared);
			return (num3 == 0) ? left.Entry.EntityId.CompareTo(right.Entry.EntityId) : num3;
		});
		if (_hitResult == null)
		{
			_hitResult = new FHitResult();
		}
		if (_ignoreActors == null)
		{
			_ignoreActors = new TArray<AActor>();
		}
		_ignoreActors.Empty(true);
		AActor val = owner.GetComponent<BaseActorComponent>()?.Owner;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			_ignoreActors.Add(val);
		}
		try
		{
			foreach (AimCandidate candidate in _candidates)
			{
				if (UKismetSystemLibrary.D_LineTraceSingle((UObject)(object)GlobalData.World, new FVectorDouble((double)origin.X, (double)origin.Y, (double)origin.Z), candidate.Point, TEnumAsByte<ETraceTypeQuery>.op_Implicit(profile.WorldTraceChannel), false, ref _ignoreActors, (EDrawDebugTrace)0, ref _hitResult, true, (Nullable)null, (Nullable)null, 5f))
				{
					ConsciousnessRevealEntry entry = candidate.Entry;
					FHitResult? hitResult = _hitResult;
					if (!IsCandidateActor(entry, (hitResult != null) ? hitResult.Actor.Get() : null))
					{
						continue;
					}
				}
				context.AimResult.AimPoint = candidate.Point;
				context.AimResult.HasAimPoint = true;
				context.AimResult.IsValidGameplayTarget = true;
				context.AimResult.TargetEntityId = candidate.Entry.EntityId;
				break;
			}
		}
		finally
		{
			_candidates.Clear();
			_ignoreActors.Empty(true);
		}
	}

	private void CollectCandidates(Entity owner, ConsciousnessManifestContext context, FVector origin, FVector direction, float maxDistance)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		_candidates.Clear();
		double num = (double)maxDistance * (double)maxDistance;
		foreach (ConsciousnessRevealEntry item in NoLinq.Select<string, ConsciousnessRevealEntry>((IEnumerable<string>)context.RevealedTargetKeys, (Func<string, ConsciousnessRevealEntry>)((string key) => ConsciousnessManifestRegistry.Instance.Get(key))))
		{
			bool flag = item == null || item.Type != EConsciousnessRevealType.FishCluster;
			if (!flag)
			{
				EConsciousnessRevealSource source = item.Source;
				bool flag2 = (uint)source <= 1u;
				flag = !flag2;
			}
			if (flag)
			{
				continue;
			}
			Entity entity = item.Entity;
			if (entity == null || !((ObjectBase)entity).Valid || entity == owner || item.EntityId != ((ObjectBase)entity).Id)
			{
				continue;
			}
			ConsciousnessRevealComponent component = entity.GetComponent<ConsciousnessRevealComponent>();
			if (component == null || !((EntityComponent)component).Valid)
			{
				continue;
			}
			EConsciousnessRevealType? revealType = component.RevealType;
			if (!revealType.HasValue || revealType.GetValueOrDefault() != EConsciousnessRevealType.FishCluster)
			{
				continue;
			}
			AActor? actor = item.Actor;
			if (actor == null || !((UnrealObject)actor).IsValid())
			{
				continue;
			}
			Vector val = item.GetLocation();
			if (val == null)
			{
				continue;
			}
			SceneItemActorComponent component2 = entity.GetComponent<SceneItemActorComponent>();
			if (component2 == null || component2.GetSceneInteractionLevelHandleId() < 0 || component2.GetIsSceneInteractionLoadCompleted())
			{
				double num2 = val.X - (double)origin.X;
				double num3 = val.Y - (double)origin.Y;
				double num4 = val.Z - (double)origin.Z;
				double num5 = num2 * num2 + num3 * num3 + num4 * num4;
				double num6 = num2 * (double)direction.X + num3 * (double)direction.Y + num4 * (double)direction.Z;
				if (double.IsFinite(num5) && !(num5 <= 0.0) && !(num5 > num) && !(num6 <= 0.0) && !(num6 * num6 < num5 * _minAimCosSquared))
				{
					_candidates.Add(new AimCandidate(item, new FVectorDouble(val.X, val.Y, val.Z), num6 * num6 / num5, num5));
				}
			}
		}
	}

	private static bool IsCandidateActor(ConsciousnessRevealEntry entry, AActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return false;
		}
		if (actor == entry.Actor || actor.GetOwner() == entry.Actor)
		{
			return true;
		}
		Entity? entity = entry.Entity;
		AActor val = ((entity == null) ? null : entity.GetComponent<SceneItemActorComponent>()?.GetInteractionMainActor());
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return false;
		}
		ULevel level = val.GetLevel();
		if (level != null && ((UnrealObject)level).IsValid())
		{
			return actor.GetLevel() == level;
		}
		return false;
	}
}
