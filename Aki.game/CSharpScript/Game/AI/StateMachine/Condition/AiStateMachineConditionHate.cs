using System;
using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Condition;

public class AiStateMachineConditionHate : AiStateMachineCondition
{
	public AiStateMachineConditionHate(AiStateMachineTransition transition, CombatStateMachineDefine.Fsm.Condition condition, int index)
		: base(transition, condition, index)
	{
	}

	protected override bool RegisterEvents()
	{
		if (base.RegisterEvents())
		{
			AiController? aiController = Node.AiController;
			object obj;
			if (aiController == null)
			{
				obj = null;
			}
			else
			{
				CharacterAiComponent? charAiDesignComp = aiController.CharAiDesignComp;
				obj = ((charAiDesignComp != null) ? ((EntityComponent)charAiDesignComp).Entity : null);
			}
			Entity val = (Entity)obj;
			AiController? summonerAiController = Node.SummonerAiController;
			object obj2;
			if (summonerAiController == null)
			{
				obj2 = null;
			}
			else
			{
				CharacterAiComponent? charAiDesignComp2 = summonerAiController.CharAiDesignComp;
				obj2 = ((charAiDesignComp2 != null) ? ((EntityComponent)charAiDesignComp2).Entity : null);
			}
			Entity val2 = (Entity)obj2;
			if (val != null && !EventSystem.Instance.HasWithTarget((object)val, EEventName.AiHateTargetChanged, (Delegate)new Action<int?, int?>(OnAiHateTargetChanged)))
			{
				EventSystem.Instance.AddWithTarget((object)val, EEventName.AiHateTargetChanged, (Delegate)new Action<int?, int?>(OnAiHateTargetChanged));
			}
			if (val2 != null && !EventSystem.Instance.HasWithTarget((object)val2, EEventName.AiHateTargetChanged, (Delegate)new Action<int?, int?>(OnAiHateTargetChanged)))
			{
				EventSystem.Instance.AddWithTarget((object)val2, EEventName.AiHateTargetChanged, (Delegate)new Action<int?, int?>(OnAiHateTargetChanged));
			}
			return true;
		}
		return false;
	}

	protected override bool UnregisterEvents()
	{
		if (base.UnregisterEvents())
		{
			AiController? aiController = Node.AiController;
			object obj;
			if (aiController == null)
			{
				obj = null;
			}
			else
			{
				CharacterAiComponent? charAiDesignComp = aiController.CharAiDesignComp;
				obj = ((charAiDesignComp != null) ? ((EntityComponent)charAiDesignComp).Entity : null);
			}
			Entity val = (Entity)obj;
			AiController? summonerAiController = Node.SummonerAiController;
			object obj2;
			if (summonerAiController == null)
			{
				obj2 = null;
			}
			else
			{
				CharacterAiComponent? charAiDesignComp2 = summonerAiController.CharAiDesignComp;
				obj2 = ((charAiDesignComp2 != null) ? ((EntityComponent)charAiDesignComp2).Entity : null);
			}
			Entity val2 = (Entity)obj2;
			if (val != null && EventSystem.Instance.HasWithTarget((object)val, EEventName.AiHateTargetChanged, (Delegate)new Action<int?, int?>(OnAiHateTargetChanged)))
			{
				EventSystem.Instance.RemoveWithTarget((object)val, EEventName.AiHateTargetChanged, (Delegate)new Action<int?, int?>(OnAiHateTargetChanged));
			}
			if (val2 != null && EventSystem.Instance.HasWithTarget((object)val2, EEventName.AiHateTargetChanged, (Delegate)new Action<int?, int?>(OnAiHateTargetChanged)))
			{
				EventSystem.Instance.RemoveWithTarget((object)val2, EEventName.AiHateTargetChanged, (Delegate)new Action<int?, int?>(OnAiHateTargetChanged));
			}
			return true;
		}
		return false;
	}

	private void CheckTargetImpl()
	{
		ResultSelf = Node.AiController.AiHateList.GetCurrentTarget() != null;
		if (ResultSelf && Node.SummonerAiController != null)
		{
			ResultSelf = Node.SummonerAiController.AiHateList.GetCurrentTarget() != null;
		}
	}

	protected override void OnTick()
	{
		CheckTargetImpl();
	}

	private void OnAiHateTargetChanged(int? newId, int? preId)
	{
		CheckTargetImpl();
		AiStateMachineBase? node = Node;
		if (node != null && ((StateMachineCommon<AiStateMachineGroup, string>)(object)node).Activated)
		{
			((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.TickStateMachine(Result, "AiStateMachineConditionHate", Node.Name);
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		base.ToString(outBuilder, depth);
		outBuilder.Append("有仇恨\n");
	}
}
