using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.LinkedItem;

[Config(0)]
public class LinkedItemConfig : ConfigBase
{
	private HashSet<int>? LinkedItemSet;

	private static LinkedItemConfig? _Instance;

	public static LinkedItemConfig Instance => _Instance;

	protected override bool OnClear()
	{
		LinkedItemSet = null;
		return true;
	}

	public bool IsLinkedItem(int itemId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (LinkedItemSet == null)
		{
			LinkedItemSet = new HashSet<int>();
			IReadOnlyList<CollaborativeContent> configList = ConfigCollaborativeContentAll.GetConfigList(true);
			if (configList != null)
			{
				foreach (CollaborativeContent item in configList)
				{
					CollaborativeContent current = item;
					LinkedItemSet.Add(current.Id);
				}
			}
		}
		return LinkedItemSet.Contains(itemId);
	}

	public bool ShouldHide(int itemId, bool isUnlocked)
	{
		if (IsLinkedItem(itemId))
		{
			return !isUnlocked;
		}
		return false;
	}

	public static LinkedItemConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new LinkedItemConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LinkedItemConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
