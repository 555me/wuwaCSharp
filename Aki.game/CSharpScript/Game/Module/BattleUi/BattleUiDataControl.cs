using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.BattleUi;

[Controller(0)]
public class BattleUiDataControl : UiControllerBase
{
	private static BattleUiDataControl? _Instance;

	public static BattleUiDataControl Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add<GeneralContext, ChildQuestNodeProgress>(EEventName.OnLogicTreeNodeProgressChange, OnLogicTreeNodeProgressChange);
		EventSystem.Instance.Add<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeNodeStatusChange, OnLogicTreeNodeStatusChange);
		EventSystem.Instance.Add<long, ETreeRemoveReason>(EEventName.OnGeneralLogicTreeRemove, OnGeneralLogicTreeRemove);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		EventSystem.Instance.Remove(EEventName.OnLogicTreeNodeProgressChange, (Delegate)new Action<GeneralContext, ChildQuestNodeProgress>(OnLogicTreeNodeProgressChange));
		EventSystem.Instance.Remove(EEventName.OnLogicTreeNodeStatusChange, (Delegate)new Action<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(OnLogicTreeNodeStatusChange));
		EventSystem.Instance.Remove(EEventName.OnGeneralLogicTreeRemove, (Delegate)new Action<long, ETreeRemoveReason>(OnGeneralLogicTreeRemove));
		IReadOnlyList<string> actionNames = BattleUiModel.Instance.ExploreModeData.GetActionNames();
		InputDistributeController.Instance.UnBindActions(actionNames, OnInputAction);
	}

	private static void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.GuideFocusView))
		{
			BattleUiModel.Instance.ExploreModeData.UpdateGuidingState(isGuiding: true);
		}
	}

	private static void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.GuideFocusView))
		{
			BattleUiModel.Instance.ExploreModeData.UpdateGuidingState(isGuiding: false);
		}
	}

	private static void OnLogicTreeNodeProgressChange(GeneralContext context, ChildQuestNodeProgress progress)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		if (!(context is GeneralLogicTreeContext generalLogicTreeContext) || progress.MonsterCreator == null)
		{
			return;
		}
		IBtNode val = null;
		BtType btType = generalLogicTreeContext.BtType;
		if ((int)btType != 1)
		{
			if (btType - 2 <= 1)
			{
				val = LevelPlayModel.Instance.GetLevelPlayNodeConfig(generalLogicTreeContext.TreeConfigId, generalLogicTreeContext.NodeId);
			}
		}
		else
		{
			val = QuestNewModel.Instance.GetQuestNodeConfig(generalLogicTreeContext.TreeConfigId, generalLogicTreeContext.NodeId);
		}
		IChildQuestBtNode val2 = (IChildQuestBtNode)(object)((val is IChildQuestBtNode) ? val : null);
		if (val2 != null)
		{
			IQuestCondition condition = val2.Condition;
			IMonsterCreatorQuestCondition val3 = (IMonsterCreatorQuestCondition)(object)((condition is IMonsterCreatorQuestCondition) ? condition : null);
			if (val3 != null && val3.ShowMonsterMergedHpBar == true)
			{
				BattleUiModel.Instance.MergeHeadStateData.UpdateProgress(generalLogicTreeContext.TreeIncId, generalLogicTreeContext.NodeId, progress.MonsterCreator, val3.TidMonsterGroupName, val3.MonsterMergedHpBarSettings);
			}
		}
	}

	private static void OnLogicTreeNodeStatusChange(GeneralContext context, NodeStatus oldStatus, NodeStatus newStatus, ENodeStatusUpdateReason reason)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (context is GeneralLogicTreeContext generalLogicTreeContext && ((int)newStatus == 5 || (int)newStatus == 4 || (int)newStatus == 7))
		{
			BattleUiModel.Instance.MergeHeadStateData.RemoveNode(generalLogicTreeContext.TreeIncId, generalLogicTreeContext.NodeId);
		}
	}

	private static void OnGeneralLogicTreeRemove(long treeId, ETreeRemoveReason eTreeRemoveReason)
	{
		BattleUiModel.Instance.MergeHeadStateData.RemoveTree(treeId);
	}

	private static void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		BattleUiModel.Instance.ExploreModeData.InputAction(actionName, actionType == InputDistributeDefine.EActionType.Press);
	}

	public static BattleUiDataControl GetOrCreateInstance()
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
		_Instance = new BattleUiDataControl();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleUiDataControl()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
