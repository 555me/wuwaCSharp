using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;

public class UiInteractLogReport : IStaticVariableResetter
{
	private static UiInteractRouletteData? RouletteData;

	private static UiInteractChatData? ChatData;

	static UiInteractLogReport()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		RouletteData = new UiInteractRouletteData();
		ChatData = new UiInteractChatData();
	}

	public static void ResetStaticDefaultValue()
	{
		RouletteData = null;
		ChatData = null;
	}

	private static bool IsGamepadInteract()
	{
		return Info.Instance.IsInGamepad();
	}

	private static bool IsKeyboardInteract()
	{
		if (Info.Instance.IsInKeyBoard())
		{
			return LguiEventSystemManager.Instance.LguiEventSystemActor.IsInNavigationInputType();
		}
		return false;
	}

	private static bool IsMouseInteract()
	{
		if (Info.Instance.IsInKeyBoard())
		{
			return LguiEventSystemManager.Instance.LguiEventSystemActor.IsInPointerInputType();
		}
		return false;
	}

	public static void ReportSpaceKeyInteract(EUiInteractSpaceKeyType type)
	{
		if (!Info.Instance.IsInTouch())
		{
			if (IsGamepadInteract() || IsMouseInteract())
			{
				UiInteractSpaceKeyLogEvent uiInteractSpaceKeyLogEvent = new UiInteractSpaceKeyLogEvent();
				uiInteractSpaceKeyLogEvent.i_type = (int)type;
				uiInteractSpaceKeyLogEvent.i_status = 1;
				LogReportController.Instance.LogReport(uiInteractSpaceKeyLogEvent);
			}
			else if (IsKeyboardInteract())
			{
				UiInteractSpaceKeyLogEvent uiInteractSpaceKeyLogEvent2 = new UiInteractSpaceKeyLogEvent();
				uiInteractSpaceKeyLogEvent2.i_type = (int)type;
				uiInteractSpaceKeyLogEvent2.i_status = 2;
				LogReportController.Instance.LogReport(uiInteractSpaceKeyLogEvent2);
			}
		}
	}

	public static void RecordRouletteOpen()
	{
		if (!RouletteData.IsStart)
		{
			ShipTowerModel instance = ShipTowerModel.Instance;
			if (instance != null && instance.CheckInBattleShipTower())
			{
				RouletteData.TriggerOpen();
			}
		}
	}

	public static void RecordRouletteClose()
	{
		if (RouletteData.IsStart)
		{
			RouletteData.TriggerClose();
			UiInteractRouletteLogEvent uiInteractRouletteLogEvent = new UiInteractRouletteLogEvent();
			uiInteractRouletteLogEvent.i_old_count = RouletteData.OldRound;
			uiInteractRouletteLogEvent.i_new_count = RouletteData.NewRound;
			uiInteractRouletteLogEvent.i_inst_id = CreatureModel.Instance.GetInstanceId();
			uiInteractRouletteLogEvent.i_cost_time = RouletteData.DurationTime;
			uiInteractRouletteLogEvent.i_skill_id = RouletteData.UseSkillId;
			LogReportController.Instance.LogReport(uiInteractRouletteLogEvent);
		}
	}

	public static void RecordChatOpen()
	{
		if (!ChatData.IsStart)
		{
			ShipTowerModel instance = ShipTowerModel.Instance;
			if (instance != null && instance.CheckInBattleShipTower())
			{
				ChatData.TriggerOpen();
			}
		}
	}

	public static void RecordChatClose()
	{
		if (ChatData.IsStart)
		{
			ChatData.TriggerClose();
			UiInteractChatLogEvent uiInteractChatLogEvent = new UiInteractChatLogEvent();
			uiInteractChatLogEvent.i_old_count = ChatData.OldRound;
			uiInteractChatLogEvent.i_new_count = ChatData.NewRound;
			uiInteractChatLogEvent.i_inst_id = CreatureModel.Instance.GetInstanceId();
			uiInteractChatLogEvent.i_cost_time = ChatData.DurationTime;
			uiInteractChatLogEvent.i_skill_id = ChatData.UseSkillId;
			LogReportController.Instance.LogReport(uiInteractChatLogEvent);
		}
	}
}
