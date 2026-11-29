using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class TaskTrackedMarkItem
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

	public TTrackTarget? TrackTarget;

	public QuestMarkCreateInfo? MarkPointInfo;

	private bool RangeActive;

	private readonly ETrackSource TrackSource = ETrackSource.Instance;

	private readonly bool IsRangeTrack;

	private bool Flag;

	public Vector WorldPosition => MapUtil.GetTrackPositionByTrackTarget(TrackTarget, addHalfCapsule: false, null, MarkPointInfo.MapId);

	public int? InstanceDungeonId => Tree?.DungeonId;

	public TaskTrackedMarkItem(QuestMarkCreateInfo markPointInfo, ETrackSource trackSource)
	{
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		MarkPointInfo = markPointInfo;
		TrackTarget = markPointInfo.TrackTarget;
		NodeId = markPointInfo.NodeId;
		TrackSource = trackSource;
		if (NodeId != 0)
		{
			TreeIncId = markPointInfo.TreeId;
			Tree = GeneralLogicTreeModel.Instance.GetBehaviorTree(TreeIncId.Value);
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
				MarkRange = rangeMarkSize / 100.0;
			}
			double rangeMarkShowDis = Tree.GetRangeMarkShowDis(NodeId);
			if (rangeMarkShowDis > 0.0)
			{
				RangeMarkShowDis = rangeMarkShowDis / 100.0;
			}
		}
		else
		{
			TreeConfigId = (int)markPointInfo.TreeId;
			Quest quest = QuestNewModel.Instance.GetQuest(TreeConfigId);
			BtType = (BtType)((quest == null || (int)quest.Type != 15) ? 1 : 5);
		}
		double markRange = MarkRange;
		IsRangeTrack = markRange > 0.0;
		if (TreeIncId.HasValue)
		{
			EventSystem.Instance.Emit(EEventName.TaskRangeTrackStateChange, TrackSource, TreeIncId.Value, MarkPointInfo.NodeId, MarkPointInfo.MarkId.Value, p5: false);
		}
	}

	public void Update()
	{
		if (IsRangeTrack && !TargetInDiffWorld())
		{
			Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
			if (playerLocation != null)
			{
				UpdateRangeShow(playerLocation);
			}
		}
	}

	private void UpdateRangeShow(Vector playerLocation)
	{
		if (IsRangeTrack)
		{
			double rangeMarkShowDis = RangeMarkShowDis;
			double num = rangeMarkShowDis + 2.0;
			double num2 = 0.0;
			bool flag = false;
			bool flag2 = true;
			if (RangeMarkShowDisUp != 0.0 || RangeMarkShowDisDown != 0.0)
			{
				double num3 = (playerLocation.Z - WorldPosition.Z) * 0.009999999776482582;
				num2 = Vector.Dist2D(playerLocation, WorldPosition) * 0.009999999776482582;
				flag2 = num3 < RangeMarkShowDisUp && num3 > RangeMarkShowDisDown;
				flag = num2 > rangeMarkShowDis && num3 > RangeMarkShowDisUp && num3 < RangeMarkShowDisDown;
			}
			else
			{
				num2 = Vector.Dist(playerLocation, WorldPosition) * 0.009999999776482582;
				flag = num2 > rangeMarkShowDis;
			}
			if (Flag)
			{
				SetRangeActive(!flag);
				Flag = false;
			}
			else
			{
				SetRangeActive((num2 < num) & flag2);
			}
		}
	}

	private void SetRangeActive(bool active)
	{
		if (IsRangeTrack && RangeActive != active)
		{
			RangeActive = active;
			EventSystem.Instance.Emit(EEventName.TaskRangeTrackStateChange, TrackSource, TreeIncId.Value, MarkPointInfo.NodeId, MarkPointInfo.MarkId.Value, active);
		}
	}

	public bool TargetInDiffWorld()
	{
		if (Tree != null)
		{
			int dungeonId = Tree.DungeonId;
			int instanceId = CreatureModel.Instance.GetInstanceId();
			if (WorldMapModel.Instance.IsPlayerInStoryInstanceDungeon() && IsInConsistentBigWorldDungeon())
			{
				return true;
			}
			return MapUtil.IsDungeonDiffWorld(instanceId, dungeonId) == true;
		}
		int valueOrDefault = (MarkPointInfo?.InstanceDungeonId).GetValueOrDefault();
		return MapUtil.IsDungeonDiffWorld(CreatureModel.Instance.GetInstanceId(), valueOrDefault) == true;
	}

	private bool IsInConsistentBigWorldDungeon()
	{
		if (InstanceDungeonId == 0 || !InstanceDungeonId.HasValue)
		{
			return false;
		}
		return InstanceDungeonId != CreatureModel.Instance.GetInstanceId();
	}
}
