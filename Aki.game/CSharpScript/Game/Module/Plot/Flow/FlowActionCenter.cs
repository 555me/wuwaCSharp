using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.FlowActions;

namespace CSharpScript.Game.Module.Plot.Flow;

public class FlowActionCenter : ControllerAssistantBase
{
	private readonly Dictionary<EAction, FlowAction> FlowActionMap = new Dictionary<EAction, FlowAction>();

	protected override void OnInit()
	{
		InitActions();
	}

	protected override void OnDestroy()
	{
		FlowActionMap.Clear();
	}

	private void InitActions()
	{
		InitAction((EAction)87, () => new FlowActionShowTalk());
		InitAction((EAction)20, () => new FlowActionChangeState());
		InitAction((EAction)32, () => new FlowActionFinishState());
		InitAction((EAction)39, () => new FlowActionJumpTalk());
		InitAction((EAction)33, () => new FlowActionFinishTalk());
		InitAction((EAction)64, () => new FlowActionPlaySequenceData());
		InitAction((EAction)81, () => new FlowActionSetPlotMode());
		InitAction((EAction)85, () => new FlowActionShowCenterText());
		InitAction((EAction)78, () => new FlowActionSetHeadIconVisible());
		InitAction((EAction)93, () => new FlowActionWait());
		InitAction((EAction)57, () => new FlowActionPlayMovie());
		InitAction((EAction)17, () => new FlowActionChangeInteractOptionText(), isAutoFinished: true);
		InitAction((EAction)185, () => new FlowActionFadeInScreen());
		InitAction((EAction)186, () => new FlowActionFadeOutScreen());
		InitAction((EAction)179, () => new FlowActionBeginFlowTemplate());
		InitAction((EAction)181, () => new FlowActionSetFlowTemplate());
		InitAction((EAction)183, () => new FlowActionCloseFlowTemplate());
		InitAction((EAction)118, () => new FlowActionSetPlayerPos());
		InitAction((EAction)5, () => new FlowActionAwakeEntity());
		InitAction((EAction)25, () => new FlowActionDestroyEntity());
		InitAction((EAction)52, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)208, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)10, () => new FlowActionCameraLookAt());
		InitAction((EAction)68, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)67, () => new FlowActionAddPlayBubble(), isAutoFinished: true);
		InitAction((EAction)201, () => new FlowActionSetCameraAnim(), isAutoFinished: true);
		InitAction((EAction)146, () => new FlowActionTakePlotPhoto());
		InitAction((EAction)4, () => new FlowActionSetTime(), isAutoFinished: true);
		InitAction((EAction)213, () => new FlowActionHideByRangeInFlow(), isAutoFinished: true);
		InitAction((EAction)214, () => new FlowActionShowAllHidedGroupInFlow(), isAutoFinished: true);
		InitAction((EAction)217, () => new FlowActionChangeActorTalker(), isAutoFinished: true);
		InitAction((EAction)222, () => new FlowActionServerAction());
		InitAction((EAction)94, () => new FlowActionModifyEntityDecoration(), isAutoFinished: true);
		InitAction((EAction)223, () => new FlowActionLockTodTime(), isAutoFinished: true);
		InitAction((EAction)224, () => new FlowActionServerAction());
		InitAction((EAction)114, () => new FlowActionOpenQuestChapterView());
		InitAction((EAction)49, () => new FlowActionOpenSystemBoard());
		InitAction((EAction)376, () => new FlowActionPhoneSystemInteract());
		InitAction((EAction)15, () => new FlowActionChangeEntityState());
		InitAction((EAction)99, () => new FlowActionUnlockEntity(), isAutoFinished: true);
		InitAction((EAction)225, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)227, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)242, () => new FlowActionChangeEntityPerformanceState(), isAutoFinished: true);
		InitAction((EAction)121, () => new FlowActionChangeEntitySelfState(), isAutoFinished: true);
		InitAction((EAction)75, () => new FlowActionSetEntityVisible());
		InitAction((EAction)232, () => new FlowActionChangeFormation());
		InitAction((EAction)233, () => new FlowActionChangeFormation());
		InitAction((EAction)189, () => new FlowActionChangeFormation());
		InitAction((EAction)192, () => new FlowActionChangeFormation());
		InitAction((EAction)107, () => new FlowActionServerAction(), isAutoFinished: true);
		InitAction((EAction)218, () => new FlowActionSwitchSubLevels());
		InitAction((EAction)142, () => new FlowActionLeisureInteract());
		InitAction((EAction)264, () => new FlowActionPlaySpine(), isAutoFinished: true);
		InitAction((EAction)317, () => new FlowActionSetAudioState(), isAutoFinished: true);
		InitAction((EAction)177, () => new FlowActionStopUiScreenEffect(), isAutoFinished: true);
		InitAction((EAction)215, () => new FlowActionOpenSimpleGameplay());
		InitAction((EAction)348, () => new FlowActionSetNpcGroupPerform());
		InitAction((EAction)266, () => new FlowActionChangeTrapDefenseMiniMap(), isAutoFinished: true);
		InitAction((EAction)120, () => new FlowActionPreEnableSubLevel());
		InitAction((EAction)143, () => new FlowActionNpcLeisureInteract(), isAutoFinished: true);
		InitAction((EAction)290, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)364, () => new FlowActionGiantToggleModel());
		InitAction((EAction)365, () => new FlowActionGiantTriggerResponse());
		InitAction((EAction)395, () => new FlowActionAvgPlayRoleAction(), isAutoFinished: true);
		InitAction((EAction)396, () => new FlowActionAvgMoveRole());
		InitAction((EAction)397, () => new FlowActionAvgFocusRole(), isAutoFinished: true);
		InitAction((EAction)398, () => new FlowActionAvgShakeUi(), isAutoFinished: true);
	}

	private void InitAction(EAction type, Func<FlowActionBase> actionFactory, bool isAutoFinished = false)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!FlowActionMap.ContainsKey(type))
		{
			FlowAction flowAction = new FlowAction();
			flowAction.Init(type, actionFactory, isAutoFinished);
			FlowActionMap.Add(type, flowAction);
		}
	}

	public FlowAction? GetFlowAction(EAction type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return FlowActionMap.GetValueOrDefault(type);
	}
}
