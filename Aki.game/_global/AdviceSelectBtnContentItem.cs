using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class AdviceSelectBtnContentItem : UiPanelBase
{
	private static class EAdviceSelectBtnContentItemEnum
	{
		public const int Button = 0;

		public const int Text = 1;

		public const int Icon = 2;

		public const int DeleteButton = 3;
	}

	private AdviceSelectItemData? Data;

	public AdviceSelectBtnContentItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnChangeBtn)),
			(3, new Action(OnClickDeleteButton))
		};
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnSelectAdviceExpression, (Action)OnSelectExpression);
		EventSystem.Instance.Add(EEventName.OnSelectAdviceWord, (Action)RefreshWordText);
		EventSystem.Instance.Add(EEventName.OnChangeAdviceWord, (Action)RefreshWordConjunctionText);
	}

	private void RefreshWordText()
	{
		if (Data == null || (Data.GetIndex() != EAdviceSelectItemEnum.SelectWord1 && Data.GetIndex() != EAdviceSelectItemEnum.SelectWord2))
		{
			return;
		}
		int key = ((Data.GetIndex() != EAdviceSelectItemEnum.SelectWord1) ? 1 : 0);
		AdviceModel.Instance.CurrentWordMap.TryGetValue(key, out var value);
		if (value > 0)
		{
			string adviceWordText = AdviceConfig.Instance.GetAdviceWordText(value);
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(adviceWordText ?? "", true);
			}
			UUIText text2 = GetText(1);
			if (text2 != null)
			{
				((UUIItem)text2).useChangeColor = true;
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(1), "AdviceFunc_1");
			UUIText text3 = GetText(1);
			if (text3 != null)
			{
				((UUIItem)text3).useChangeColor = false;
			}
		}
	}

	private void RefreshWordConjunctionText()
	{
		if (Data == null || Data.GetIndex() != EAdviceSelectItemEnum.Conjunction)
		{
			return;
		}
		int currentConjunctionId = AdviceModel.Instance.CurrentConjunctionId;
		if (currentConjunctionId > 0)
		{
			string adviceConjunctionText = AdviceConfig.Instance.GetAdviceConjunctionText(currentConjunctionId);
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(adviceConjunctionText ?? "", true);
			}
			UUIText text2 = GetText(1);
			if (text2 != null)
			{
				((UUIItem)text2).useChangeColor = true;
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(1), "AdviceFunc_1");
			UUIText text3 = GetText(1);
			if (text3 != null)
			{
				((UUIItem)text3).useChangeColor = false;
			}
		}
	}

	private void OnSelectExpression()
	{
		RefreshExpressionSelectState();
		RefreshDeleteButton();
	}

	private void RefreshExpressionSelectState()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		int currentExpressionId = AdviceModel.Instance.CurrentExpressionId;
		AdviceSelectItemData? data = Data;
		if (data == null || data.GetIndex() != EAdviceSelectItemEnum.AddExpression)
		{
			return;
		}
		if (currentExpressionId != 0)
		{
			Nullable expressionConfig = ChatConfig.Instance.GetExpressionConfig(currentExpressionId);
			if (expressionConfig.HasValue)
			{
				UUIText? text = GetText(1);
				if (text != null)
				{
					ChatExpression value = expressionConfig.Value;
					text.ShowTextNew(value.Name);
				}
				UUIText text2 = GetText(1);
				if (text2 != null)
				{
					((UUIItem)text2).useChangeColor = true;
				}
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(1), "AdviceFunc_2");
			UUIText text3 = GetText(1);
			if (text3 != null)
			{
				((UUIItem)text3).useChangeColor = false;
			}
		}
	}

	private void OnClickDeleteButton()
	{
		AdviceModel.Instance.CurrentExpressionId = 0;
		RefreshDeleteButton();
		EventSystem.Instance.Emit(EEventName.OnSelectAdviceExpression);
	}

	private void OnChangeBtn()
	{
		if (Data != null)
		{
			AdviceModel.Instance.PreSelectAdviceItemId = (int)Data.GetIndex();
		}
		EventSystem.Instance.Emit(EEventName.OnClickAdviceSelectItem);
	}

	public void RefreshView(AdviceSelectItemData data)
	{
		Data = data;
		RefreshShowText();
		RefreshViewByType();
		RefreshSprite();
		RefreshWordText();
		RefreshWordConjunctionText();
		RefreshDeleteButton();
	}

	private void RefreshDeleteButton()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			if (Data.GetIndex() == EAdviceSelectItemEnum.AddExpression)
			{
				int currentExpressionId = AdviceModel.Instance.CurrentExpressionId;
				((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(currentExpressionId != 0);
			}
			else
			{
				((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(false);
			}
		}
	}

	private void RefreshViewByType()
	{
		AdviceSelectItemData? data = Data;
		if (data != null && data.GetIndex() == EAdviceSelectItemEnum.AddExpression)
		{
			RefreshExpressionSelectState();
		}
	}

	private void RefreshShowText()
	{
		if (Data != null)
		{
			EAdviceSelectItemEnum index = Data.GetIndex();
			string textTableId = "";
			switch (index)
			{
			case EAdviceSelectItemEnum.SelectWord1:
				textTableId = "AdviceFunc_1";
				break;
			case EAdviceSelectItemEnum.Conjunction:
				textTableId = "AdviceFunc_1";
				break;
			case EAdviceSelectItemEnum.SelectWord2:
				textTableId = "AdviceFunc_1";
				break;
			case EAdviceSelectItemEnum.ChangeWordBtn:
				textTableId = "AdviceFunc_3";
				break;
			case EAdviceSelectItemEnum.AddExpression:
				textTableId = "AdviceFunc_2";
				break;
			case EAdviceSelectItemEnum.AddOrDecreaseBtn:
				textTableId = ((AdviceModel.Instance.CurrentLineModel == ELineMode.SingleLine) ? "AdviceFunc_4" : "AdviceFunc_5");
				break;
			}
			LguiUtil.Instance.SetLocalText(GetText(1), textTableId);
		}
	}

	private void RefreshSprite()
	{
		if (Data != null)
		{
			EAdviceSelectItemEnum index = Data.GetIndex();
			string path = "";
			switch (index)
			{
			case EAdviceSelectItemEnum.SelectWord1:
				path = "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnOne.SP_AdviceBtnOne";
				break;
			case EAdviceSelectItemEnum.Conjunction:
				path = "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnTwo.SP_AdviceBtnTwo";
				break;
			case EAdviceSelectItemEnum.SelectWord2:
				path = "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnThree.SP_AdviceBtnThree";
				break;
			case EAdviceSelectItemEnum.ChangeWordBtn:
				path = "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnHuan.SP_AdviceBtnHuan";
				break;
			case EAdviceSelectItemEnum.AddExpression:
				path = "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnbiaoqing.SP_AdviceBtnbiaoqing";
				break;
			case EAdviceSelectItemEnum.AddOrDecreaseBtn:
				path = ((AdviceModel.Instance.CurrentLineModel == ELineMode.SingleLine) ? "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnJia.SP_AdviceBtnJia" : "/Game/Aki/UI/UIResources/UiAdvice/Atlas/SP_AdviceBtnJian.SP_AdviceBtnJian");
				break;
			}
			SetSpriteByPath(path, GetSprite(2), setSize: false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnSelectAdviceExpression, (Action)OnSelectExpression);
		EventSystem.Instance.Remove(EEventName.OnSelectAdviceWord, (Action)RefreshWordText);
		EventSystem.Instance.Remove(EEventName.OnChangeAdviceWord, (Action)RefreshWordConjunctionText);
	}
}
