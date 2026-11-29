using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.InstanceDungeon;

public class BehaviorTreeUpdateDelegateProxy
{
	private readonly Dictionary<string, string> BehaviorTreeVarMap = new Dictionary<string, string>();

	private readonly Dictionary<string, HashSet<TTreeVarUpdateDelegate>> TempTreeVarDelegateMap = new Dictionary<string, HashSet<TTreeVarUpdateDelegate>>();

	public void Init()
	{
		Clear();
	}

	public void Clear()
	{
		TempTreeVarDelegateMap.Clear();
		BehaviorTreeVarMap.Clear();
	}

	public void SetBehaviorTreeVarRelation(Dictionary<string, string> varType2VarNameMap)
	{
		BehaviorTreeVarMap.Clear();
		InstanceDungeonInfo instanceDungeonInfo = InstanceDungeonModel.Instance.GetInstanceDungeonInfo();
		foreach (var (key, text3) in varType2VarNameMap)
		{
			BehaviorTreeVarMap[key] = text3;
			if (!TempTreeVarDelegateMap.TryGetValue(key, out HashSet<TTreeVarUpdateDelegate> value) || instanceDungeonInfo == null || instanceDungeonInfo.Tree == null)
			{
				continue;
			}
			foreach (TTreeVarUpdateDelegate item in value)
			{
				instanceDungeonInfo.Tree.AddTreeVarUpdateDelegate(text3, item);
				item(null, instanceDungeonInfo.Tree.GetTreeVarByKey(text3));
			}
			TempTreeVarDelegateMap.Remove(key);
		}
	}

	public VarDefinePb? GetBehaviorTreeVar(string varType)
	{
		if (!BehaviorTreeVarMap.TryGetValue(varType, out string value))
		{
			return null;
		}
		return InstanceDungeonModel.Instance.GetInstanceDungeonInfo()?.Tree?.GetTreeVarByKey(value);
	}

	public long GetBehaviorTreeVarToNumber(string varType)
	{
		VarDefinePb? behaviorTreeVar = GetBehaviorTreeVar(varType);
		if (behaviorTreeVar == null)
		{
			return 0L;
		}
		return behaviorTreeVar.Int;
	}

	public void AddTreeVarUpdateDelegate(string varType, TTreeVarUpdateDelegate @delegate)
	{
		InstanceDungeonInfo instanceDungeonInfo = InstanceDungeonModel.Instance.GetInstanceDungeonInfo();
		if (instanceDungeonInfo != null && instanceDungeonInfo.Tree != null)
		{
			if (BehaviorTreeVarMap.TryGetValue(varType, out string value))
			{
				instanceDungeonInfo.Tree.AddTreeVarUpdateDelegate(value, @delegate);
			}
			else
			{
				SaveTempTreeVarDelegate(varType, @delegate);
			}
		}
	}

	public void RemoveTreeVarUpdateDelegate(string varType, TTreeVarUpdateDelegate @delegate)
	{
		InstanceDungeonInfo instanceDungeonInfo = InstanceDungeonModel.Instance.GetInstanceDungeonInfo();
		if (instanceDungeonInfo != null && instanceDungeonInfo.Tree != null)
		{
			if (BehaviorTreeVarMap.TryGetValue(varType, out string value))
			{
				instanceDungeonInfo.Tree.RemoveTreeVarUpdateDelegate(value, @delegate);
			}
			else
			{
				RemoveTempTreeVarDelegate(varType, @delegate);
			}
		}
	}

	private void SaveTempTreeVarDelegate(string varType, TTreeVarUpdateDelegate @delegate)
	{
		if (!TempTreeVarDelegateMap.TryGetValue(varType, out HashSet<TTreeVarUpdateDelegate> value))
		{
			value = (TempTreeVarDelegateMap[varType] = new HashSet<TTreeVarUpdateDelegate>());
		}
		value.Add(@delegate);
	}

	private void RemoveTempTreeVarDelegate(string varType, TTreeVarUpdateDelegate @delegate)
	{
		if (TempTreeVarDelegateMap.TryGetValue(varType, out HashSet<TTreeVarUpdateDelegate> value))
		{
			value.Remove(@delegate);
		}
	}
}
