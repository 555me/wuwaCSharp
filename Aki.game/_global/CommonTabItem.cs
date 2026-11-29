using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class CommonTabItem : CommonTabItemBase
{
	private class ECommonTabItem
	{
		public const int Icon = 0;

		public const int Toggle = 1;

		public const int RedDot = 2;

		public const int Transition = 3;
	}

	private Action? OnUndeterminedClick;

	protected ERedDotName? RedDotName;

	protected int? RedDotUid;

	protected bool NeedUnBindAll = true;

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		Action action = () =>
		{
			OnUndeterminedClick?.Invoke();
		};
		GetExtendToggle(1).OnUndeterminedClicked.Add(action);
		GetItem(2).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		if (NeedUnBindAll)
		{
			UnBindRedDot();
		}
		else
		{
			UnBindGivenUid(RedDotUid);
		}
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		UpdateTabIcon(data.Data?.GetIcon() ?? "");
		UnBindRedDot();
		NeedUnBindAll = data.NeedUnBindAllRedDot;
		if (data.RedDotName.HasValue)
		{
			RedDotUid = data.RedDotUid;
			BindRedDot(data.RedDotName.Value, data.RedDotUid);
			return;
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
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
		if (iconPath != "")
		{
			SetSpriteByPath(iconPath, GetSprite(0), setSize: false, null, RefreshTransition);
		}
	}

	protected void RefreshTransition(bool result)
	{
		UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(3);
		if (uiExtendToggleSpriteTransition != null)
		{
			uiExtendToggleSpriteTransition.SetAllStateSprite(((UUISpriteBase)GetSprite(0)).GetSprite());
		}
	}

	public void SetToggleStateForce(EToggleState state, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleStateForce(state, bFire, false, false);
	}

	public void SetCanClickWhenDisable(bool state)
	{
		((UUISelectableComponent)GetExtendToggle(1)).SetCanClickWhenDisable(state);
	}

	public void SetOnUndeterminedClick(Action call)
	{
		OnUndeterminedClick = call;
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

	public virtual void BindRedDot(ERedDotName redDotName, int? uId = 0)
	{
		RedDotName = redDotName;
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.BindRedDot(redDotName, GetItem(2), null, uId.GetValueOrDefault());
		}
	}

	public virtual void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindRedDot(RedDotName.Value);
			RedDotName = null;
		}
	}

	protected void UnBindGivenUid(int? uid = 0)
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(2), uid.GetValueOrDefault());
			RedDotName = null;
		}
	}

	public void SetRedDotState(bool bVisible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	public UUISprite GetIconSprite()
	{
		return GetSprite(0);
	}

	protected override void OnClear()
	{
		UnBindRedDot();
	}
}
