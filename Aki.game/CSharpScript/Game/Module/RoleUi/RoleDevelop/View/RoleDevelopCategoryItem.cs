using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopCategoryItem : GridProxyAbstract<RoleDevelopCategoryData>
{
	private enum EComponentType
	{
		Toggle,
		NameTxt,
		UpItem,
		FinishItem,
		ImproveItem
	}

	private RoleDevelopCategoryData Data;

	private Action<RoleDevelopCategoryData>? ToggleCallback;

	private Func<RoleDevelopCategoryData, bool>? CanExecuteCallback;

	public ERoleDevelopCategoryType CategoryType => Data.CategoryType;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
	}

	public override void OnSelected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)1, fireEvent, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, fireEvent, false, false);
	}

	public override void Refresh(RoleDevelopCategoryData data, bool isSelected, int gridIndex)
	{
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.CategoryName);
		RefreshHint(ERoleDevelopCategoryHintType.None);
		if (isSelected)
		{
			OnSelected(fireEvent: false);
		}
		else
		{
			OnDeselected(fireEvent: false);
		}
	}

	public void RefreshHint(ERoleDevelopCategoryHintType hintType)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(hintType == ERoleDevelopCategoryHintType.Finish);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(hintType == ERoleDevelopCategoryHintType.Upgrade);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(hintType == ERoleDevelopCategoryHintType.CanImprove);
		}
	}

	public override object GetKey(RoleDevelopCategoryData data, int gridIndex)
	{
		return data.CategoryType;
	}

	public void SetToggleCallback(Action<RoleDevelopCategoryData> callback)
	{
		ToggleCallback = callback;
	}

	public void SetCanExecuteCallback(Func<RoleDevelopCategoryData, bool> callback)
	{
		CanExecuteCallback = callback;
	}

	private bool OnCanExecuteChange()
	{
		return CanExecuteCallback?.Invoke(Data) ?? true;
	}

	private void OnClickToggle(EToggleState state)
	{
		ToggleCallback?.Invoke(Data);
	}
}
