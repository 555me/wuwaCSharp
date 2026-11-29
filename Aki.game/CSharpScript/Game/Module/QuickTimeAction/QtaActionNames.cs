using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.QuickTimeAction;

public class QtaActionNames
{
	[StaticVariableRuleIgnore]
	private static readonly List<string?> QtaActionsCache = new List<string>();

	private static void InitQtaActionNames()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (QtaActionsCache.Count != 0)
		{
			return;
		}
		IReadOnlyList<QteInputActionMapping> configList = ConfigQteInputActionMappingAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (QteInputActionMapping item in configList)
		{
			QteInputActionMapping current = item;
			while (QtaActionsCache.Count <= current.QteInputActionId)
			{
				QtaActionsCache.Add(null);
			}
			QtaActionsCache[current.QteInputActionId] = current.QteInputActionName;
		}
	}

	public static bool Has(int index)
	{
		InitQtaActionNames();
		if (index <= 0)
		{
			return false;
		}
		if (index < QtaActionsCache.Count)
		{
			return !string.IsNullOrEmpty(QtaActionsCache[index]);
		}
		return false;
	}

	public static string Get(int index)
	{
		InitQtaActionNames();
		if (index >= QtaActionsCache.Count || string.IsNullOrEmpty(QtaActionsCache[index]))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "[qta] 输入行为映射不存在", new ReadOnlySpan<(string, object)>(("index", (object)index)));
			return string.Empty;
		}
		return QtaActionsCache[index] ?? string.Empty;
	}
}
