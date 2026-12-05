using System;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Monster.Common;
using CSharpScript.Game.Module.InstanceDungeon;
using UnrealEngine;

public class TreeVarEventPair : LevelVarEventPair
{
	public long? TreeIncId;

	public override bool Init(SAiLevelVar levelVar, UKuroBooleanEventBinder boolEventBinder)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		base.Init(levelVar, boolEventBinder);
		EAiLevelVarSource eAiLevelVarSource = TEnumAsByte<EAiLevelVarSource>.op_Implicit(levelVar.VarSource);
		switch (eAiLevelVarSource)
		{
		case EAiLevelVarSource.LevelPlay:
			if (!ParseLevelPlayerValue())
			{
				return false;
			}
			break;
		case EAiLevelVarSource.Quest:
			if (!ParseQuestTreeValue())
			{
				return false;
			}
			break;
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", levelVar.VarName);
			buffer[1] = ("Source", eAiLevelVarSource);
			instance.Error((ELogModule)95, (ELogAuthor)32, "添加监听的变量来源非树", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		}
		IsInit = true;
		return true;
	}

	public override bool Init(SAiLevelVar levelVar, UKuroIntEventBinder intEventBinder)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		base.Init(levelVar, intEventBinder);
		EAiLevelVarSource eAiLevelVarSource = TEnumAsByte<EAiLevelVarSource>.op_Implicit(levelVar.VarSource);
		switch (eAiLevelVarSource)
		{
		case EAiLevelVarSource.LevelPlay:
			if (!ParseLevelPlayerValue())
			{
				return false;
			}
			break;
		case EAiLevelVarSource.Quest:
			if (!ParseQuestTreeValue())
			{
				return false;
			}
			break;
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", levelVar.VarName);
			buffer[1] = ("Source", eAiLevelVarSource);
			instance.Error((ELogModule)95, (ELogAuthor)32, "添加监听的变量来源非树", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		}
		IsInit = true;
		return true;
	}

	public void OnReceiveTreeVar()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (IsInit)
		{
			EAiLevelVarSource eAiLevelVarSource = TEnumAsByte<EAiLevelVarSource>.op_Implicit(LevelVar.VarSource);
			switch (eAiLevelVarSource)
			{
			case EAiLevelVarSource.LevelPlay:
				ParseLevelPlayerValue(isInit: false);
				return;
			case EAiLevelVarSource.Quest:
				ParseQuestTreeValue(isInit: false);
				return;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", LevelVar.VarName);
			buffer[1] = ("Source", eAiLevelVarSource);
			instance.Error((ELogModule)95, (ELogAuthor)32, "添加监听的变量来源非树", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private bool ParseQuestTreeValue(bool isInit = true)
	{
		BaseBehaviorTree baseBehaviorTree = QuestNewModel.Instance.GetQuest(LevelVar.Id)?.Tree;
		if (baseBehaviorTree == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", LevelVar.VarName);
			buffer[1] = ("QuestId", LevelVar.Id);
			instance.Error((ELogModule)95, (ELogAuthor)32, "添加监听的变量来源树未找到", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		VarDefinePb treeVarByKey = baseBehaviorTree.GetTreeVarByKey(LevelVar.VarName);
		TreeIncId = baseBehaviorTree.TreeIncId;
		return ParseValue(treeVarByKey, isInit);
	}

	private bool ParseLevelPlayerValue(bool isInit = true)
	{
		int id = LevelVar.Id;
		BaseBehaviorTree baseBehaviorTree = LevelPlayModel.Instance.GetLevelPlayInfo(id)?.Tree;
		if (baseBehaviorTree == null)
		{
			InstanceDungeonInfo instanceDungeonInfo = InstanceDungeonModel.Instance.GetInstanceDungeonInfo();
			if (instanceDungeonInfo != null && instanceDungeonInfo.TreeConfigId == id)
			{
				baseBehaviorTree = instanceDungeonInfo.Tree;
			}
		}
		if (baseBehaviorTree == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Key", LevelVar.VarName);
			buffer[1] = ("QuestId", LevelVar.Id);
			instance.Error((ELogModule)95, (ELogAuthor)32, "添加监听的变量来源树未找到", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		VarDefinePb treeVarByKey = baseBehaviorTree.GetTreeVarByKey(LevelVar.VarName);
		TreeIncId = baseBehaviorTree.TreeIncId;
		return ParseValue(treeVarByKey, isInit);
	}
}
