using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class KeySettingExclusiveTypeTabItem : CommonTabItemBase
{
	public class EComponent
	{
		public const int Toggle = 0;

		public const int TexIcon = 1;

		public const int TxtName = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(ToggleClick)) };
	}

	protected override void OnStart()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		UpdateTabIcon(data.Data?.GetIcon() ?? "");
		UUIText text = GetText(2);
		LguiUtil.Instance.SetLocalTextNew(text, data.Data?.GetTitleData()?.TextId ?? "");
	}

	protected override UUIExtendToggle GetTabToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnUpdateTabIcon(string iconPath)
	{
		SetTextureByPath(iconPath, GetTexture(1));
	}

	protected override void OnSetToggleState(EToggleState state, bool bFire)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(state, bFire, false, false);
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
}
