using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiNavigation;

public class UiNavigationGlobalData : IStaticVariableResetter
{
	public static bool NeedCalculateCurrentPanel;

	public static int NeedRefreshPanelId;

	public static bool IsAllowCrossNavigationGroup;

	public static bool IsAllowLoopScrollInteractHighlight;

	public static bool VisionReplaceViewFindDefault;

	private static HashSet<string>? BlockListenerFocusTagList;

	private static int ListenerInstanceId;

	public static bool IsBlockNavigation
	{
		get
		{
			if (BlockListenerFocusTagList.Count <= 0 && !BlackScreenController.Instance.IsBlackScreenActive())
			{
				return UiLayer.Instance.IsInMask();
			}
			return true;
		}
	}

	static UiNavigationGlobalData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static int GetListenerInstanceId()
	{
		return ++ListenerInstanceId;
	}

	public static void AddBlockListenerFocusTag(string tag)
	{
		Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "添加禁止切换导航对象标签", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
		BlockListenerFocusTagList.Add(tag);
	}

	public static void DeleteBlockListenerFocusTag(string tag)
	{
		Log.Instance.Info((ELogModule)152, (ELogAuthor)10, "移除禁止切换导航对象标签", new ReadOnlySpan<(string, object)>(("标签", (object)tag)));
		BlockListenerFocusTagList.Remove(tag);
	}

	public static void ClearBlockListener()
	{
		BlockListenerFocusTagList.Clear();
	}

	public static void CreateStaticDefaultValue()
	{
		BlockListenerFocusTagList = new HashSet<string>();
	}

	public static void ResetStaticDefaultValue()
	{
		NeedCalculateCurrentPanel = false;
		NeedRefreshPanelId = 0;
		IsAllowCrossNavigationGroup = false;
		IsAllowLoopScrollInteractHighlight = false;
		VisionReplaceViewFindDefault = true;
		ListenerInstanceId = 0;
		BlockListenerFocusTagList = null;
	}
}
