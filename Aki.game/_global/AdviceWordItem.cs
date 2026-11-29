using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceWordItem : UiPanelBase
{
	private static class EAdviceWordItemComponents
	{
		public const int Toggle = 0;

		public const int Text = 1;

		public const int SelectItem = 2;
	}

	private int WordId;

	public AdviceWordItem(UUIItem uiItem)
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
		bool uIActive = AdviceModel.Instance.CurrentSelectSortWordId == WordId;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshShowInfo()
	{
		string adviceWordText = AdviceConfig.Instance.GetAdviceWordText(WordId);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(adviceWordText ?? "", true);
		}
	}

	private void ButtonClick(EToggleState state)
	{
		if (AdviceModel.Instance.PreSelectSortWordId != WordId)
		{
			AdviceModel.Instance.PreSelectSortWordId = WordId;
			EventSystem.Instance.Emit(EEventName.OnClickAdviceSortWord);
		}
	}

	private void RefreshToggleView()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		EToggleState toggleState = GetExtendToggle(0).ToggleState;
		EToggleState val = (EToggleState)((WordId == AdviceModel.Instance.PreSelectSortWordId) ? 1 : 0);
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
