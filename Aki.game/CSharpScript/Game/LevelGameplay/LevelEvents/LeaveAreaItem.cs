using System.Runtime.CompilerServices;
using Aki.Protocol;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

internal class LeaveAreaItem : ILeaveAreaItem
{
	public int QuestId { get; set; }

	public int NodeId { get; set; }

	public int LeaveAreaId { get; set; }

	public NodeStatus NodeState
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}
}
