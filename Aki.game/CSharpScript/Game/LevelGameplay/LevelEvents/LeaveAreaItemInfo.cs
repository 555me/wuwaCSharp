using System;
using Aki.Config;
using CSharpScript.Game.Module.Area;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

internal class LeaveAreaItemInfo
{
	public static bool TryLeave(ILeaveAreaItem info)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Quest quest = QuestNewModel.Instance.GetQuest(info.QuestId);
		if (quest == null || !quest.IsProgressing)
		{
			return false;
		}
		BehaviorNodeBase node = quest.GetNode(info.NodeId);
		if (node == null || node.Status != info.NodeState)
		{
			return false;
		}
		Nullable areaInfo = AreaModel.Instance.AreaInfo;
		int? num;
		if (!areaInfo.HasValue)
		{
			num = null;
		}
		else
		{
			Area valueOrDefault = areaInfo.GetValueOrDefault();
			num = valueOrDefault.AreaId;
		}
		if (num != info.LeaveAreaId)
		{
			return false;
		}
		AreaController.Instance.EndOverlap(info.LeaveAreaId);
		return true;
	}
}
