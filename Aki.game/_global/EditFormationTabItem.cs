using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class EditFormationTabItem : CommonTabItemBase
{
	private class EEditFormationTabItem
	{
		public const int Icon = 0;

		public const int Toggle = 1;

		public const int RedDot = 2;

		public const int Transition = 3;

		public const int ItemTip = 4;
	}

	private ERedDotName? RedDotName;

	private readonly bool HasRedDot;

	public EditFormationTabItem(bool hasRedDot = true)
	{
		HasRedDot = hasRedDot;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		if (HasRedDot)
		{
			ComponentRegisterInfos.Add((2, typeof(UUIItem)));
		}
		ComponentRegisterInfos.Add((GetComponentIndex(3), typeof(UUIExtendToggleSpriteTransition)));
		ComponentRegisterInfos.Add((GetComponentIndex(4), typeof(UUIItem)));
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
		if (HasRedDot)
		{
			GetItem(2).SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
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

	public void ShowTeamBattleTips(bool isShow = true)
	{
		GetItem(GetComponentIndex(4)).SetUIActive(isShow);
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		UpdateTabIcon(data.Data?.GetIcon() ?? "");
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
		SetSpriteByPath(iconPath, GetSprite(0), setSize: false, null, RefreshTransition);
	}

	protected void RefreshTransition(bool result)
	{
		UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(GetComponentIndex(3));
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

	public void BindRedDot(ERedDotName redDotName, int uId = 0)
	{
		if (HasRedDot)
		{
			RedDotName = redDotName;
			if (RedDotName.HasValue)
			{
				RedDotController.Instance.BindRedDot(redDotName, GetItem(2), null, uId);
			}
		}
	}

	private int GetComponentIndex(int index)
	{
		if (HasRedDot || index <= 2)
		{
			return index;
		}
		return index - 1;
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
