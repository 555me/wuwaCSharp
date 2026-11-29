using System.Collections.Generic;
using System.Text;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionListenBeHit(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index) : AiStateMachineCondition(transition, condition, index)
{
	private bool NoHitAnimation;

	private readonly HashSet<EHitAnim> BeHitAnimSet = new HashSet<EHitAnim>();

	private int VisionCounterAttackId;

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Condition condition)
	{
		if (condition.CondListenBeHit.NoHitAnimation)
		{
			NoHitAnimation = true;
		}
		if (condition.CondListenBeHit.SoftKnock)
		{
			BeHitAnimSet.Add(EHitAnim.轻左);
			BeHitAnimSet.Add(EHitAnim.轻右);
			BeHitAnimSet.Add(EHitAnim.轻前);
			BeHitAnimSet.Add(EHitAnim.轻后);
		}
		if (condition.CondListenBeHit.HeavyKnock)
		{
			BeHitAnimSet.Add(EHitAnim.重左);
			BeHitAnimSet.Add(EHitAnim.重右);
			BeHitAnimSet.Add(EHitAnim.重前);
			BeHitAnimSet.Add(EHitAnim.重后);
			BeHitAnimSet.Add(EHitAnim.压制);
		}
		if (condition.CondListenBeHit.KnockUp)
		{
			BeHitAnimSet.Add(EHitAnim.击飞);
		}
		if (condition.CondListenBeHit.KnockDown)
		{
			BeHitAnimSet.Add(EHitAnim.击倒);
		}
		if (condition.CondListenBeHit.Parry)
		{
			BeHitAnimSet.Add(EHitAnim.被弹反);
		}
		if (condition.CondListenBeHit.BreakWeakness)
		{
			BeHitAnimSet.Add(EHitAnim.被破弱);
		}
		VisionCounterAttackId = condition.CondListenBeHit.VisionCounterAttackId;
		return true;
	}

	protected override void OnClear()
	{
		((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.UnregisterBeHitEvent(OnBeHit);
	}

	protected override void OnEnter()
	{
		ResultSelf = false;
		((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.RegisterBeHitEvent(OnBeHit);
	}

	protected override void OnExit()
	{
		ResultSelf = false;
		((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.UnregisterBeHitEvent(OnBeHit);
	}

	private void OnBeHit(bool hasBeHitAnim, EHitAnim beHitAnim, int visionCounterAttackId)
	{
		if (visionCounterAttackId > 0)
		{
			if (VisionCounterAttackId != visionCounterAttackId)
			{
				return;
			}
			ResultSelf = true;
		}
		if (hasBeHitAnim)
		{
			if (BeHitAnimSet.Contains(beHitAnim))
			{
				ResultSelf = true;
			}
		}
		else if (NoHitAnimation)
		{
			ResultSelf = true;
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		outBuilder.Append("监听受击\n");
	}
}
