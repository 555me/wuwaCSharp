using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class ActivityRegressTabItemPanel : CommonTabItemBase
{
	private class EComponents
	{
		public const int Icon = 0;

		public const int Toggle = 1;

		public const int RedDot = 2;

		public const int SprIcon = 3;

		public const int SprSubIcon = 4;

		public const int TxtName = 5;
	}

	protected ERedDotName? RedDotName;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggleSpriteTransition));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		GetExtendToggle(1).SetToggleState((EToggleState)0, false, false, false);
		GetItem(2).SetUIActive(false);
		((UUIItem)GetSprite(0)).SetUIActive(true);
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		if (data.Data != null)
		{
			UpdateTabIcon(data.Data.GetIcon() ?? string.Empty);
			UpdateTitle(data.Data.GetTitleData()?.TextId ?? string.Empty);
			UnBindRedDot();
			if (data.RedDotName.HasValue)
			{
				BindRedDot(data.RedDotName.Value, data.RedDotUid.GetValueOrDefault());
			}
		}
	}

	private void ToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectedCallBack(GridIndex);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SelectedCallBack(GridIndex);
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
		if (!string.IsNullOrEmpty(iconPath))
		{
			SetSpriteByPath(iconPath, GetSprite(0), setSize: false, null, RefreshTransition);
		}
	}

	public void UpdateTitle(string textId)
	{
		UUIText text = GetText(5);
		LguiUtil.Instance.SetLocalTextNew(text, textId);
	}

	protected void RefreshTransition(bool _)
	{
		UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(3);
		if (uiExtendToggleSpriteTransition != null)
		{
			uiExtendToggleSpriteTransition.SetAllStateSprite(((UUISpriteBase)GetSprite(0)).GetSprite());
		}
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState(state, bFire, false, false);
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(1);
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	protected override void OnClear()
	{
		UnBindRedDot();
	}

	public void BindRedDot(ERedDotName redDotName, int uId = 0)
	{
		RedDotName = redDotName;
		RedDotController.Instance.BindRedDot(redDotName, GetItem(2), null, uId);
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindRedDot(RedDotName.Value);
			RedDotName = null;
		}
	}
}
