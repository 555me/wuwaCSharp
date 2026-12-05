using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceSentenceSelectItemContent : UiPanelBase
{
	private static class EAdviceSentenceSelectItemContentComponents
	{
		public const int Toggle = 0;

		public const int Text = 1;

		public const int SelectItem = 2;
	}

	private int WordId;

	public AdviceSentenceSelectItemContent(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(ButtonClick)) };
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnClickAdviceSortWord, (Action)OnClickAdviceSortWord);
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		}
	}

	private void OnClickAdviceSortWord()
	{
		RefreshView();
		RefreshToggleView();
	}

	private bool CanExecuteChange()
	{
		return AdviceModel.Instance.PreSelectSortWordId != WordId;
	}

	public void UpdateItem(int wordId)
	{
		WordId = wordId;
		RefreshView();
		RefreshShowInfo();
		RefreshToggleView();
	}

	private void RefreshView()
	{
		AdviceModel.Instance.CurrentPreSentenceWordMap.TryGetValue(AdviceModel.Instance.CurrentSentenceSelectIndex, out var value);
		bool uIActive = value == WordId;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshShowInfo()
	{
		string text = AdviceConfig.Instance.GetAdviceSentenceText(WordId)?.Replace("{}", "_") ?? "";
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private void ButtonClick(EToggleState state)
	{
		AdviceModel.Instance.CurrentPreSentenceWordMap.TryGetValue(AdviceModel.Instance.CurrentSentenceSelectIndex, out var value);
		if (value != WordId)
		{
			AdviceModel.Instance.CurrentPreSentenceWordMap[AdviceModel.Instance.CurrentSentenceSelectIndex] = WordId;
			EventSystem.Instance.Emit(EEventName.OnClickAdviceSortWord);
		}
	}

	private void RefreshToggleView()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		EToggleState toggleState = GetExtendToggle(0).ToggleState;
		AdviceModel.Instance.CurrentPreSentenceWordMap.TryGetValue(AdviceModel.Instance.CurrentSentenceSelectIndex, out var value);
		EToggleState val = (EToggleState)((WordId == value) ? 1 : 0);
		if (toggleState != val)
		{
			GetExtendToggle(0).SetToggleStateForce(val, false, false, false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnClickAdviceSortWord, (Action)OnClickAdviceSortWord);
	}
}
