using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

internal static class LeaveAreaItemInfoIds
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, ILeaveAreaItem> leaveAreaItemInfoIds = new Dictionary<int, ILeaveAreaItem> { [70140080] = new LeaveAreaItem
	{
		QuestId = 172000001,
		NodeId = 37,
		LeaveAreaId = 3215,
		NodeState = (NodeStatus)1
	} };

	public static ILeaveAreaItem? Get(int itemId)
	{
		leaveAreaItemInfoIds.TryGetValue(itemId, out ILeaveAreaItem value);
		return value;
	}
}
