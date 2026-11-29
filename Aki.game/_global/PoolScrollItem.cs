using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class PoolScrollItem : GridProxyAbstract<ProtoGachaPoolInfo>
{
	private ProtoGachaPoolInfo? PoolInfo;

	public Action<ProtoGachaPoolInfo?, UUIExtendToggle>? OnClickToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(ProtoGachaPoolInfo data, bool isSelected, int gridIndex)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable gachaViewInfo = GachaConfig.Instance.GetGachaViewInfo(data.Id);
		if (gachaViewInfo.HasValue)
		{
			GachaViewInfo value = gachaViewInfo.Value;
			PoolInfo = data;
			SetSpriteByPath(value.TagNotSelectedSpritePath, GetSprite(1), setSize: true);
			GetText(2).SetText(data.Title, true);
		}
	}

	public void SelectedToggle()
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)1, true, false, false);
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickToggleCallBack?.Invoke(PoolInfo, GetExtendToggle(0));
	}
}
