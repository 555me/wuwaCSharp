using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.Track;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.Map.Mark.Misc;

public static class MarkUiUtils
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EDangerType, bool> DangerFullOpenGoToMap = new Dictionary<EDangerType, bool>
	{
		[EDangerType.VeryLow] = true,
		[EDangerType.Low] = true,
		[EDangerType.Middle] = false,
		[EDangerType.High] = false
	};

	[StaticVariableRuleIgnore]
	private static readonly HashSet<EMarkType> ShowGotoMarkTypeSet = new HashSet<EMarkType> { EMarkType.CaveHole };

	public static bool IsShowGoto(MarkItem markItem)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		if (markItem is TeleportMarkItem { IsActivity: false } teleportMarkItem)
		{
			return teleportMarkItem.IsLocked;
		}
		if (markItem is HonamiScanMarkItem honamiScanMarkItem)
		{
			return honamiScanMarkItem.IsLocked;
		}
		if (markItem.MarkType != EMarkType.CorniceMeeting)
		{
			if (markItem is SceneGameplayMarkItem sceneGameplayMarkItem)
			{
				if (sceneGameplayMarkItem.IsLocked)
				{
					return true;
				}
				LevelPlayModel instance = LevelPlayModel.Instance;
				Nullable markConfig = sceneGameplayMarkItem.MarkConfig;
				int id;
				if (!markConfig.HasValue)
				{
					id = 0;
				}
				else
				{
					MapMark valueOrDefault = markConfig.GetValueOrDefault();
					id = valueOrDefault.RelativeId;
				}
				return instance.GetLevelPlayInfo(id)?.IsClose ?? true;
			}
			if (markItem is FixedSceneGameplayMarkItem fixedSceneGameplayMarkItem)
			{
				return fixedSceneGameplayMarkItem.IsLocked;
			}
		}
		if (markItem is TaskMarkItem)
		{
			return true;
		}
		if (markItem.MarkType == EMarkType.PunishReport || markItem.MarkType == EMarkType.LevelPlayReport)
		{
			return (markItem as ConfigMarkItem)?.IsLocked ?? false;
		}
		if (ShowGotoMarkTypeSet.Contains(markItem.MarkType))
		{
			return true;
		}
		if (markItem is DynamicEntityMarkItem dynamicEntityMarkItem)
		{
			Nullable monsterDetectionConfig = MapConfig.Instance.GetMonsterDetectionConfig(dynamicEntityMarkItem.MarkConfigId);
			if (monsterDetectionConfig.HasValue)
			{
				MonsterDetection value = monsterDetectionConfig.Value;
				EDangerType dangerType = (EDangerType)value.DangerType;
				if (DangerFullOpenGoToMap.GetValueOrDefault(dangerType, defaultValue: false))
				{
					return true;
				}
			}
			if (dynamicEntityMarkItem.TrackTarget is TTrackTarget_Int tTrackTarget_Int)
			{
				return !CreatureModel.Instance.CheckEntityVisible(tTrackTarget_Int);
			}
			return true;
		}
		if (WorldMapSecondaryUiDefine.MarkPanelTypeMap.GetValueOrDefault(markItem.MarkType, ESecondaryPanel.GeneralPanel) == ESecondaryPanel.GeneralPanel)
		{
			return true;
		}
		return false;
	}

	public static MarkItem? FindNearbyValidGotoMark(BaseMap map, MarkItem markItem)
	{
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		float searchRadius = ConfigCommonParamById.GetIntConfig("QuickTransferRange").GetValueOrDefault() * 100;
		int targetMultiMapId = markItem.GetMultiMapId();
		bool flag = targetMultiMapId != 0;
		List<(MarkItem, double)> list = map.FindNearbyMarkItems(markItem, searchRadius, (MarkItem markItem2) =>
		{
			if (MapHelper.IsRecallContextMismatched(markItem2.MarkId))
			{
				return false;
			}
			EMapGravityDirection gravity = markItem2.Gravity;
			if (!WorldMapModel.Instance.IsMarkInGravityLayer(markItem2.MarkId, gravity))
			{
				return false;
			}
			EMapGravityDirection gravity2 = markItem.Gravity;
			if (gravity2 == EMapGravityDirection.All)
			{
				return markItem2 != markItem;
			}
			return markItem2 != markItem && gravity == gravity2;
		});
		if (flag)
		{
			float num = ConfigCommonParamById.GetIntConfig("SameLayerQuickTransferRange").GetValueOrDefault() * 100;
			double sameLayerRangeSquared = num * num;
			list.Sort(((MarkItem, double) a, (MarkItem, double) b) =>
			{
				int num2 = ((!(a.Item2 <= sameLayerRangeSquared) || a.Item1.GetMultiMapId() != targetMultiMapId) ? 1 : 0);
				int num3 = ((!(b.Item2 <= sameLayerRangeSquared) || b.Item1.GetMultiMapId() != targetMultiMapId) ? 1 : 0);
				return (num2 != num3) ? (num2 - num3) : a.Item2.CompareTo(b.Item2);
			});
		}
		foreach (var item2 in list)
		{
			MarkItem item = (item2.Item1, (float)item2.Item2).Item1;
			if (item is TeleportMarkItem { IsLocked: false } teleportMarkItem && teleportMarkItem.CanConditionShowView())
			{
				return teleportMarkItem;
			}
			if (item is TemporaryTeleportMarkItem result)
			{
				return result;
			}
			MapMark valueOrDefault;
			if (item is FixedSceneGameplayMarkItem || item is SceneGameplayMarkItem)
			{
				ConfigMarkItem configMarkItem = (ConfigMarkItem)item;
				if (!configMarkItem.IsLocked && !configMarkItem.IsLordGym())
				{
					LevelPlayModel instance = LevelPlayModel.Instance;
					Nullable markConfig = configMarkItem.MarkConfig;
					int id;
					if (!markConfig.HasValue)
					{
						id = 0;
					}
					else
					{
						valueOrDefault = markConfig.GetValueOrDefault();
						id = valueOrDefault.RelativeId;
					}
					LevelPlayInfo levelPlayInfo = instance.GetLevelPlayInfo(id);
					if (levelPlayInfo != null && !levelPlayInfo.IsClose && !MapModel.Instance.IsLevelPlayOccupied(levelPlayInfo.Id).IsOccupied)
					{
						return item;
					}
				}
			}
			if (!(item is ConfigMarkItem { MarkConfig: var markConfig2 } configMarkItem2))
			{
				continue;
			}
			if (markConfig2.HasValue)
			{
				valueOrDefault = markConfig2.GetValueOrDefault();
				if (valueOrDefault.EnableQuickTransfer == 1 && !configMarkItem2.IsLocked && configMarkItem2.CanConditionShowView())
				{
					return configMarkItem2;
				}
			}
		}
		return null;
	}

	public static int? FindNearbyValidGotoMarkByPosition(BaseMap map, Vector position)
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		int? result = ConfigCommonParamById.GetIntConfig("QuickTransferRange");
		float searchRadius = result.GetValueOrDefault() * 100;
		List<(MarkItem, double)> list = map.FindNearbyMarkItemsByPosition(position, searchRadius);
		if (list == null)
		{
			return null;
		}
		foreach (var item2 in list)
		{
			MarkItem item = item2.Item1;
			if (item is TeleportMarkItem { IsLocked: false } teleportMarkItem && teleportMarkItem.CanConditionShowView())
			{
				result = teleportMarkItem.MarkConfigId;
			}
			else
			{
				MapMark valueOrDefault;
				if (item is FixedSceneGameplayMarkItem || item is SceneGameplayMarkItem)
				{
					ConfigMarkItem configMarkItem = (ConfigMarkItem)item;
					if (!configMarkItem.IsLocked && !configMarkItem.IsLordGym())
					{
						LevelPlayModel instance = LevelPlayModel.Instance;
						Nullable markConfig = configMarkItem.MarkConfig;
						int id;
						if (!markConfig.HasValue)
						{
							id = 0;
						}
						else
						{
							valueOrDefault = markConfig.GetValueOrDefault();
							id = valueOrDefault.RelativeId;
						}
						LevelPlayInfo levelPlayInfo = instance.GetLevelPlayInfo(id);
						if (levelPlayInfo != null && !levelPlayInfo.IsClose && !MapModel.Instance.IsLevelPlayOccupied(levelPlayInfo.Id).IsOccupied)
						{
							result = item.MarkId;
							goto IL_018d;
						}
					}
				}
				if (!(item is ConfigMarkItem { MarkConfig: var markConfig2 } configMarkItem2))
				{
					continue;
				}
				if (!markConfig2.HasValue)
				{
					continue;
				}
				valueOrDefault = markConfig2.GetValueOrDefault();
				if (valueOrDefault.EnableQuickTransfer != 1 || configMarkItem2.IsLocked || !configMarkItem2.CanConditionShowView())
				{
					continue;
				}
				result = configMarkItem2.MarkConfigId;
			}
			goto IL_018d;
		}
		return null;
		IL_018d:
		return result;
	}

	public static void QuickGotoTeleport(MarkItem markItem, MarkItem teleportMarkItem, TOnTelSuccessCallBack? successTelAction = null)
	{
		Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
		if (playerLocation == null)
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)64, "[地图系统]MarkUiUtils->没有玩家坐标，快速前往失败", new ReadOnlySpan<(string, object)>(("markId", (object)teleportMarkItem.MarkId)));
			return;
		}
		bool flag = true;
		if (teleportMarkItem is TeleportMarkItem teleportMarkItem2)
		{
			flag = !teleportMarkItem2.IsLocked;
		}
		if (!flag)
		{
			return;
		}
		if (WorldMapModel.Instance.HideQuickTransferConfirmBox)
		{
			DistanceCheckConfirmBoxFunc();
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.QuickTranser);
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleTextKey = "Text_FastTravelConfirmToggle_text";
		confirmBoxDataNew.SetToggleFunction((bool isSelectOn) =>
		{
			WorldMapModel.Instance.HideQuickTransferConfirmBox = isSelectOn;
		});
		confirmBoxDataNew.FunctionMap[1] = CloseFunction;
		confirmBoxDataNew.FunctionMap[2] = DistanceCheckConfirmBoxFunc;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		static void CloseFunction()
		{
			WorldMapModel.Instance.HideQuickTransferConfirmBox = false;
		}
		void ConfirmFunction()
		{
			TrackHelper.SetMarkItemTrack(markItem);
		}
		void DistanceCheckConfirmBoxFunc()
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
			int srcDungeonId;
			if (!instanceDungeon.HasValue)
			{
				srcDungeonId = 0;
			}
			else
			{
				InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
				srcDungeonId = valueOrDefault.Id;
			}
			if (IsDungeonBelongDiffMap(srcDungeonId, markItem.MapId))
			{
				ExecuteFunction();
			}
			else
			{
				double num = Vector.DistSquared(playerLocation, markItem.WorldPosition);
				double num2 = Vector.DistSquared(teleportMarkItem.WorldPosition, markItem.WorldPosition);
				if (num <= num2)
				{
					ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.ShowDoubleCheckQuickTransfer)
					{
						FunctionMap = { [2] = ExecuteFunction }
					};
					ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
				}
				else
				{
					ExecuteFunction();
				}
			}
		}
		void DoTelFunction()
		{
			if (teleportMarkItem is TemporaryTeleportMarkItem temporaryTeleportMarkItem)
			{
				MapController.Instance.RequestTeleportToTargetByTemporaryTeleport(temporaryTeleportMarkItem.TeleportId, successTelAction);
			}
			if (teleportMarkItem is ConfigMarkItem configMarkItem)
			{
				WorldMapController.Instance.TryTeleport(configMarkItem.MarkConfigId, successTelAction);
			}
		}
		void ExecuteFunction()
		{
			ConfirmFunction();
			DoTelFunction();
		}
	}

	public static bool IsDungeonBelongDiffMap(int srcDungeonId, int dstDungeonId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Nullable dungeonConfig = WorldMapConfig.Instance.GetDungeonConfig(srcDungeonId);
		Nullable dungeonConfig2 = WorldMapConfig.Instance.GetDungeonConfig(dstDungeonId);
		int num;
		InstanceDungeon valueOrDefault;
		if (!dungeonConfig.HasValue)
		{
			num = srcDungeonId;
		}
		else
		{
			valueOrDefault = dungeonConfig.GetValueOrDefault();
			num = valueOrDefault.MapConfigId;
		}
		int num2;
		if (!dungeonConfig2.HasValue)
		{
			num2 = dstDungeonId;
		}
		else
		{
			valueOrDefault = dungeonConfig2.GetValueOrDefault();
			num2 = valueOrDefault.MapConfigId;
		}
		int num3 = num2;
		return num != num3;
	}
}
