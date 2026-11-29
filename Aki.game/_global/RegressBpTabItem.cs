using System;
using System.Collections.Generic;
using UnrealEngine;

internal class RegressBpTabItem : CommonTabItemBase
{
	private class ETabItemComponents
	{
		public const int Toggle = 0;

		public const int TxtType = 1;

		public const int PanelUp = 2;

		public const int PanelFinish = 3;

		public const int PanelRedDot = 4;
	}

	private ERedDotName? RedDotName;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(ToggleClick)) };
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		GetText(1).ShowTextNew(data.Data?.GetTitleData()?.TextId ?? "");
		UnBindRedDot();
		if (data.RedDotName.HasValue)
		{
			BindRedDot(data.RedDotName.Value, data.RedDotUid.GetValueOrDefault());
		}
	}

	public void BindRedDot(ERedDotName redDotName, int uId = 0)
	{
		RedDotName = redDotName;
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.BindRedDot(redDotName, GetItem(4), null, uId);
		}
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindRedDot(RedDotName.Value);
			RedDotName = null;
		}
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(state, bFire, false, false);
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(0);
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

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	protected override void OnClear()
	{
		UnBindRedDot();
	}
}
