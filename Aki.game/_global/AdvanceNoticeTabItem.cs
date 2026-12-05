using System;
using System.Collections.Generic;
using UnrealEngine;

public class AdvanceNoticeTabItem : CommonTabItemBase
{
	private class EComponentDefine
	{
		public const int TabIconSprite = 0;

		public const int ItemToggle = 1;

		public const int RedDotItem = 2;

		public const int TabIconTransition = 3;

		public const int SubIconSprite = 4;

		public const int TabNameText = 5;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIExtendToggleSpriteTransition)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(ToggleClick)) };
	}

	protected override void OnStart()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		GetTabToggle().SetToggleState((EToggleState)0, false, false, false);
		GetItem(2).SetUIActive(false);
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

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		UpdateTabIcon(data.Data.GetIcon());
		UpdateTitle(data.Data.GetTabItemTitleData().TextId);
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
		SetSpriteByPath(iconPath, GetSprite(0), setSize: false, null, RefreshTransition);
	}

	protected void RefreshTransition(bool result)
	{
		UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(3);
		if (uiExtendToggleSpriteTransition != null)
		{
			uiExtendToggleSpriteTransition.SetAllStateSprite(((UUISpriteBase)GetSprite(0)).GetSprite());
		}
	}

	public void UpdateTitle(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(5), textId);
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		GetTabToggle().SetToggleState(state, bFire, false, false);
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(1);
	}
}
