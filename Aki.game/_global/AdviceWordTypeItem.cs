using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceWordTypeItem : UiPanelBase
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

	private int SortType;

	public AdviceWordTypeItem(UUIItem uiItem)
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
		EventSystem.Instance.Add(EEventName.OnClickAdviceSort, (Action)RefreshAdviceSort);
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		}
	}

	private void RefreshAdviceSort()
	{
		RefreshView();
	}

	private bool CanExecuteChange()
	{
		return AdviceModel.Instance.PreSelectSortTypeId != SortType;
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
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		EToggleState toggleState = GetExtendToggle(0).ToggleState;
		EToggleState val = (EToggleState)((AdviceModel.Instance.PreSelectSortTypeId == SortType) ? 1 : 0);
		if (toggleState != val)
		{
			GetExtendToggle(0).SetToggleStateForce(val, false, false, false);
		}
	}

	private void RefreshShowInfo()
	{
		string adviceTypeText = AdviceConfig.Instance.GetAdviceTypeText(SortType);
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(adviceTypeText ?? "", true);
		}
	}

	private void ButtonClick(EToggleState state)
	{
		if (AdviceModel.Instance.PreSelectSortTypeId != SortType)
		{
			AdviceModel.Instance.PreSelectSortTypeId = SortType;
			EventSystem.Instance.Emit(EEventName.OnClickAdviceSort);
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnClickAdviceSort, (Action)RefreshAdviceSort);
	}
}
