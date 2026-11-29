using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleTeamEditTab : CommonTabItemBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIExtendToggleSpriteTransition)),
			(4, typeof(UUIItem))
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
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
		SetSpriteByPath(iconPath, GetSprite(0), setSize: false, null, RefreshTransition);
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
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		GetTabToggle().SetToggleState(state, bFire, false, false);
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(1);
	}
}
