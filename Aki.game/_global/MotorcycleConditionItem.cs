using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleConditionItem : GridProxyAbstract<IMotorLevelConditionData>
{
	private class EItemComponents
	{
		public const int PanelDone = 0;

		public const int PanelType1 = 1;

		public const int PanelType2 = 2;

		public const int SpriteGoing = 3;

		public const int Txt = 4;

		public const int ButtonType1 = 5;

		public const int SpriteDone = 6;

		public const int TxtGoing = 7;

		public const int ButtonType2 = 8;
	}

	private IMotorLevelConditionData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(ButtonJumpClick)),
			(8, new Action(ButtonJumpClick))
		};
	}

	public override void Refresh(IMotorLevelConditionData data, bool isSelected, int gridIndex)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		bool flag = data.AccessType == 1;
		bool flag2 = data.AccessType == 3;
		UUIText text = GetText(4);
		if (!StringUtils.IsEmpty(data.ConditionTextId))
		{
			text.ShowTextNew(data.ConditionTextId);
		}
		else
		{
			text.SetText("", true);
		}
		GetItem(1).SetUIActive(flag);
		GetItem(2).SetUIActive(!flag);
		GetItem(3).SetUIActive(true);
		GetItem(6).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(!flag2);
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(flag2);
	}

	private void ButtonJumpClick()
	{
		IMotorLevelConditionData? data = Data;
		if (data != null)
		{
			_ = data.AccessId;
			if (true && Data.AccessId > 0)
			{
				if (Data.AccessType == 3)
				{
					HelpController.Instance.OpenHelpById(Data.AccessId);
					return;
				}
				SkipTaskManager.RunByConfigId(Data.AccessId);
				UiManager.Instance.CloseView(EUiViewName.MotorcycleConditionView);
				return;
			}
		}
		IMotorLevelConditionData? data2 = Data;
		if (data2 != null)
		{
			_ = data2.RecommendQuestId;
			if (true && Data.RecommendQuestId > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, Data.RecommendQuestId);
				UiManager.Instance.CloseView(EUiViewName.MotorcycleConditionView);
			}
		}
	}
}
