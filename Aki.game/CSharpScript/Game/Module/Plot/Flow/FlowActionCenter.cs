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
		InitAction((EAction)85, () => new FlowActionShowTalk());
		InitAction((EAction)20, () => new FlowActionChangeState());
		InitAction((EAction)32, () => new FlowActionFinishState());
		InitAction((EAction)39, () => new FlowActionJumpTalk());
		InitAction((EAction)33, () => new FlowActionFinishTalk());
		InitAction((EAction)62, () => new FlowActionPlaySequenceData());
		InitAction((EAction)79, () => new FlowActionSetPlotMode());
		InitAction((EAction)83, () => new FlowActionShowCenterText());
		InitAction((EAction)76, () => new FlowActionSetHeadIconVisible());
		InitAction((EAction)91, () => new FlowActionWait());
		InitAction((EAction)56, () => new FlowActionPlayMovie());
		InitAction((EAction)17, () => new FlowActionChangeInteractOptionText(), isAutoFinished: true);
		InitAction((EAction)181, () => new FlowActionFadeInScreen());
		InitAction((EAction)182, () => new FlowActionFadeOutScreen());
		InitAction((EAction)175, () => new FlowActionBeginFlowTemplate());
		InitAction((EAction)177, () => new FlowActionSetFlowTemplate());
		InitAction((EAction)179, () => new FlowActionCloseFlowTemplate());
		InitAction((EAction)114, () => new FlowActionSetPlayerPos());
		InitAction((EAction)5, () => new FlowActionAwakeEntity());
		InitAction((EAction)25, () => new FlowActionDestroyEntity());
		InitAction((EAction)51, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)204, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)10, () => new FlowActionCameraLookAt());
		InitAction((EAction)66, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)65, () => new FlowActionAddPlayBubble(), isAutoFinished: true);
		InitAction((EAction)197, () => new FlowActionSetCameraAnim(), isAutoFinished: true);
		InitAction((EAction)142, () => new FlowActionTakePlotPhoto());
		InitAction((EAction)4, () => new FlowActionSetTime(), isAutoFinished: true);
		InitAction((EAction)208, () => new FlowActionHideByRangeInFlow(), isAutoFinished: true);
		InitAction((EAction)209, () => new FlowActionShowAllHidedGroupInFlow(), isAutoFinished: true);
		InitAction((EAction)212, () => new FlowActionChangeActorTalker(), isAutoFinished: true);
		InitAction((EAction)217, () => new FlowActionServerAction());
		InitAction((EAction)218, () => new FlowActionLockTodTime(), isAutoFinished: true);
		InitAction((EAction)219, () => new FlowActionServerAction());
		InitAction((EAction)110, () => new FlowActionOpenQuestChapterView());
		InitAction((EAction)48, () => new FlowActionOpenSystemBoard());
		InitAction((EAction)371, () => new FlowActionPhoneSystemInteract());
		InitAction((EAction)15, () => new FlowActionChangeEntityState());
		InitAction((EAction)97, () => new FlowActionUnlockEntity(), isAutoFinished: true);
		InitAction((EAction)220, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)222, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)237, () => new FlowActionChangeEntityPerformanceState(), isAutoFinished: true);
		InitAction((EAction)117, () => new FlowActionChangeEntitySelfState(), isAutoFinished: true);
		InitAction((EAction)73, () => new FlowActionSetEntityVisible());
		InitAction((EAction)227, () => new FlowActionChangeFormation());
		InitAction((EAction)228, () => new FlowActionChangeFormation());
		InitAction((EAction)185, () => new FlowActionChangeFormation());
		InitAction((EAction)188, () => new FlowActionChangeFormation());
		InitAction((EAction)213, () => new FlowActionSwitchSubLevels());
		InitAction((EAction)138, () => new FlowActionLeisureInteract());
		InitAction((EAction)259, () => new FlowActionPlaySpine(), isAutoFinished: true);
		InitAction((EAction)312, () => new FlowActionSetAudioState(), isAutoFinished: true);
		InitAction((EAction)173, () => new FlowActionStopUiScreenEffect(), isAutoFinished: true);
		InitAction((EAction)210, () => new FlowActionOpenSimpleGameplay());
		InitAction((EAction)343, () => new FlowActionSetNpcGroupPerform());
		InitAction((EAction)261, () => new FlowActionChangeTrapDefenseMiniMap(), isAutoFinished: true);
		InitAction((EAction)116, () => new FlowActionPreEnableSubLevel());
		InitAction((EAction)139, () => new FlowActionNpcLeisureInteract(), isAutoFinished: true);
		InitAction((EAction)285, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)359, () => new FlowActionGiantToggleModel());
		InitAction((EAction)360, () => new FlowActionGiantTriggerResponse());
		InitAction((EAction)390, () => new FlowActionAvgPlayRoleAction(), isAutoFinished: true);
		InitAction((EAction)391, () => new FlowActionAvgMoveRole());
		InitAction((EAction)392, () => new FlowActionAvgFocusRole(), isAutoFinished: true);
		InitAction((EAction)393, () => new FlowActionAvgShakeUi(), isAutoFinished: true);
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
