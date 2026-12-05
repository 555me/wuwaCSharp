using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.InputView;

public class CommonSearchComponent : UiPanelBase
{
	private enum ECompDefine
	{
		InputTextComp,
		SearchButton,
		ClearButton
	}

	private UUITextInputComponent? InputText;

	private UUIButtonComponent? SearchButton;

	private UUIButtonComponent? ClearButton;

	private bool IsDeleteState;

	private Action<string> SearchFunction;

	private Action ClearFunction;

	public CommonSearchComponent(UUIItem uiItem, Action<string> SearchFunction, Action ClearFunction)
	{
		this.SearchFunction = SearchFunction;
		this.ClearFunction = ClearFunction;
		IsDeleteState = false;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITextInputComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<bool>(ActiveInput));
		num++;
		span2[num] = (1, new Action(SearchClick));
		num++;
		span2[num] = (2, new Action(ClearClick));
		BtnBindInfo = list2;
	}

	private void ActiveInput(bool active)
	{
		if (active)
		{
			InputText.ActivateInputText();
		}
	}

	private void SearchClick()
	{
		string text = InputText.GetText();
		SearchFunction?.Invoke(text);
		ChangeSearchButtonState(isShowSearch: false);
		IsDeleteState = true;
	}

	private void ClearClick()
	{
		ResetSearch(isFire: true);
	}

	protected override void OnStart()
	{
		SearchButton = GetButton(1);
		ClearButton = GetButton(2);
		InputText = GetInputText(0);
		InputText.OnTextChange.Bind((Action<string>)RefreshButton);
		InputText.OnTextSubmit.Bind((Action<string>)((string _) =>
		{
			SearchClick();
		}));
		ResetSearch(isFire: false);
		ChangeSearchButtonState(isShowSearch: true);
		((UUISelectableComponent)SearchButton).SetSelfInteractive(false);
	}

	private void RefreshButton(string searchText)
	{
		if (StringUtils.IsEmpty(searchText))
		{
			ChangeSearchButtonState(isShowSearch: true);
			((UUISelectableComponent)SearchButton).SetSelfInteractive(false);
			ClearFunction?.Invoke();
			return;
		}
		if (IsDeleteState)
		{
			ChangeSearchButtonState(isShowSearch: true);
		}
		((UUISelectableComponent)SearchButton).SetSelfInteractive(true);
	}

	protected override void OnBeforeDestroy()
	{
		InputText = null;
		SearchButton = null;
		ClearButton = null;
	}

	private void ChangeSearchButtonState(bool isShowSearch)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)SearchButton).RootUIComp.Get().SetUIActive(isShowSearch);
		((ULGUIBehaviour)ClearButton).RootUIComp.Get().SetUIActive(!isShowSearch);
		IsDeleteState = !isShowSearch;
	}

	public void ResetSearch(bool isFire)
	{
		InputText.SetText("", isFire);
	}
}
