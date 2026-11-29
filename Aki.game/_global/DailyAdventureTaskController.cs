using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;

[Controller(0)]
public class DailyAdventureTaskController : UiControllerBase
{
	private static DailyAdventureTaskController? _Instance;

	public static DailyAdventureTaskController Instance => _Instance;

	public void TrackTaskByType(EDailyAdventureTaskJumpType type, string[] paramsList)
	{
		switch (type)
		{
		case EDailyAdventureTaskJumpType.Map:
		{
			List<int> list = new List<int>();
			foreach (string s in paramsList)
			{
				list.Add(int.Parse(s));
			}
			OpenAndTrackMap(list.ToArray());
			break;
		}
		case EDailyAdventureTaskJumpType.Role:
		{
			EUiTabViewName value = EUiTabViewName.DailyActivityTabView;
			if (paramsList != null && paramsList.Length >= 1)
			{
				value = (EUiTabViewName)paramsList[0];
			}
			JumpRoleRootView(value);
			break;
		}
		case EDailyAdventureTaskJumpType.SkipTask:
		{
			int skipTaskId = int.Parse(paramsList[0]);
			RunSkipTask(skipTaskId);
			break;
		}
		case EDailyAdventureTaskJumpType.Normal:
			break;
		}
	}

	private void OpenAndTrackMap(int[] markIdList)
	{
		int value = 0;
		if (markIdList.Length > 1)
		{
			value = (MapModel.Instance.IsConfigMarkIdUnlock(markIdList[0]) ? markIdList[0] : markIdList[1]);
		}
		WorldMapViewOpenParams data = new WorldMapViewOpenParams
		{
			MarkId = value,
			MarkType = EMarkType.None,
			OpenFogId = 0
		};
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
	}

	private void JumpRoleRootView(EUiTabViewName? tabViewName = null)
	{
		RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal, 0, new List<int>(), tabViewName);
	}

	private void RunSkipTask(int skipTaskId)
	{
		SkipTaskManager.RunByConfigId(skipTaskId);
	}

	public static DailyAdventureTaskController GetOrCreateInstance()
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
		_Instance = new DailyAdventureTaskController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DailyAdventureTaskController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
