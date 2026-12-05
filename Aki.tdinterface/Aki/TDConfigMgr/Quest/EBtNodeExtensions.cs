using System;

namespace Aki.TDConfigMgr.Quest;

public static class EBtNodeExtensions
{
	public static string ToEnumString(this EBtNode value)
	{
		return value switch
		{
			EBtNode.Start => "Start", 
			EBtNode.QuestSucceed => "QuestSucceed", 
			EBtNode.QuestFailed => "QuestFailed", 
			EBtNode.AlwaysTrue => "AlwaysTrue", 
			EBtNode.AlwaysFalse => "AlwaysFalse", 
			EBtNode.Repeater => "Repeater", 
			EBtNode.Sequence => "Sequence", 
			EBtNode.Select => "Select", 
			EBtNode.ParallelSelect => "ParallelSelect", 
			EBtNode.Condition => "Condition", 
			EBtNode.ConditionSelector => "ConditionSelector", 
			EBtNode.ChildQuest => "ChildQuest", 
			EBtNode.Action => "Action", 
			EBtNode.ActionWithResult => "ActionWithResult", 
			_ => value.ToString(), 
		};
	}

	public static EBtNode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBtNode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBtNode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBtNode.Start;
			return false;
		}
		switch (name)
		{
		case "Start":
			value = EBtNode.Start;
			return true;
		case "QuestSucceed":
			value = EBtNode.QuestSucceed;
			return true;
		case "QuestFailed":
			value = EBtNode.QuestFailed;
			return true;
		case "AlwaysTrue":
			value = EBtNode.AlwaysTrue;
			return true;
		case "AlwaysFalse":
			value = EBtNode.AlwaysFalse;
			return true;
		case "Repeater":
			value = EBtNode.Repeater;
			return true;
		case "Sequence":
			value = EBtNode.Sequence;
			return true;
		case "Select":
			value = EBtNode.Select;
			return true;
		case "ParallelSelect":
			value = EBtNode.ParallelSelect;
			return true;
		case "Condition":
			value = EBtNode.Condition;
			return true;
		case "ConditionSelector":
			value = EBtNode.ConditionSelector;
			return true;
		case "ChildQuest":
			value = EBtNode.ChildQuest;
			return true;
		case "Action":
			value = EBtNode.Action;
			return true;
		case "ActionWithResult":
			value = EBtNode.ActionWithResult;
			return true;
		default:
			value = EBtNode.Start;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[14]
		{
			"Start", "QuestSucceed", "QuestFailed", "AlwaysTrue", "AlwaysFalse", "Repeater", "Sequence", "Select", "ParallelSelect", "Condition",
			"ConditionSelector", "ChildQuest", "Action", "ActionWithResult"
		};
	}

	public static EBtNode[] GetValues()
	{
		return new EBtNode[14]
		{
			EBtNode.Start,
			EBtNode.QuestSucceed,
			EBtNode.QuestFailed,
			EBtNode.AlwaysTrue,
			EBtNode.AlwaysFalse,
			EBtNode.Repeater,
			EBtNode.Sequence,
			EBtNode.Select,
			EBtNode.ParallelSelect,
			EBtNode.Condition,
			EBtNode.ConditionSelector,
			EBtNode.ChildQuest,
			EBtNode.Action,
			EBtNode.ActionWithResult
		};
	}

	public static string[] GetNames()
	{
		return new string[14]
		{
			"Start", "QuestSucceed", "QuestFailed", "AlwaysTrue", "AlwaysFalse", "Repeater", "Sequence", "Select", "ParallelSelect", "Condition",
			"ConditionSelector", "ChildQuest", "Action", "ActionWithResult"
		};
	}
}
