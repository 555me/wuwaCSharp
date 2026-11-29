using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MechaListItem : GridProxyAbstract<int>
{
	private enum EComponent
	{
		Toggle,
		HeadSprite,
		LockSprite,
		LockPnl,
		EquipPnl,
		PreviewPnl
	}

	private int ModelId;

	private bool IsOwned;

	private Action<int>? OnClickCallback;

	private bool IsSelected;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		OnClickCallback = null;
	}

	public void SetClickCallback(Action<int> callback)
	{
		OnClickCallback = callback;
	}

	public override void Refresh(int modelId, bool isSelected, int gridIndex)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		ModelId = modelId;
		IsSelected = isSelected;
		IsOwned = MechaSystemModel.Instance.IsMechaOwned(modelId);
		Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(modelId);
		object obj;
		if (!mechaModelConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MechaModel valueOrDefault = mechaModelConfig.GetValueOrDefault();
			obj = valueOrDefault.IconSmall;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			text = null;
		}
		TrySetSpriteByPath(text, GetSprite(1), setSize: false);
		TrySetSpriteByPath(text, GetSprite(2), setSize: false);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!IsOwned);
		}
		bool uIActive = modelId == MechaSystemModel.Instance.GetDiyData().GetModelEquipped();
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
		RefreshSelectState();
	}

	public override void OnSelected(bool fireEvent)
	{
		IsSelected = true;
		RefreshSelectState();
	}

	public override void OnDeselected(bool fireEvent)
	{
		IsSelected = false;
		RefreshSelectState();
	}

	public override object GetKey(int modelId, int displayIndex)
	{
		return modelId;
	}

	private void RefreshSelectState()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(IsSelected ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(!IsSelected);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(IsSelected && !IsOwned);
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState == 1)
		{
			OnClickCallback?.Invoke(ModelId);
		}
	}
}
