using Aki.Protocol;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

internal interface ILeaveAreaItem
{
	int QuestId { get; set; }

	int NodeId { get; set; }

	int LeaveAreaId { get; set; }

	NodeStatus NodeState { get; set; }
}
