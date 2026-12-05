using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceSentenceSelectItem : UiPanelBase
{
	private static class EAdviceWordTypeItemComponents
	{
		public const int Toggle = 0;

		public const int Texture = 1;

		public const int NotFoundActor = 2;

		public const int TextLv = 3;

		public const int TextName = 4;

		public const int CopyType = 5;
	}

	private int? SortType;

	public AdviceSentenceSelectItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		}
	}

	private bool CanExecuteChange()
	{
		return AdviceModel.Instance.CurrentSentenceSelectIndex != SortType;
	}

	public void UpdateItem(int id)
	{
		((FMulticastScriptDelegate)GetExtendToggle(0).OnStateChange).Clear();
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)ButtonClick);
		SortType = id;
		RefreshView();
		RefreshShowInfo();
	}

	private void RefreshView()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		EToggleState toggleState = GetExtendToggle(0).ToggleState;
		EToggleState val = (EToggleState)((AdviceModel.Instance.CurrentSentenceSelectIndex == SortType) ? 1 : 0);
		if (toggleState != val)
		{
			GetExtendToggle(0).SetToggleStateForce(val, false, false, false);
		}
	}

	private void RefreshShowInfo()
	{
		string textTableId = ((SortType == 0) ? "AdviceFirstSentence" : "AdviceSecondSentence");
		LguiUtil.Instance.SetLocalText(GetText(4), textTableId);
	}

	private void ButtonClick(EToggleState state)
	{
		if (AdviceModel.Instance.CurrentSentenceSelectIndex != SortType && SortType.HasValue)
		{
			AdviceModel.Instance.CurrentSentenceSelectIndex = SortType.Value;
			EventSystem.Instance.Emit(EEventName.OnClickAdviceSort);
		}
	}
}
