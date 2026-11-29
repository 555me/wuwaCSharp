using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class UiNavigationUtil : IStaticVariableResetter
{
	public static int IncId;

	static UiNavigationUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static string GetFullPathOfActor(AActor? actor)
	{
		if (actor == null)
		{
			return "null";
		}
		string result = "";
		ULGUIBPLibrary.GetFullPathOfActor((UObject)(object)GlobalData.World, actor, ref result);
		return result;
	}

	public static void CreateStaticDefaultValue()
	{
		IncId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		IncId = 0;
	}

	public static IReadOnlyList<string> GetKeyNameListByConfig(HotKeyMap config)
	{
		string actionName = config.ActionName;
		string axisName = config.AxisName;
		if (!string.IsNullOrEmpty(actionName))
		{
			(IReadOnlyList<string>, bool)? platformKeyNameDataByActionName = UiNavigationModel.Instance.GetPlatformKeyNameDataByActionName(actionName);
			if (platformKeyNameDataByActionName.HasValue)
			{
				if (!platformKeyNameDataByActionName.Value.Item2)
				{
					return new _003C_003Ez__ReadOnlySingleElementList<string>(platformKeyNameDataByActionName.Value.Item1[0]);
				}
				return platformKeyNameDataByActionName.Value.Item1;
			}
		}
		else if (!string.IsNullOrEmpty(axisName))
		{
			IReadOnlyList<string> platformKeyNameListByAxisName = UiNavigationModel.Instance.GetPlatformKeyNameListByAxisName(axisName);
			if (platformKeyNameListByAxisName == null)
			{
				return Array.Empty<string>();
			}
			return new _003C_003Ez__ReadOnlySingleElementList<string>(platformKeyNameListByAxisName[0]);
		}
		return Array.Empty<string>();
	}
}
