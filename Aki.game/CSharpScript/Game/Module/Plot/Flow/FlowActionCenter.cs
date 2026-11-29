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
		InitAction((EAction)86, () => new FlowActionShowTalk());
		InitAction((EAction)20, () => new FlowActionChangeState());
		InitAction((EAction)32, () => new FlowActionFinishState());
		InitAction((EAction)39, () => new FlowActionJumpTalk());
		InitAction((EAction)33, () => new FlowActionFinishTalk());
		InitAction((EAction)63, () => new FlowActionPlaySequenceData());
		InitAction((EAction)80, () => new FlowActionSetPlotMode());
		InitAction((EAction)84, () => new FlowActionShowCenterText());
		InitAction((EAction)77, () => new FlowActionSetHeadIconVisible());
		InitAction((EAction)92, () => new FlowActionWait());
		InitAction((EAction)57, () => new FlowActionPlayMovie());
		InitAction((EAction)17, () => new FlowActionChangeInteractOptionText(), isAutoFinished: true);
		InitAction((EAction)182, () => new FlowActionFadeInScreen());
		InitAction((EAction)183, () => new FlowActionFadeOutScreen());
		InitAction((EAction)176, () => new FlowActionBeginFlowTemplate());
		InitAction((EAction)178, () => new FlowActionSetFlowTemplate());
		InitAction((EAction)180, () => new FlowActionCloseFlowTemplate());
		InitAction((EAction)115, () => new FlowActionSetPlayerPos());
		InitAction((EAction)5, () => new FlowActionAwakeEntity());
		InitAction((EAction)25, () => new FlowActionDestroyEntity());
		InitAction((EAction)52, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)205, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)10, () => new FlowActionCameraLookAt());
		InitAction((EAction)67, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)66, () => new FlowActionAddPlayBubble(), isAutoFinished: true);
		InitAction((EAction)198, () => new FlowActionSetCameraAnim(), isAutoFinished: true);
		InitAction((EAction)143, () => new FlowActionTakePlotPhoto());
		InitAction((EAction)4, () => new FlowActionSetTime(), isAutoFinished: true);
		InitAction((EAction)209, () => new FlowActionHideByRangeInFlow(), isAutoFinished: true);
		InitAction((EAction)210, () => new FlowActionShowAllHidedGroupInFlow(), isAutoFinished: true);
		InitAction((EAction)213, () => new FlowActionChangeActorTalker(), isAutoFinished: true);
		InitAction((EAction)218, () => new FlowActionServerAction());
		InitAction((EAction)219, () => new FlowActionLockTodTime(), isAutoFinished: true);
		InitAction((EAction)220, () => new FlowActionServerAction());
		InitAction((EAction)111, () => new FlowActionOpenQuestChapterView());
		InitAction((EAction)49, () => new FlowActionOpenSystemBoard());
		InitAction((EAction)372, () => new FlowActionPhoneSystemInteract());
		InitAction((EAction)15, () => new FlowActionChangeEntityState());
		InitAction((EAction)98, () => new FlowActionUnlockEntity(), isAutoFinished: true);
		InitAction((EAction)221, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)223, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)238, () => new FlowActionChangeEntityPerformanceState(), isAutoFinished: true);
		InitAction((EAction)118, () => new FlowActionChangeEntitySelfState(), isAutoFinished: true);
		InitAction((EAction)74, () => new FlowActionSetEntityVisible());
		InitAction((EAction)228, () => new FlowActionChangeFormation());
		InitAction((EAction)229, () => new FlowActionChangeFormation());
		InitAction((EAction)186, () => new FlowActionChangeFormation());
		InitAction((EAction)189, () => new FlowActionChangeFormation());
		InitAction((EAction)214, () => new FlowActionSwitchSubLevels());
		InitAction((EAction)139, () => new FlowActionLeisureInteract());
		InitAction((EAction)260, () => new FlowActionPlaySpine(), isAutoFinished: true);
		InitAction((EAction)313, () => new FlowActionSetAudioState(), isAutoFinished: true);
		InitAction((EAction)174, () => new FlowActionStopUiScreenEffect(), isAutoFinished: true);
		InitAction((EAction)211, () => new FlowActionOpenSimpleGameplay());
		InitAction((EAction)344, () => new FlowActionSetNpcGroupPerform());
		InitAction((EAction)262, () => new FlowActionChangeTrapDefenseMiniMap(), isAutoFinished: true);
		InitAction((EAction)117, () => new FlowActionPreEnableSubLevel());
		InitAction((EAction)140, () => new FlowActionNpcLeisureInteract(), isAutoFinished: true);
		InitAction((EAction)286, () => new FlowActionLevelSyncAction(), isAutoFinished: true);
		InitAction((EAction)360, () => new FlowActionGiantToggleModel());
		InitAction((EAction)361, () => new FlowActionGiantTriggerResponse());
		InitAction((EAction)391, () => new FlowActionAvgPlayRoleAction(), isAutoFinished: true);
		InitAction((EAction)392, () => new FlowActionAvgMoveRole());
		InitAction((EAction)393, () => new FlowActionAvgFocusRole(), isAutoFinished: true);
		InitAction((EAction)394, () => new FlowActionAvgShakeUi(), isAutoFinished: true);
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
