using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceCreateChangeBtnItem : UiPanelBase
{
	private static class EComponents
	{
		public const int ChangeBtn = 0;

		public const int ChangeText = 1;

		public const int ItemSelf = 2;
	}

	private int Index;

	public AdviceCreateChangeBtnItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnChangeBtn)) };
	}

	private void OnChangeBtn()
	{
		InitWordViewParam();
		UiManager.Instance.OpenView(EUiViewName.AdviceWordView);
	}

	private void InitWordViewParam()
	{
		AdviceModel instance = AdviceModel.Instance;
		instance.CurrentChangeWordType = EChangeWordType.Sentence;
		instance.CurrentSentenceWordMap.TryGetValue(Index, out var value);
		instance.CurrentSelectWordId = value;
		instance.CurrentPreSelectSentenceIndex = Index;
	}

	public void SetIndex(int index)
	{
		Index = index;
	}

	public void UpdateCurrentLineMode(ELineMode lineMode)
	{
		RefreshViewText(lineMode);
	}

	private void RefreshViewText(ELineMode lineMode)
	{
		if (lineMode == ELineMode.SingleLine)
		{
			LguiUtil.Instance.SetLocalText(GetText(1), "ChangeOneLineWord");
		}
		else if (Index == 0)
		{
			LguiUtil.Instance.SetLocalText(GetText(1), "ChangeFirstLineWord");
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(1), "ChangeLastLineWord");
		}
	}
}
