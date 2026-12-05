using System;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritState;

public class SunSpiritFlyingToPlayerState : SunSpiritFlyingEffectState
{
	private float MaxOffsetSquaredForReQueryTargetLoc;

	public readonly int GearConfigId;

	public readonly int GearSocketIndex;

	private Vector? FlyingTargetPosCache;

	private Quat? FlyingTargetRotCache;

	public override bool NeedTickInternal => true;

	public SunSpiritFlyingToPlayerState(SunSpiritData sunSpiritData, float waitBeforeFlyDuration, float flyingDuration, int gearConfigId, int gearSocketIndex, Action? flyingEndCallback)
		: base(ESunSpiritStateType.FlyingToPlayer, sunSpiritData, waitBeforeFlyDuration, flyingDuration)
	{
		GearConfigId = gearConfigId;
		GearSocketIndex = gearSocketIndex;
		FlyingFinishCallback = flyingEndCallback;
		FlyingInterruptCallback = flyingEndCallback;
		FlyingTargetGetter = (Vector outPos, Quat outRot) =>
		{
			if (!CheckFlyingTargetCacheNotExpired())
			{
				UpdateFlyingTargetCache();
			}
			if (FlyingTargetPosCache == null || FlyingTargetRotCache == null)
			{
				Log.Instance.Info((ELogModule)317, (ELogAuthor)40, "日灵: SunSpiritFlyingToPlayerState.FlyingTargetGetter缓存的目标位置为空", new ReadOnlySpan<(string, object)>(("SpiritConfigId", (object)SunSpiritData.ConfigId)));
				return false;
			}
			outPos.DeepCopy(FlyingTargetPosCache);
			outRot.DeepCopy(FlyingTargetRotCache);
			return true;
		};
	}

