using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.TDConfigMgr.Quest;
using UnrealEngine;

public class GeneralLogicTreeConfigUtil : Singleton
{
	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<EBtNode, bool> configNodesFilter;

	private static GeneralLogicTreeConfigUtil? _instance;

	public static GeneralLogicTreeConfigUtil Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GeneralLogicTreeConfigUtil();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void InitConfig(string dir, Action<string> singleFileLoaded)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<string> enumerator = UKuroStaticLibrary.GetFilesRecursive(dir, "*.json", true, false).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (UBlueprintPathsLibrary.FileExists(current))
				{
					string text = "";
					UKuroStaticLibrary.LoadFileToString(ref text, current);
					if (!string.IsNullOrEmpty(text))
					{
						singleFileLoaded(text);
					}
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public void BuildConfigIdIndex(string dir, string arrayPropertyName, Dictionary<int, string> idToFilePath)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<string> enumerator = UKuroStaticLibrary.GetFilesRecursive(dir, "*.json", true, false).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (!UBlueprintPathsLibrary.FileExists(current))
				{
					continue;
				}
				string text = "";
				UKuroStaticLibrary.LoadFileToString(ref text, current);
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				try
				{
					using JsonDocument jsonDocument = JsonDocument.Parse(text);
					if (!jsonDocument.RootElement.TryGetProperty(arrayPropertyName, out var value))
					{
						continue;
					}
					foreach (JsonElement item in value.EnumerateArray())
					{
						if (item.TryGetProperty("Id", out var value2) && value2.TryGetInt32(out var value3))
						{
							idToFilePath[value3] = current;
						}
					}
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)33, (ELogAuthor)19, "[GeneralLogicTreeConfigUtil.BuildConfigIdIndex] 解析配置文件失败", ex, default(ReadOnlySpan<(string, object)>));
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public bool LoadSingleFile(string filePath, Action<string> singleFileLoaded)
	{
		if (!UBlueprintPathsLibrary.FileExists(filePath))
		{
			return false;
		}
		string text = "";
		UKuroStaticLibrary.LoadFileToString(ref text, filePath);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		singleFileLoaded(text);
		return true;
	}

	public void InitBehaviorNodeConfig(Dictionary<int, Dictionary<int, IBtNode>> nodeConfig, int questId, IBehaviorTree tree)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (!nodeConfig.TryGetValue(questId, out Dictionary<int, IBtNode> value))
		{
			value = (nodeConfig[questId] = new Dictionary<int, IBtNode>());
		}
		Dictionary<int, IBtNode> dictionary2 = Quest.FlatBehaviorTree(tree);
		value.Clear();
		foreach (var (key, val2) in dictionary2)
		{
			if (configNodesFilter.TryGetValue(val2.Type, out var value2) && value2)
			{
				value[key] = val2;
			}
		}
	}

	public bool IsAlwaysFalseChildNode(long treeIncId, int? parentNodeId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		if (!parentNodeId.HasValue || parentNodeId.Value == 0)
		{
			return false;
		}
		BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		if (behaviorTree == null)
		{
			return false;
		}
		IBtNode nodeConfig = behaviorTree.GetNodeConfig(parentNodeId.Value);
		if (nodeConfig == null)
		{
			return false;
		}
		if ((int)nodeConfig.Type == 4)
		{
			return true;
		}
		return IsAlwaysFalseChildNode(treeIncId, nodeConfig.ParentNodeId);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		GeneralLogicTreeConfigUtil? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static GeneralLogicTreeConfigUtil()
	{
		configNodesFilter = new Dictionary<EBtNode, bool>
		{
			[(EBtNode)12] = true,
			[(EBtNode)13] = true,
			[(EBtNode)11] = true,
			[(EBtNode)2] = true,
			[(EBtNode)8] = true,
			[(EBtNode)0] = false,
			[(EBtNode)1] = true,
			[(EBtNode)3] = true,
			[(EBtNode)4] = true,
			[(EBtNode)6] = true,
			[(EBtNode)7] = true,
			[(EBtNode)9] = true,
			[(EBtNode)10] = true,
			[(EBtNode)5] = true
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
