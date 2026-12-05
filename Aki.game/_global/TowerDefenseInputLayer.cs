using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Core.Common;
using CSharpScript.Game.Input;
using UnrealEngine;

public class TowerDefenseInputLayer : InputLayer
{
	private bool IsInLongTimeUseItem;

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.TowerDefense;
	}

	public override SInputCommand? HandlePress(CSharpScript.Game.Input.EInputAction action, float time)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		switch (action)
		{
		case 4:
			ExecShootAction((EKSC_OperateType)0, time);
			return InputLayer.GetSwallowCommand();
		case 1:
		{
			FGameplayTag tagValue2 = default;
			return new SInputCommand
			{
				CommandType = TEnumAsByte<ECommandType>.op_Implicit(ECommandType.Jump),
				IntValue = 1,
				TagValue = tagValue2
			};
		}
		case 5:
		{
			FGameplayTag tagValue = default;
			return new SInputCommand
			{
				CommandType = TEnumAsByte<ECommandType>.op_Implicit(ECommandType.Sprint),
				IntValue = 1,
				TagValue = tagValue
			};
		}
		case 7:
			TriggerUseItemAction();
			return InputLayer.GetSwallowCommand();
		case 3:
			return null;
		default:
			return InputLayer.GetSwallowCommand();
		}
	}

	public override SInputCommand? HandleRelease(CSharpScript.Game.Input.EInputAction action, float time)
	{
		switch (action)
		{
		case 4:
			ExecShootAction((EKSC_OperateType)1, time);
			return InputLayer.GetSwallowCommand();
		case 7:
			ExecUseItemAction();
			return InputLayer.GetSwallowCommand();
		default:
			return InputLayer.GetSwallowCommand();
		}
	}

	public override SInputCommand? HandleHold(CSharpScript.Game.Input.EInputAction action, float time)
	{
		switch (action)
		{
		case 4:
			ExecShootAction((EKSC_OperateType)2, time);
			return InputLayer.GetSwallowCommand();
		case 7:
			CancelUseItemAction();
			return InputLayer.GetSwallowCommand();
		default:
			return InputLayer.GetSwallowCommand();
		}
	}

	private void ExecShootAction(EKSC_OperateType operateType, float time)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		TowerDefensePlayerController.HandleTowerDefenseCommit(operateType, time);
	}

	private void ExecUseItemAction()
	{
		if (!IsInLongTimeUseItem)
		{
			TowerDefensePlayerController.HandleUseItem();
		}
		IsInLongTimeUseItem = false;
	}

	private void TriggerUseItemAction()
	{
		IsInLongTimeUseItem = false;
	}

	private void CancelUseItemAction()
	{
		if (Info.Instance.IsInTouch())
		{
			IsInLongTimeUseItem = true;
		}
	}
}
