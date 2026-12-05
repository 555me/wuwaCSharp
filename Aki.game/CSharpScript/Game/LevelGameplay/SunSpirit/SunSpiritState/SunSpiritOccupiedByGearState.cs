using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritPerform;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritState;

public class SunSpiritOccupiedByGearState : SunSpiritBaseState
{
	public readonly int GearConfigId;

	public readonly int GearSocketIndex;

	public SunSpiritOccupiedByGearState(SunSpiritData sunSpiritData, int gearConfigId, int gearSocketIndex)
		: base(ESunSpiritStateType.OccupiedByGear, sunSpiritData)
	{
		GearConfigId = gearConfigId;
		GearSocketIndex = gearSocketIndex;
	}

	public override bool IsSameState(SunSpiritBaseState otherState)
	{
		if (base.IsSameState(otherState) && otherState is SunSpiritOccupiedByGearState sunSpiritOccupiedByGearState && GearConfigId == sunSpiritOccupiedByGearState.GearConfigId)
		{
			return GearSocketIndex == sunSpiritOccupiedByGearState.GearSocketIndex;
		}
		return false;
	}

	protected override bool OnEnter()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		WorldEntity worldEntity = CreatureModel.Instance?.GetEntityByPbDataId(GearConfigId)?.Entity;
		SceneItemSunSpiritGearComponent sceneItemSunSpiritGearComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<SceneItemSunSpiritGearComponent>() : null);
		Transform val = Transform.Create();
		sceneItemSunSpiritGearComponent?.GetSunSpiritSocketTransform(GearSocketIndex, val);
		SunSpiritBasePerform sunSpiritPerform = SunSpiritData.GetSunSpiritPerform();
		Nullable val2 = sceneItemSunSpiritGearComponent?.GetSunSpiritPerformType();
		if (val2.HasValue)
		{
			ESunSpiritGearPerformType valueOrDefault = val2.GetValueOrDefault();
			if ((int)valueOrDefault == 0)
			{
				if (!(sunSpiritPerform is SunSpiritCrowdPerform))
				{
					SunSpiritData.ChangeSunSpiritPerform(new SunSpiritCrowdPerform(SunSpiritData, val, ctrlByCrowdAi: false, forceSpawn: true));
				}
				else
				{
					((SunSpiritCrowdPerform)sunSpiritPerform).UpdateCtrlByCrowdAi(bCtrlByCrowdAi: false);
					((SunSpiritCrowdPerform)sunSpiritPerform).UpdateForceSpawn(bForceSpawn: true);
				}
				goto IL_00e4;
			}
			if ((int)valueOrDefault == 1)
			{
			}
		}
		if (!(sunSpiritPerform is SunSpiritNonePerform))
		{
			SunSpiritData.ChangeSunSpiritPerform(new SunSpiritNonePerform(SunSpiritData, val));
		}
		goto IL_00e4;
		IL_00e4:
		if (worldEntity != null && sceneItemSunSpiritGearComponent != null)
		{
			sceneItemSunSpiritGearComponent.OnSunSpiritTakeUp(SunSpiritData, GearSocketIndex);
			EventSystem.Instance.EmitWithTarget(worldEntity, EEventName.OnSunSpiritOccupiedByGearChanged);
		}
		return true;
	}

	protected override void OnExit()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		WorldEntity worldEntity = CreatureModel.Instance?.GetEntityByPbDataId(GearConfigId)?.Entity;
		SceneItemSunSpiritGearComponent sceneItemSunSpiritGearComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<SceneItemSunSpiritGearComponent>() : null);
		if (worldEntity != null && sceneItemSunSpiritGearComponent != null)
		{
			if ((int)sceneItemSunSpiritGearComponent.GetSunSpiritPerformType().GetValueOrDefault() == 1)
			{
				Transform val = Transform.Create();
				sceneItemSunSpiritGearComponent.GetSunSpiritSocketTransform(GearSocketIndex, val);
				SunSpiritData.SetTransform(val);
			}
			sceneItemSunSpiritGearComponent?.OnSunSpiritRelease(SunSpiritData, GearSocketIndex);
			EventSystem.Instance.EmitWithTarget(worldEntity, EEventName.OnSunSpiritOccupiedByGearChanged);
		}
	}
}
