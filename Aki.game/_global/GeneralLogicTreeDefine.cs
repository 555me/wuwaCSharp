using System.Collections.Generic;
using Aki.Protocol;

public class GeneralLogicTreeDefine
{
	public const int INVALID_INTERACTOPTION_ID = -1;

	public const int COMMONLEVELPLAY_TRACKICONID = 8;

	public const int CHALLENGELEVELPLAY_TRACKICONID = 9;

	public const string OUTRANGEFAILED_TIMERTYPE = "FailedNodeOutRangeTimerType";

	public const string NPCFARAWAY_TIMERTYPE = "NpcFarAwayOutRangeTimerType";

	public const int TEMP_INSTANCE_TREE_CUSTOM_MARK_ID = 29;

	[StaticVariableRuleIgnore]
	public static readonly HashSet<int> tempInstanceTreeIdSetNeedCustomMark = new HashSet<int> { 193000007, 193000008, 193000010, 193000011, 193000012, 193700000, 171700001, 171700006 };

	[StaticVariableRuleIgnore]
	public static IReadOnlyDictionary<BtType, string> btTypeLogString = new Dictionary<BtType, string>
	{
		{
			(BtType)0,
			"无效"
		},
		{
			(BtType)1,
			"任务"
		},
		{
			(BtType)2,
			"玩法"
		},
		{
			(BtType)3,
			"副本"
		}
	};

	[StaticVariableRuleIgnore]
	public static IReadOnlyDictionary<NodeStatus, string> btNodeStatusLogString = new Dictionary<NodeStatus, string>
	{
		{
			(NodeStatus)0,
			"0-未激活"
		},
		{
			(NodeStatus)2,
			"1-激活"
		},
		{
			(NodeStatus)3,
			"2-完成中"
		},
		{
			(NodeStatus)4,
			"3-成功完成"
		},
		{
			(NodeStatus)5,
			"4-失败完成"
		},
		{
			(NodeStatus)7,
			"6-销毁"
		},
		{
			(NodeStatus)1,
			"BeforeActivate"
		},
		{
			(NodeStatus)6,
			"Suspend"
		}
	};

	[StaticVariableRuleIgnore]
	public static IReadOnlyDictionary<ChildQuestNodeStatus, string> btChildQuestNodeStatusLogString = new Dictionary<ChildQuestNodeStatus, string>
	{
		{
			(ChildQuestNodeStatus)0,
			"0-未激活"
		},
		{
			(ChildQuestNodeStatus)1,
			"1-进入"
		},
		{
			(ChildQuestNodeStatus)2,
			"2-执行进入行为中"
		},
		{
			(ChildQuestNodeStatus)3,
			"3-进行中"
		},
		{
			(ChildQuestNodeStatus)4,
			"4-完成"
		}
	};
}
