using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ExploreCountryItem : UiPanelBase
{
	private enum EChildType
	{
		TitleText,
		LockSprite,
		RedDotItem,
		ExtendToggle,
		LocationSprite
	}

	private ExploreAreaViewData Data;

	private Action<ExploreCountryItem, ExploreAreaViewData, EToggleState>? OnSelectedCallback;

	private Func<bool>? OnCanExecuteChangeCallback;

	public void Initialize(UUIItem uiItem)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		CreateByActorAsync(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnExtendToggleStateChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(3).CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
	}

	protected override void OnBeforeDestroy()
	{
		OnSelectedCallback = null;
		OnCanExecuteChangeCallback = null;
		((FScriptDelegate)GetExtendToggle(3).CanExecuteChange).Unbind();
	}

	private void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		OnSelectedCallback?.Invoke(this, Data, state);
	}

	public void Refresh(ExploreAreaViewData data)
	{
		Data = data;
		bool uIActive = AreaModel.Instance.GetAreaCountryId() == data.CountryId;
		int selectedCountryId = ExploreProgressModel.Instance.SelectedCountryId;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.NameId);
		((UUIItem)GetSprite(1)).SetUIActive(data.IsLock);
		GetItem(2).SetUIActive(false);
		((UUIItem)GetSprite(4)).SetUIActive(uIActive);
		SetSelected(selectedCountryId == data.CountryId);
	}

	public void SetSelected(bool bSelected)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(3);
		if (bSelected)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		else
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private bool OnCanExecuteChange()
	{
		return OnCanExecuteChangeCallback?.Invoke() ?? true;
	}

	public void BindCanExecuteChange(Func<bool> onCanExecuteChange)
	{
		GetExtendToggle(3).CanExecuteChange.Bind(onCanExecuteChange);
	}

	public void BindOnSelected(Action<ExploreCountryItem, ExploreAreaViewData, EToggleState> onSelectedCallback)
	{
		OnSelectedCallback = onSelectedCallback;
	}
}
