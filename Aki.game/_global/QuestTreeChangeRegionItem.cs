using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Chronicle;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestTreeChangeRegionItem : UiPanelBase
{
	private enum EChildType
	{
		BtnChange,
		TextureIcon,
		TextName
	}

	public Action? OnClick;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickChange));
		BtnBindInfo = list2;
	}

	public void Refresh(ChronicleZoneData zoneData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		WanderingTrailsZone zoneConfig = zoneData.ZoneConfig;
		SetTextureByPath(zoneConfig.ZoneIcon, GetTexture(1));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		zoneConfig = zoneData.ZoneConfig;
		instance.SetLocalTextNew(text, zoneConfig.Name);
	}

	private void OnClickChange()
	{
		OnClick?.Invoke();
	}
}
