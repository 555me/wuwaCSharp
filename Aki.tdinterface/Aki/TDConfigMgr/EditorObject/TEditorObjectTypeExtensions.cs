using System;

namespace Aki.TDConfigMgr.EditorObject;

public static class TEditorObjectTypeExtensions
{
	public static string ToEnumString(this TEditorObjectType value)
	{
		return value switch
		{
			TEditorObjectType.BehaviorTreeFragment => "BehaviorTreeFragment", 
			TEditorObjectType.CommonBt => "CommonBt", 
			TEditorObjectType.Csv => "Csv", 
			TEditorObjectType.Entity => "Entity", 
			TEditorObjectType.EntityTemplate => "EntityTemplate", 
			TEditorObjectType.Flow => "Flow", 
			TEditorObjectType.FlowState => "FlowState", 
			TEditorObjectType.LevelPlay => "LevelPlay", 
			TEditorObjectType.Prefab => "Prefab", 
			TEditorObjectType.PrefabElement => "PrefabElement", 
			TEditorObjectType.Quest => "Quest", 
			_ => value.ToString(), 
		};
	}

	public static TEditorObjectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 TEditorObjectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out TEditorObjectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = TEditorObjectType.BehaviorTreeFragment;
			return false;
		}
		switch (name)
		{
		case "BehaviorTreeFragment":
			value = TEditorObjectType.BehaviorTreeFragment;
			return true;
		case "CommonBt":
			value = TEditorObjectType.CommonBt;
			return true;
		case "Csv":
			value = TEditorObjectType.Csv;
			return true;
		case "Entity":
			value = TEditorObjectType.Entity;
			return true;
		case "EntityTemplate":
			value = TEditorObjectType.EntityTemplate;
			return true;
		case "Flow":
			value = TEditorObjectType.Flow;
			return true;
		case "FlowState":
			value = TEditorObjectType.FlowState;
			return true;
		case "LevelPlay":
			value = TEditorObjectType.LevelPlay;
			return true;
		case "Prefab":
			value = TEditorObjectType.Prefab;
			return true;
		case "PrefabElement":
			value = TEditorObjectType.PrefabElement;
			return true;
		case "Quest":
			value = TEditorObjectType.Quest;
			return true;
		default:
			value = TEditorObjectType.BehaviorTreeFragment;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[11]
		{
			"BehaviorTreeFragment", "CommonBt", "Csv", "Entity", "EntityTemplate", "Flow", "FlowState", "LevelPlay", "Prefab", "PrefabElement",
			"Quest"
		};
	}

	public static TEditorObjectType[] GetValues()
	{
		return new TEditorObjectType[11]
		{
			TEditorObjectType.BehaviorTreeFragment,
			TEditorObjectType.CommonBt,
			TEditorObjectType.Csv,
			TEditorObjectType.Entity,
			TEditorObjectType.EntityTemplate,
			TEditorObjectType.Flow,
			TEditorObjectType.FlowState,
			TEditorObjectType.LevelPlay,
			TEditorObjectType.Prefab,
			TEditorObjectType.PrefabElement,
			TEditorObjectType.Quest
		};
	}

	public static string[] GetNames()
	{
		return new string[11]
		{
			"BehaviorTreeFragment", "CommonBt", "Csv", "Entity", "EntityTemplate", "Flow", "FlowState", "LevelPlay", "Prefab", "PrefabElement",
			"Quest"
		};
	}
}
