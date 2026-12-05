using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.JoinTeam;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonGuideController : ControllerBase
{
	private static InstanceDungeonGuideController? _Instance;

	public static InstanceDungeonGuideController Instance => _Instance;

	protected override bool OnInit()
	{
		AddEvent();
		return true;
	}

	protected override bool OnClear()
	{
		RemoveEvent();
		return true;
	}

	private static void AddEvent()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
	}

	private static void RemoveEvent()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
	}

	public static void StartReplayGuide()
	{
		GuideModel.Instance.ClearAllGroup();
		CheckAndRunGuide();
	}

	private static void CheckAndRunGuide()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		int currentInstanceDungeonGuideType = InstanceDungeonGuideModel.Instance.GetCurrentInstanceDungeonGuideType();
		int currentInstanceDungeonGuideValue = InstanceDungeonGuideModel.Instance.GetCurrentInstanceDungeonGuideValue();
		switch ((EInstanceGuideType)currentInstanceDungeonGuideType)
		{
		case EInstanceGuideType.Role:
			JoinTeamController.Instance.OpenJoinTeamView(currentInstanceDungeonGuideValue);
			break;
		case EInstanceGuideType.Play:
			UiManager.Instance.OpenView(EUiViewName.InstanceDungeonGuideView);
			break;
		case EInstanceGuideType.Guide:
			if (!UiManager.Instance.IsViewShow(EUiViewName.GuideTutorialTipsView))
			{
				GuideController.Instance.TryStartGuide(currentInstanceDungeonGuideValue);
			}
			break;
		case EInstanceGuideType.RoleIntroduction:
			UiManager.Instance.OpenView(EUiViewName.RoleIntroductionView, currentInstanceDungeonGuideValue);
			break;
		case EInstanceGuideType.None:
			break;
		}
	}

	private static void OnWorldDone()
	{
		InstanceDungeonGuideModel.Instance.RefreshCurrentDungeonGuide();
		if (InstanceDungeonGuideModel.Instance.GetHaveGuide())
		{
			StartReplayGuide();
		}
	}

	public static bool GetHaveGuide()
	{
		return InstanceDungeonGuideModel.Instance.GetCurrentInstanceDungeonGuideType() != 0;
	}

	public static InstanceDungeonGuideController GetOrCreateInstance()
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
		_Instance = new InstanceDungeonGuideController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InstanceDungeonGuideController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
