using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ActivityLinkageTabItem : GridProxyAbstract<ActivityLinkageTabData>
{
	private class EChildType
	{
		public const int ToggleRoot = 0;

		public const int TextureImage = 1;

		public const int TextTabName = 2;

		public const int ItemRedDot = 3;
	}

	private ActivityLinkageTabData? TabData;

	protected Action<int, ActivityLinkageTabData>? OnToggleCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UTexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, RefreshRedDot);
	}

	public override void Refresh(ActivityLinkageTabData tabData, bool isSelected, int gridIndex)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		TabData = tabData;
		Nullable config = ConfigActivityLinkageById.GetConfig(tabData.TabId, true);
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			ActivityLinkage value = config.Value;
			instance.SetLocalTextNew(text, value.TabName);
			value = config.Value;
			SetTextureByPath(value.SmallImage, GetTexture(1));
			RefreshRedDot();
		}
	}

	public void RefreshRedDot(int i = 0)
	{
		ActivityLinkageTabData? tabData = TabData;
		bool uIActive = tabData == null || !tabData.IsReceive;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new _003C_003Ef__AnonymousDelegate2<int>(RefreshRedDot));
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (OnToggleCallBack != null)
		{
			OnToggleCallBack(GridIndex, TabData);
		}
	}

	public void SetToggleCallBack(Action<int, ActivityLinkageTabData> callBack)
	{
		OnToggleCallBack = callBack;
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}
}
