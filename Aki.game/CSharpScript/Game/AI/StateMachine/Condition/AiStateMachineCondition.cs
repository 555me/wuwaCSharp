using System.Text;
using Aki.Protocol;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.Utils.CombatStateMachine;
using Google.Protobuf;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineCondition : IAiStateMachineResource
{
	protected bool Inited;

	public AiStateMachineBase? Node;

	public AiStateMachineTransition? Transition;

	public AiStateMachineCondition? ParentCondition;

	public CombatStateMachineDefine.Fsm.Condition? ConditionData;

	public int? Index;

	public bool CheckForClient;

	public bool Reverse;

	public bool ResultSelf;

	public bool? LastResult;

	public bool HasTaskFinishCondition;

	public bool HasSignaled;

	public bool ResultServer;

	private bool Cleared;

	public bool Result => ResultSelf == !Reverse;

	public AiStateMachineCondition(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
	{
		Node = transition.Node;
		Transition = transition;
		ConditionData = condition;
		Reverse = condition.Reverse;
		Index = index;
		if (AiStateMachineGroup.ShouldCollectAsResourceHolder(this, OnClear, typeof(AiStateMachineCondition)))
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.RegisterResourceHolder(this);
		}
	}

	public virtual void ReleaseResource()
	{
		Clear();
	}

	public bool Init(AiStateMachineCondition? parentCondition = null)
	{
		CheckForClient = ConditionData.IsClient == true;
		Inited = OnInit(ConditionData);
		ParentCondition = parentCondition;
		return Inited;
	}

	protected virtual bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		return true;
	}

	public void Enter()
	{
		LastResult = null;
		OnEnter();
	}

	protected virtual void OnEnter()
	{
	}

	public void Exit()
	{
		LastResult = null;
		OnExit();
	}

	protected virtual void OnExit()
	{
	}

	public void Tick()
	{
		OnTick();
		if (CanReqFsmConditionPass())
		{
			ReqFsmConditionPass();
		}
		LastResult = Result;
	}

	protected bool CanReqFsmConditionPass()
	{
		if (!Node.RootNode.IsAnimStateMachine && CheckForClient)
		{
			return Result != LastResult;
		}
		return false;
	}

	protected void ReqFsmConditionPass()
	{
		FsmConditionPassPush val = FsmConditionPassPush.Create();
		val.FsmId = Node.RootNode.Uuid;
		val.FromState = Transition.From;
		val.ToState = Transition.To;
		val.ConditionIndex = Index.Value;
		val.Value = Result;
		CombatNet.Instance.Send((EPushMessageId)17131, Node.Entity, (IMessage)(object)val);
	}

	protected virtual void OnTick()
	{
	}

	public void Clear()
	{
		if (!Cleared)
		{
			Cleared = true;
			OnClear();
			Node = null;
			Transition = null;
			ConditionData = null;
			ParentCondition = null;
		}
	}

	protected virtual void OnClear()
	{
	}

	public virtual void HandleServerDebugInfo(RepeatedField<bool> conditions)
	{
		ResultServer = conditions[Index.Value];
	}

	public virtual void OnSignaled()
	{
	}

	public void Signaled()
	{
		if (CharacterStateMachineNewComponent.EventDrivenOn && CheckForClient)
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.StateMachineNew, Node?.Entity, "Signaled", ("condition", (object)ConditionData.Name));
			HasSignaled = true;
			if (CanReqFsmConditionPass())
			{
				ReqFsmConditionPass();
			}
			LastResult = Result;
			if (ParentCondition != null)
			{
				ParentCondition.OnSignaled();
			}
			else if (Result)
			{
				Node?.TrySwitch(Transition.To);
			}
		}
	}

	protected virtual bool RegisterEvents()
	{
		return CharacterStateMachineNewComponent.EventDrivenOn;
	}

	protected virtual bool UnregisterEvents()
	{
		return CharacterStateMachineNewComponent.EventDrivenOn;
	}

	public virtual void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
		StringBuilder stringBuilder = outBuilder;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder);
		handler.AppendLiteral("[");
		handler.AppendFormatted(Result ? "Y" : "N");
		handler.AppendLiteral(" ");
		stringBuilder2.Append(ref handler);
		stringBuilder = outBuilder;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(1, 1, stringBuilder);
		handler.AppendFormatted(ResultServer ? "Y" : "N");
		handler.AppendLiteral(" ");
		stringBuilder3.Append(ref handler);
		stringBuilder = outBuilder;
		StringBuilder stringBuilder4 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder);
		handler.AppendFormatted(CheckForClient ? "C" : "S");
		handler.AppendLiteral("] ");
		stringBuilder4.Append(ref handler);
		if (Reverse)
		{
			outBuilder.Append("[取反] ");
		}
		stringBuilder = outBuilder;
		StringBuilder stringBuilder5 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(0, 1, stringBuilder);
		handler.AppendFormatted(ConditionData.Name);
		stringBuilder5.Append(ref handler);
	}
}
