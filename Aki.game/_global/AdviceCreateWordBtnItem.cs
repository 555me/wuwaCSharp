using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceCreateWordBtnItem : UiPanelBase
{
	private static class EComponents
	{
		public const int WordBtn = 0;

		public const int WordText = 1;
	}

	private EActiveCreateWordType Type;

	private int Index;

	public AdviceCreateWordBtnItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBtn)) };
	}

	public void SetType(EActiveCreateWordType type)
	{
		Type = type;
	}

	public void SetIndex(int index)
	{
		Index = index;
	}

	private void OnClickBtn()
	{
		if (Type == EActiveCreateWordType.NormalWord)
		{
			InitSortWordViewParam();
			UiManager.Instance.OpenView(EUiViewName.AdviceSortWordView);
		}
		else
		{
			InitWordViewParam();
			UiManager.Instance.OpenView(EUiViewName.AdviceWordView);
		}
	}

	private void InitSortWordViewParam()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		AdviceModel instance = AdviceModel.Instance;
		if (instance.CurrentWordMap.TryGetValue(Index, out var value) && value > 0)
		{
			instance.CurrentSelectSortTypeId = AdviceConfig.Instance.GetAdviceWordType(value).GetValueOrDefault();
			instance.CurrentSelectSortWordId = value;
		}
		else
		{
			IReadOnlyList<AdviceWordType> adviceWordTypeConfigs = AdviceConfig.Instance.GetAdviceWordTypeConfigs();
			int num;
			if (adviceWordTypeConfigs == null || adviceWordTypeConfigs.Count <= 0)
			{
				num = 0;
			}
			else
			{
				AdviceWordType val = adviceWordTypeConfigs[0];
				num = val.Id;
			}
			int currentSelectSortTypeId = num;
			instance.CurrentSelectSortTypeId = currentSelectSortTypeId;
			instance.CurrentSelectSortWordId = -1;
		}
		instance.CurrentSelectWordIndex = Index;
	}

	private void InitWordViewParam()
	{
		AdviceModel instance = AdviceModel.Instance;
		instance.CurrentChangeWordType = EChangeWordType.Conjunction;
		instance.CurrentSelectWordId = instance.CurrentConjunctionId;
	}

	public void RefreshView()
	{
		RefreshWord();
	}

	private void RefreshWord()
	{
		if (Type == EActiveCreateWordType.NormalWord)
		{
			AdviceModel.Instance.CurrentWordMap.TryGetValue(Index, out var value);
			if (value > 0)
			{
				string adviceWordText = AdviceConfig.Instance.GetAdviceWordText(value);
				UUIText? text = GetText(1);
				if (text != null)
				{
					text.SetText(adviceWordText ?? "", true);
				}
			}
			else
			{
				LguiUtil.Instance.SetLocalText(GetText(1), "ChangeWord");
			}
			return;
		}
		int currentConjunctionId = AdviceModel.Instance.CurrentConjunctionId;
		if (currentConjunctionId > 0)
		{
			string adviceConjunctionText = AdviceConfig.Instance.GetAdviceConjunctionText(currentConjunctionId);
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText(adviceConjunctionText ?? "", true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(1), "ChangeWord");
		}
	}
}