	private bool CheckFlyingTargetCacheNotExpired()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (FlyingTargetPosCache == null || FlyingTargetRotCache == null)
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			return false;
		}
		if (FlyingTargetPosCache.IsZero() || characterActorComponent.ActorLocationProxy.IsZero())
		{
			return false;
		}
		if (MathUtils.Instance.VectorDistanceSquared((IVector)(object)FlyingTargetPosCache, (IVector)(object)characterActorComponent.ActorLocationProxy) > (double)MaxOffsetSquaredForReQueryTargetLoc)
		{
			return false;
		}
		UKuroCrowdAiSubsystem crowdAiSubsystem = CrowdAiController.Instance.CrowdAiSubsystem;
		SunSpiritConfig sunSpiritConfig = SunSpiritModel.Instance?.GetSunSpiritConfig();
		if (crowdAiSubsystem != null && sunSpiritConfig != null)
		{
			FVector val = FlyingTargetPosCache.ToUeVectorOld();
			FVector val2 = crowdAiSubsystem.QueryUsablePositionForBoid(ref val, 0f, sunSpiritConfig.AroundPlayerPosQueryBoidRadius, 1);
			if (val2.IsZero())
			{
				return false;
			}
		}
		return true;
	}

	private void UpdateFlyingTargetCache()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		SunSpiritConfig sunSpiritConfig = SunSpiritModel.Instance?.GetSunSpiritConfig();
		if (sunSpiritConfig == null)
		{
			Log.Instance.Warn((ELogModule)317, (ELogAuthor)40, "日灵: SunSpiritFlyingToPlayerState.UpdateFlyingTargetCache 更新目标位置失败，配置获取失败", new ReadOnlySpan<(string, object)>(("SpiritConfigId", (object)SunSpiritData.ConfigId)));
			FlyingTargetPosCache = null;
			FlyingTargetRotCache = null;
			return;
		}
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			Log.Instance.Warn((ELogModule)317, (ELogAuthor)40, "日灵: SunSpiritFlyingToPlayerState.UpdateFlyingTargetCache 更新目标位置失败，找不到目标角色", new ReadOnlySpan<(string, object)>(("SpiritConfigId", (object)SunSpiritData.ConfigId)));
			FlyingTargetPosCache = null;
			FlyingTargetRotCache = null;
			return;
		}
		UKuroCrowdAiSubsystem crowdAiSubsystem = CrowdAiController.Instance.CrowdAiSubsystem;
		if (crowdAiSubsystem != null)
		{
			FVector val = characterActorComponent.ActorLocationProxy.ToUeVectorOld();
			FVector val2 = crowdAiSubsystem.QueryUsablePositionForBoid(ref val, sunSpiritConfig.AroundPlayerPosQueryRadius, sunSpiritConfig.AroundPlayerPosQueryBoidRadius, sunSpiritConfig.AroundPlayerPosQueryMaxTryCount);
			if (!val2.IsZero())
			{
				if (FlyingTargetPosCache == null || FlyingTargetRotCache == null)
				{
					FlyingTargetPosCache = Vector.Create();
					FlyingTargetRotCache = Quat.Create(0.0, 0.0, 0.0, 1.0);
				}
				Vector? flyingTargetPosCache = FlyingTargetPosCache;
				FVectorDouble val3 = FVectorDouble.op_Implicit(ref val2);
				flyingTargetPosCache.DeepCopy(ref val3);
				FlyingTargetRotCache.FromUeQuat(characterActorComponent.ActorQuatProxy);
				return;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("SpiritConfigId", SunSpiritData.ConfigId);
		buffer[1] = ("TargetLocation", characterActorComponent.ActorLocationProxy);
		instance.Info((ELogModule)317, (ELogAuthor)40, "日灵: SunSpiritFlyingToPlayerState.UpdateFlyingTargetCache 查找角色附近的可用位置失败", (ReadOnlySpan<(string, object)>)buffer);
		FlyingTargetPosCache = null;
		FlyingTargetRotCache = null;
	}

	protected override void OnSunSpiritFlyToTargetEnd(bool bKeepEffect = false, bool bIsInterrupt = false)
	{
		base.OnSunSpiritFlyToTargetEnd(bKeepEffect, bIsInterrupt);
		SunSpiritData.StopAllAndSetNextSunSpiritState(new SunSpiritOccupiedByPlayerState(SunSpiritData));
	}

	protected override bool OnEnter()
	{
		base.OnEnter();
		SunSpiritConfig sunSpiritConfig = SunSpiritModel.Instance?.GetSunSpiritConfig();
		if (sunSpiritConfig == null)
		{
			return false;
		}
		MaxOffsetSquaredForReQueryTargetLoc = sunSpiritConfig.FlyFromGearToPlayerMaxOffsetForReQueryTargetLoc * sunSpiritConfig.FlyFromGearToPlayerMaxOffsetForReQueryTargetLoc;
		if (SunSpiritData.Transform == null || SunSpiritData.Transform.GetLocation().IsZero())
		{
			Log.Instance.Info((ELogModule)317, (ELogAuthor)40, "日灵: SunSpiritFlyingToPlayerState.OnEnter 找不到已有位置，重设飞行起点", new ReadOnlySpan<(string, object)>(("SpiritConfigId", (object)SunSpiritData.ConfigId)));
			Vector val = Vector.Create();
			Quat val2 = Quat.Create(0.0, 0.0, 0.0, 1.0);
			CreatureModel instance = CreatureModel.Instance;
			object obj;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				EntityHandle? entityByPbDataId = instance.GetEntityByPbDataId(GearConfigId);
				if (entityByPbDataId == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = entityByPbDataId.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemSunSpiritGearComponent>() : null);
				}
			}
			if (obj == null || !((SceneItemSunSpiritGearComponent)obj).GetSunSpiritSocketLocAndRot(GearSocketIndex, val, val2))
			{
				Log.Instance.Warn((ELogModule)317, (ELogAuthor)40, "日灵: SunSpiritFlyingToPlayerState.OnEnter 重设飞行起点位置失败", new ReadOnlySpan<(string, object)>(("SpiritConfigId", (object)SunSpiritData.ConfigId)));
				return false;
			}
			SunSpiritData.SetLocationAndRotation(val, val2);
		}
		return true;
	}
}
