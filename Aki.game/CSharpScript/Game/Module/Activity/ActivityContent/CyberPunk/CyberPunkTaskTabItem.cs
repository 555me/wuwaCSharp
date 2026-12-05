using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class CyberPunkTaskTabItem : GridProxyAbstract<CyberPunkTaskTabData>
{
	private static class ETabComponents
	{
		public const int TogTab = 0;

		public const int TogBgSprite = 1;

		public const int TxtTabName = 2;

		public const int PitchState = 3;

		public const int Red = 4;
	}

	private int TabId;

	public Action<int, CyberPunkTaskTabItem>? OnTabClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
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
		span2[num] = (0, new Action<EToggleState>(OnClickTab));
		BtnBindInfo = list2;
	}

	public override void Refresh(CyberPunkTaskTabData data, bool isSelected, int gridIndex)
	{
		TabId = data.TabId;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(isSelected);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(data.TabName, true);
		}
		BindRedDot();
	}

	private void BindRedDot()
	{
		UUIItem item = GetItem(4);
		if (item != null)
		{
			RedDotController.Instance.BindRedDot(ERedDotName.RedDotCyberPunkTaskTab, item, null, TabId);
		}
	}

	private void UnBindRedDot()
	{
		UUIItem item = GetItem(4);
		if (item != null)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotCyberPunkTaskTab, item, TabId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	public void SetRedDotVisible(bool visible)
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	public void SetSelected(bool selected, bool fireEvent = false)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(selected);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, false);
		}
		if (fireEvent)
		{
			OnTabClickCallback?.Invoke(TabId, this);
		}
	}

	public int GetTabId()
	{
		return TabId;
	}

	public void SetTabIconByTabId(int tabId)
	{
		string resourceId = $"SP_TogTabBg{tabId}";
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		if (!string.IsNullOrEmpty(resourcePath))
		{
			SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
		}
	}

	private void OnClickTab(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnTabClickCallback?.Invoke(TabId, this);
		}
	}
}
