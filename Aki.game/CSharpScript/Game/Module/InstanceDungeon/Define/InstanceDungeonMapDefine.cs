using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;
using CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;
using CSharpScript.Game.Module.AdventureGuide;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonMapDefine : IStaticVariableResetter
{
	private static Dictionary<EDungeonSubType, InstanceDetectItemGetterData>? _InstanceDetectItemGetterDataMap;

	private static Dictionary<EInstanceEntranceFlowType, InstanceDungeonEntranceViewGetterData>? _InstanceDungeonEntranceViewGetterDataMap;

	public static Dictionary<EDungeonSubType, InstanceDetectItemGetterData> InstanceDetectItemGetterDataMap
	{
		get
		{
			if (_InstanceDetectItemGetterDataMap == null)
			{
				_InstanceDetectItemGetterDataMap = new Dictionary<EDungeonSubType, InstanceDetectItemGetterData>
				{
					[EDungeonSubType.MowingRisk] = new InstanceDetectItemGetterData
					{
						SubtitleTextIdGetter = ActivityMowingRiskController.Instance.GetInstanceSubtitleTextIdByInstanceId,
						SubtitleArgsGetter = ActivityMowingRiskController.Instance.GetInstanceSubtitleArgsByInstanceId,
						CheckFinishedGetter = ActivityMowingRiskController.Instance.CheckInstanceFinishedByInstanceId
					},
					[EDungeonSubType.SolarSpeed] = new InstanceDetectItemGetterData
					{
						SubtitleTextIdGetter = ActivitySolarSpeedController.Instance.GetInstanceSubtitleTextIdByInstanceId,
						SubtitleArgsGetter = ActivitySolarSpeedController.Instance.GetInstanceSubtitleArgsByInstanceId
					}
				};
			}
			return _InstanceDetectItemGetterDataMap;
		}
	}

	public static Dictionary<EInstanceEntranceFlowType, InstanceDungeonEntranceViewGetterData> InstanceDungeonEntranceViewGetterDataMap
	{
		get
		{
			if (_InstanceDungeonEntranceViewGetterDataMap == null)
			{
				_InstanceDungeonEntranceViewGetterDataMap = new Dictionary<EInstanceEntranceFlowType, InstanceDungeonEntranceViewGetterData> { [EInstanceEntranceFlowType.MowingRisk] = new InstanceDungeonEntranceViewGetterData
				{
					DefaultSelectDataGetter = ActivityMowingRiskController.Instance.GetEntranceViewDefaultSelectData
				} };
			}
			return _InstanceDungeonEntranceViewGetterDataMap;
		}
	}

	static InstanceDungeonMapDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_InstanceDetectItemGetterDataMap = null;
		_InstanceDungeonEntranceViewGetterDataMap = null;
	}
}
