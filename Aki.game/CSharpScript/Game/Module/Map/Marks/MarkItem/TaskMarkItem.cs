using System;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.WorldMap;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class TaskMarkItem : ServerMarkItem
{
	public double MarkRange;

	public double RangeMarkShowDisUp;

	public double RangeMarkShowDisDown;

	public double RangeMarkShowDis;

	public Nullable BtType;

	public long? TreeIncId;

	public int TreeConfigId;

	public BaseBehaviorTree? Tree;

	public int NodeId;

	private double DailyTaskRange;

	private bool InDailyQuestRange;

	private double MarkShowDistance;

	private bool IsBoundToParentQuest;

	private double? CurrentDistance;

	private int? _cachedInstanceDungeonId;

	private bool _instanceDungeonIdDirty = true;

	private bool CanShowInDistanceInternal = true;

	private Nullable MultiMapAreaConfig;

	private bool SentLog;

	public override EMarkType MarkType => EMarkType.Quest;

	public bool CanShowInDistance
	{
		get
		{
			return CanShowInDistanceInternal;
		}
		set
		{
			if (CanShowInDistanceInternal != value)
			{
				CanShowInDistanceInternal = value;
				if (value && MapType == EMapType.MiniMap)
				{
					SentLog = false;
				}
			}
		}
	}

	public override int? InstanceDungeonId
	{
		get
		{
			if (!_instanceDungeonIdDirty)
			{
				return _cachedInstanceDungeonId;
			}
			_cachedInstanceDungeonId = CalculateInstanceDungeonId();
			_instanceDungeonIdDirty = false;
			return _cachedInstanceDungeonId;
		}
	}

	public override int? TrackAreaId => ((QuestMarkCreateInfo)ServerMarkInfo).AreaId.GetValueOrDefault();

	public override bool IsMultiMap()
	{
		return GetMultiMapId() != 0;
	}

	public override int GetMultiMapId()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable multiMapAreaConfig = ref MultiMapAreaConfig;
		if (!multiMapAreaConfig.HasValue)
		{
			return 0;
		}
		MultiMap valueOrDefault = multiMapAreaConfig.GetValueOrDefault();
		return valueOrDefault.Id;
	}

	public override bool LocateInGround()
	{
		return GetMultiMapId() == 0;
	}

	private int? CalculateInstanceDungeonId()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		int value = ServerMarkInfo.InstanceDungeonId.Value;
		bool flag = WorldMapConfig.Instance.IsMapInWorld(value);
		bool currentInWorld = MapModel.Instance.CurrentInWorld;
		if (flag && !currentInWorld && MapType == EMapType.MiniMap && GameModeModel.Instance.InstanceDungeon.HasValue && IsTracked)
		{
			Nullable dungeonEntranceConfig = MapModel.Instance.GetDungeonEntranceConfig(GameModeModel.Instance.InstanceDungeon.Value);
			if (dungeonEntranceConfig.HasValue)
			{
				InstanceDungeon valueOrDefault = dungeonEntranceConfig.GetValueOrDefault();
				if (valueOrDefault.Id == value)
				{
					return CreatureModel.Instance.GetInstanceId();
				}
			}
		}
		return value;
	}

	public TaskMarkItem(QuestMarkCreateInfo markPointInfo, UUIItem parent, EMapType mapType, float markScale)
		: base(markPointInfo, parent, mapType, markScale)
	{
	}

	protected override void OnInitialize()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Invalid comparison between Unknown and I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Invalid comparison between Unknown and I4
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Invalid comparison between Unknown and I4
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Invalid comparison between Unknown and I4
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		base.OnInitialize();
		QuestMarkCreateInfo questMarkCreateInfo = (QuestMarkCreateInfo)ServerMarkInfo;
		MultiMapAreaConfig = MapConfig.Instance.GetSubMapConfigByAreaId(TrackAreaId.GetValueOrDefault());
		SetTrackData(questMarkCreateInfo.TrackTarget);
		EnableCachePosition = false;
		TaskMark value = MapConfig.Instance.GetTaskMarkConfig(ConfigId).Value;
		MarkShowDistance = value.IconDistant;
		NodeId = questMarkCreateInfo.NodeId;
		if (NodeId != 0)
		{
			TreeIncId = questMarkCreateInfo.TreeId;
			Tree = GeneralLogicTreeModel.Instance.GetBehaviorTree(TreeIncId.Value);
			IsBoundToParentQuest = questMarkCreateInfo.IsBoundToParentQuest;
			if (Tree == null)
			{
				return;
			}
			BtType = Tree.BtType;
			TreeConfigId = Tree.TreeConfigId;
			BehaviorNodeBase node = Tree.GetNode(NodeId);
			object obj;
			if (node == null)
			{
				obj = null;
			}
			else
			{
				ITrackTarget? trackTarget = node.TrackTarget;
				obj = ((trackTarget != null) ? trackTarget.ZaxisViewRange : null);
			}
			if (obj != null)
			{
				RangeMarkShowDisUp = (float)node.TrackTarget.ZaxisViewRange.Up.Value / 100f;
				RangeMarkShowDisDown = (float)(-node.TrackTarget.ZaxisViewRange.Down.Value) / 100f;
			}
			double rangeMarkSize = Tree.GetRangeMarkSize(NodeId);
			if (rangeMarkSize > 0.0)
			{
				RangeSize = (float)(rangeMarkSize / 100.0);
			}
			double rangeMarkShowDis = Tree.GetRangeMarkShowDis(NodeId);
			if (rangeMarkShowDis > 0.0)
			{
				RangeMarkShowDis = rangeMarkShowDis / 100.0;
				DailyTaskRange = Math.Pow(rangeMarkShowDis, 2.0);
			}
			else
			{
				int value2 = ConfigCommonParamById.GetIntConfig("dailyquest_trackinfo_mini").Value;
				DailyTaskRange = Math.Pow(value2, 2.0);
			}
		}
		else
		{
			TreeConfigId = (int)questMarkCreateInfo.TreeId;
			Quest quest = QuestNewModel.Instance.GetQuest(TreeConfigId);
			BtType = (BtType)((quest == null || (int)quest.Type != 15) ? 1 : 5);
		}
		Nullable taskMarkConfig = MapConfig.Instance.GetTaskMarkConfig(ConfigId);
		if (taskMarkConfig.HasValue)
		{
			int num = (((int)BtType.GetValueOrDefault() == 1 || (int)BtType.GetValueOrDefault() == 5) ? TreeConfigId : 0);
			if (num == 0)
			{
				Nullable val = InstanceDungeonConfig.Instance?.GetConfig(InstanceDungeonId.GetValueOrDefault());
				int num2;
				if (!val.HasValue)
				{
					num2 = 0;
				}
				else
				{
					InstanceDungeon valueOrDefault = val.GetValueOrDefault();
					num2 = valueOrDefault.RelatedQuestId;
				}
				num = num2;
			}
			QuestNewModel instance = QuestNewModel.Instance;
			string text;
			if (instance == null || (int)instance.GetQuestState(num) != 2)
			{
				value = taskMarkConfig.Value;
				text = value.MarkAcceptablePic;
			}
			else
			{
				value = taskMarkConfig.Value;
				text = value.MarkPic;
			}
			string markPic = text;
			value = taskMarkConfig.Value;
			TrackFxScale = value.FxScale;
			MarkItemData markItemData = new MarkItemData();
			value = taskMarkConfig.Value;
			markItemData.ShowRange = value.ShowRange();
			markItemData.MarkPic = markPic;
			value = taskMarkConfig.Value;
			markItemData.ShowPriority = value.ShowPriority;
			value = taskMarkConfig.Value;
			markItemData.Scale = value.Scale;
			OnAfterSetConfigId(markItemData);
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			CharacterActorComponent characterActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
			if (characterActorComponent != null)
			{
				Vector actorLocationProxy = characterActorComponent.ActorLocationProxy;
				UpdateItemIsInDistance(actorLocationProxy);
			}
		}
		UpdateVisibleRelativeState();
		UpdateMultiMapFloorSelectedState();
	}

	protected override void OnDestroy()
	{
		if (MapType == EMapType.MiniMap)
		{
			EventSystem.Instance.Emit(EEventName.OnEnterDailyQuestNotifyRange, TreeConfigId, NodeId, EEnterDailyQuestRangeParam.Leave);
		}
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.TaskMarkItemView;
	}

	protected override TaskMarkItemView CreateView()
	{
		return new TaskMarkItemView(this);
	}

	protected override void OnUpdate(Vector playerLocation)
	{
		_instanceDungeonIdDirty = true;
		UpdateItemIsInDistance(playerLocation);
		TryToSendLogReport(playerLocation);
		if (MapType == EMapType.MiniMap)
		{
			UpdateMultiMapFloorSelectedState();
		}
	}

	public void UpdateMultiMapFloorSelectedState()
	{
		bool isSelectThisFloor = IsSelectThisFloor;
		IsSelectThisFloor = GetIsSelectThisFloor();
		if (isSelectThisFloor != IsSelectThisFloor)
		{
			UpdateViewIcon();
		}
	}

	private void UpdateViewIcon()
	{
		if (View != null && !IsDestroy)
		{
			(View as TaskMarkItemView)?.UpdateIcon();
		}
	}

	public bool IsCrossInstanceDungeon()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		int num = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(num);
		if (config.HasValue)
		{
			InstanceDungeon val = config.GetValueOrDefault();
			if (val.EntranceEntitiesLength > 0)
			{
				val = config.Value;
				DungeonEntrance value = val.EntranceEntities(0).Value;
				num = value.DungeonId;
			}
		}
		return RawInstanceDungeonId != num;
	}

	public override string? GetTitleText()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		QuestNewModel instance = QuestNewModel.Instance;
		if ((int)BtType.GetValueOrDefault() == 1 || (int)BtType.GetValueOrDefault() == 5)
		{
			string questName = instance.GetQuestName(TreeConfigId);
			if (!string.IsNullOrEmpty(questName))
			{
				return questName;
			}
		}
		int? instanceDungeonId = ServerMarkInfo.InstanceDungeonId;
		if (instanceDungeonId.HasValue)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceDungeonId.Value);
			int questId;
			if (!config.HasValue)
			{
				questId = 0;
			}
			else
			{
				InstanceDungeon valueOrDefault = config.GetValueOrDefault();
				questId = valueOrDefault.RelatedQuestId;
			}
			IQuest questConfig = instance.GetQuestConfig(questId);
			if (questConfig != null && questConfig.TidName != null)
			{
				return ConfigMultiTextLang.GetLocalTextNew(questConfig.TidName, (string)null) ?? null;
			}
		}
		if ((int)BtType.GetValueOrDefault() == 1 || (int)BtType.GetValueOrDefault() == 5)
		{
			return instance.GetQuestNameFromConfig(TreeConfigId);
		}
		return null;
	}

	private void CalculatePlayerAndHolderWorldDistanceSqrt(Vector playerLocation)
	{
		if (!CurrentDistance.HasValue)
		{
			CurrentDistance = Vector.DistSquared2D(playerLocation, WorldPosition);
		}
	}

	private void CheckIfDailyTask(Vector playerLocation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		if ((int)BtType.GetValueOrDefault() != 1)
		{
			return;
		}
		int treeConfigId = TreeConfigId;
		Quest quest = QuestNewModel.Instance.GetQuest(treeConfigId);
		if (quest == null || (int)quest.Type != 4)
		{
			return;
		}
		CalculatePlayerAndHolderWorldDistanceSqrt(playerLocation);
		if (ServerMarkInfo.InstanceDungeonId == CreatureModel.Instance.GetInstanceId())
		{
			if (!InDailyQuestRange && CurrentDistance.HasValue && CurrentDistance.Value <= DailyTaskRange)
			{
				InDailyQuestRange = true;
				EventSystem.Instance.Emit(EEventName.OnEnterDailyQuestNotifyRange, treeConfigId, NodeId, EEnterDailyQuestRangeParam.Enter);
			}
			if (InDailyQuestRange && CurrentDistance.HasValue && CurrentDistance.Value > DailyTaskRange)
			{
				InDailyQuestRange = false;
				EventSystem.Instance.Emit(EEventName.OnEnterDailyQuestNotifyRange, treeConfigId, NodeId, EEnterDailyQuestRangeParam.Leave);
			}
		}
	}

	public void UpdateItemIsInDistance(Vector playerLocation)
	{
		if (NodeId == 0)
		{
			double num = ((MapType == EMapType.MiniMap) ? 130.0 : MarkShowDistance);
			if (num == 0.0)
			{
				return;
			}
			CalculatePlayerAndHolderWorldDistanceSqrt(playerLocation);
			CanShowInDistance = CurrentDistance.HasValue && CurrentDistance.Value < num * num * 10000.0;
		}
		CheckIfDailyTask(playerLocation);
		CurrentDistance = null;
	}

	public override bool CheckCanShowView()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (IsQuestMarkHiddenInRecall())
		{
			return false;
		}
		if ((int)BtType.GetValueOrDefault() != 1 && (int)BtType.GetValueOrDefault() != 5)
		{
			if ((int)BtType.GetValueOrDefault() == 2 && InstanceDungeonId == 8760)
			{
				return true;
			}
			if ((int)BtType.GetValueOrDefault() == 3)
			{
				if (!InstanceDungeonId.HasValue)
				{
					return false;
				}
				Nullable config = InstanceDungeonConfig.Instance.GetConfig(InstanceDungeonId.Value);
				if (!config.HasValue)
				{
					return false;
				}
				InstanceDungeon valueOrDefault = config.GetValueOrDefault();
				return valueOrDefault.DungeonMapTrackSwitch == 1;
			}
			return MapType == EMapType.MiniMap;
		}
		if (!IsBoundToParentQuest)
		{
			BaseBehaviorTree? tree = Tree;
			if (tree != null && tree.GetBlackBoard().IsBindingLevelPlayTrack)
			{
				return false;
			}
		}
		if (TrackTarget is TTrackTarget_Int && !CreatureModel.Instance.CheckEntityVisible((TTrackTarget_Int)TrackTarget))
		{
			return false;
		}
		if (!CanShowInDistance && !IsTracked)
		{
			return false;
		}
		return true;
	}

	protected override bool IsTempMapMarkShow()
	{
		if (!IsQuestMarkHiddenInRecall())
		{
			return base.IsTempMapMarkShow();
		}
		return false;
	}

	protected override bool IsTracking()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (IsQuestMarkHiddenInRecall())
		{
			return false;
		}
		int treeConfigId = TreeConfigId;
		int nodeId = NodeId;
		bool flag = false;
		if (nodeId != 0 && MapType == EMapType.WorldMap)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(InstanceDungeonId.GetValueOrDefault());
			int num;
			if (!config.HasValue)
			{
				num = 0;
			}
			else
			{
				InstanceDungeon valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.RelatedQuestId;
			}
			int num2 = num;
			if (num2 != 0)
			{
				return QuestNewModel.Instance.IsTrackingQuest(num2);
			}
			return QuestNewModel.Instance.IsTrackingQuest(treeConfigId);
		}
		return TrackModel.Instance.IsTracking(TrackSource, MarkId);
	}

	private bool IsQuestMarkHiddenInRecall()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)BtType.GetValueOrDefault() == 1)
		{
			return RecallQuestModel.Instance.IsInRecallInstance();
		}
		return false;
	}

	private void TryToSendLogReport(Vector playerLocation)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected I4, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if (MapType == EMapType.MiniMap && (int)BtType.GetValueOrDefault() == 1 && NodeId == 0 && IsCanShowView && !SentLog)
		{
			Quest quest = QuestNewModel.Instance.GetQuest(TreeConfigId);
			if (quest == null)
			{
				Log.Instance.Error((ELogModule)140, (ELogAuthor)19, "发送任务日志时,找不到任务对象", new ReadOnlySpan<(string, object)>(("questId", (object)TreeConfigId)));
				return;
			}
			QuestDiscoverLogData questDiscoverLogData = new QuestDiscoverLogData
			{
				i_quest_id = TreeConfigId,
				i_quest_type = (int)quest.Type,
				i_icon_distance = 130
			};
			Area value = AreaModel.Instance.AreaInfo.Value;
			questDiscoverLogData.i_area_id = value.AreaId;
			value = AreaModel.Instance.AreaInfo.Value;
			questDiscoverLogData.i_father_area_id = value.Father;
			questDiscoverLogData.f_pos_x = (float)playerLocation.X;
			questDiscoverLogData.f_pos_y = (float)playerLocation.Y;
			questDiscoverLogData.f_pos_z = (float)playerLocation.Z;
			QuestDiscoverLogData logData = questDiscoverLogData;
			LogReportController.Instance.LogReport(logData);
			SentLog = true;
		}
	}

	public bool IsBtTypeQuest()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if ((int)BtType.GetValueOrDefault() != 1)
		{
			return (int)BtType.GetValueOrDefault() == 5;
		}
		return true;
	}

	public override bool GetInteractiveFlag()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)BtType.GetValueOrDefault() == 2 && InstanceDungeonId == 8760)
		{
			return false;
		}
		return base.GetInteractiveFlag();
	}
}
