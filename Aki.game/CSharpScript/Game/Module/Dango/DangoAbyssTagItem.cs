using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Dango;

internal class DangoAbyssTagItem : GridProxyAbstract<DangoAbyssDefine.DangoAbyssTagData>
{
	private enum ETagComponent
	{
		SpriteBg,
		NameText,
		DescText,
		ValueBg
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem))
		};
	}

	public override void Refresh(DangoAbyssDefine.DangoAbyssTagData data, bool isSelected, int gridIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		AbyssPluginPropDesc value = DangoAbyssConfig.Instance.GetDangoPluginPropDescById(data.TagId).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Name);
		RefreshBgColor(value.BgColor);
		RefreshDescText(data);
		RefreshValueBg(data);
	}

	private void RefreshDescText(DangoAbyssDefine.DangoAbyssTagData data)
	{
		string formatAttributeValueByTagId = DangoAbyssModel.Instance.GetFormatAttributeValueByTagId(data.Value, data.TagId, true);
		GetText(2).SetText(formatAttributeValueByTagId, true);
		((UUIItem)GetText(2)).SetUIActive(true);
	}

	private void RefreshBgColor(string color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		FColor color2 = FColor.FromHex(color);
		((UUIItem)GetSprite(0)).SetColor(color2);
	}

	private void RefreshValueBg(DangoAbyssDefine.DangoAbyssTagData data)
	{
		GetItem(3).SetUIActive(true);
	}
}
