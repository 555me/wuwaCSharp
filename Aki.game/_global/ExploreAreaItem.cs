using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ExploreAreaItem : UiPanelBase
{
	private enum EChildType
	{
		LocationSprite,
		TitleText,
		ProgressText,
		RedDotItem,
		ExtendToggle
	}

	private ExploreAreaViewData? Data;

	private Action<ExploreAreaItem, ExploreAreaViewData, bool>? OnSelectedCallback;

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
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnExtendToggleStateChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(4).CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
	}

	protected override void OnBeforeDestroy()
	{
		OnSelectedCallback = null;
		OnCanExecuteChangeCallback = null;
		((FScriptDelegate)GetExtendToggle(4).CanExecuteChange).Unbind();
	}

	private void OnExtendToggleStateChanged(EToggleState toggleState)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (OnSelectedCallback != null && Data != null)
		{
			bool arg = (int)GetExtendToggle(4).GetToggleState() == 1;
			OnSelectedCallback(this, Data, arg);
		}
	}

	public void Refresh(ExploreAreaViewData data)
	{
		Data = data;
		int areaId = data.AreaId;
		bool uIActive = MapUtil.GetWorldMapLevelOneAreaId() == areaId;
		int selectedAreaId = ExploreProgressModel.Instance.SelectedAreaId;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.NameId);
		GetText(2).SetText($"{Math.Floor(data.Progress)}%", true);
		GetItem(3).SetUIActive(false);
		((UUIItem)GetSprite(0)).SetUIActive(uIActive);
		SetSelected(selectedAreaId == areaId, bFireEvent: true);
	}

	private bool OnCanExecuteChange()
	{
		return OnCanExecuteChangeCallback?.Invoke() ?? true;
	}

	public void BindCanExecuteChange(Func<bool> onCanExecuteChange)
	{
		OnCanExecuteChangeCallback = onCanExecuteChange;
	}

	public void SetSelected(bool bSelected, bool bFireEvent = false)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(4);
		if (bSelected)
		{
			extendToggle.SetToggleState((EToggleState)1, bFireEvent, false, false);
		}
		else
		{
			extendToggle.SetToggleState((EToggleState)0, bFireEvent, false, false);
		}
	}

	public void BindOnSelected(Action<ExploreAreaItem, ExploreAreaViewData, bool> onSelectedCallback)
	{
		OnSelectedCallback = onSelectedCallback;
	}
}
