using System;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritState;

public class SunSpiritFlyingToGearState : SunSpiritFlyingEffectState
{
	public readonly int GearConfigId;

	public readonly int GearSocketIndex;

	public override bool NeedTickInternal => true;

	public SunSpiritFlyingToGearState(SunSpiritData sunSpiritData, float waitBeforeFlyDuration, float flyingDuration, int gearConfigId, int gearSocketIndex, Action? flyingEndCallback)
		: base(ESunSpiritStateType.FlyingToGear, sunSpiritData, waitBeforeFlyDuration, flyingDuration)
	{
		GearConfigId = gearConfigId;
		GearSocketIndex = gearSocketIndex;
		FlyingFinishCallback = flyingEndCallback;
		FlyingInterruptCallback = flyingEndCallback;
		FlyingTargetGetter = (Vector outPos, Quat outRot) =>
		{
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
			return ((SceneItemSunSpiritGearComponent)obj)?.GetSunSpiritSocketLocAndRot(GearSocketIndex, outPos, outRot) ?? false;
		};
	}

	public override bool IsSameState(SunSpiritBaseState otherState)
	{
		if (base.IsSameState(otherState) && otherState is SunSpiritFlyingToGearState sunSpiritFlyingToGearState && GearConfigId == sunSpiritFlyingToGearState.GearConfigId)
		{
			return GearSocketIndex == sunSpiritFlyingToGearState.GearSocketIndex;
		}
		return false;
	}

	protected override void OnSunSpiritFlyToTargetEnd(bool bKeepEffect = false, bool bIsInterrupt = false)
	{
		base.OnSunSpiritFlyToTargetEnd(bKeepEffect, bIsInterrupt);
		SunSpiritData.StopAllAndSetNextSunSpiritState(new SunSpiritOccupiedByGearState(SunSpiritData, GearConfigId, GearSocketIndex));
	}

	protected override bool OnEnter()
	{
		base.OnEnter();
		if (SunSpiritData.Transform == null || SunSpiritData.Transform.GetLocation().IsZero())
		{
			Log.Instance.Warn((ELogModule)320, (ELogAuthor)40, "日灵: SunSpiritFlyingToGearState.OnEnter 找不到已有位置，重设飞行起点", new ReadOnlySpan<(string, object)>(("SpiritConfigId", (object)SunSpiritData.ConfigId)));
			CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				Log.Instance.Warn((ELogModule)320, (ELogAuthor)40, "日灵: SunSpiritFlyingToGearState.OnEnter 重设飞行起点位置失败", new ReadOnlySpan<(string, object)>(("SpiritConfigId", (object)SunSpiritData.ConfigId)));
				return false;
			}
			SunSpiritData.SetLocationAndRotation(characterActorComponent.ActorLocationProxy, characterActorComponent.ActorRotationProxy);
		}
		return true;
	}
}
