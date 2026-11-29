using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class CheckPlayerInputBehaviorNode : ChildQuestNodeBase
{
	private EPlayerButtonType ButtonType;

	private string? ActionName;

	public CheckPlayerInputBehaviorNode(int nodeId)
		: base(nodeId)
	{
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		if (!base.OnCreate(nodeConfig))
		{
			return false;
		}
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		IQuestCondition condition = val.Condition;
		ICheckPlayerInputCondition val2 = (ICheckPlayerInputCondition)(object)((condition is ICheckPlayerInputCondition) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		ICheckPlayerPressButton checkInput = val2.CheckInput;
		if (checkInput == null)
		{
			return false;
		}
		ButtonType = checkInput.ButtonType;
		EPlayerButtonType buttonType = ButtonType;
		if ((int)buttonType != 0)
		{
			if ((int)buttonType == 1)
			{
				ActionName = "玩法放弃";
			}
		}
		else
		{
			ActionName = "重新挑战";
		}
		return true;
	}

	protected override void AddEventsOnChildQuestStart()
	{
		base.AddEventsOnChildQuestStart();
		if (!string.IsNullOrEmpty(ActionName))
		{
			InputDistributeController.Instance.UnBindAction(ActionName, OnInputAction);
			InputDistributeController.Instance.BindAction(ActionName, OnInputAction);
			EventSystem.Instance.Add<string>(EEventName.ChallengeAgain, OnChallengeAgain);
			if (ActionName == "重新挑战")
			{
				Blackboard.AddTag(EBehaviorTreeTag.CanChallengeAgain);
			}
		}
	}

	protected override void RemoveEventsOnChildQuestEnd()
	{
		base.RemoveEventsOnChildQuestEnd();
		if (!string.IsNullOrEmpty(ActionName))
		{
			InputDistributeController.Instance.UnBindAction(ActionName, OnInputAction);
			EventSystem.Instance.Remove<string>(EEventName.ChallengeAgain, OnChallengeAgain);
			if (ActionName == "重新挑战")
			{
				Blackboard.RemoveTag(EBehaviorTreeTag.CanChallengeAgain);
			}
		}
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification ii)
	{
		if (actionType == InputDistributeDefine.EActionType.Release)
		{
			OnChallengeAgain(actionName);
		}
	}

	protected void OnChallengeAgain(string actionName)
	{
		if (!Submitting && !(ActionName != actionName))
		{
			SubmitNode();
		}
	}
}
