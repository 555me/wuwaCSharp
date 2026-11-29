using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;

public class HoldingHandsInputLayer : InputLayer
{
	public double LongHoldLeaveTime = 1.0;

	private CharacterHoldingHandsComponent? HoldingHandsComp;

	private readonly Dictionary<EInputAction, bool> HoldingActionMap = new Dictionary<EInputAction, bool>();

	public void Init(CharacterHoldingHandsComponent holdingComp)
	{
		HoldingHandsComp = holdingComp;
		LongHoldLeaveTime = holdingComp.Params.LongPressDuration;
	}

	public override void Clear()
	{
		HoldingHandsComp = null;
		HoldingActionMap.Clear();
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.HoldingHands;
	}

	public bool GetIsHoldingHands()
	{
		return HoldingHandsComp.GetRoleState() != EHoldingHandsRoleState.None;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		if ((byte)action == 6)
		{
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	public override SInputCommand? HandleHold(EInputAction action, float time)
	{
		if ((byte)action == 6)
		{
			if (GetIsHoldingHands())
			{
				if (!HoldingActionMap.ContainsKey(action))
				{
					EventSystem.Instance.Emit(EEventName.SkillLongPressStart, action);
				}
				if ((double)time > LongHoldLeaveTime)
				{
					HoldingHandsComp?.ReleaseAllHands("长按技能键", lerp: true);
					EventSystem.Instance.Emit(EEventName.SkillLongPressEnd, action);
				}
				HoldingActionMap[action] = true;
			}
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		HoldingActionMap.Remove(action);
		if ((byte)action == 6)
		{
			EventSystem.Instance.Emit(EEventName.SkillLongPressEnd, action);
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	public bool IsHoldingAction(EInputAction action)
	{
		return HoldingActionMap.ContainsKey(action);
	}
}
