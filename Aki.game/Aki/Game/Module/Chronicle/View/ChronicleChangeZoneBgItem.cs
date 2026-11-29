using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleChangeZoneBgItem : GridProxyAbstract<int>
{
	private enum EItemComponents
	{
		TexMap,
		TxtMapName,
		TogMapItem,
		RedDot
	}

	public Action<bool, ChronicleZoneData>? OnClickToggleCallBack;

	public Func<ChronicleZoneData, bool>? IsToggleSelectOn;

	private ChronicleZoneData? ZoneData;

	private int? RedDotZoneId;

	private bool HasRedDot;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(2).CanExecuteChange.Bind((Func<bool>)CanToggleChange);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetExtendToggle(2).CanExecuteChange).Unbind();
		UnBindZoneRedDot();
	}

	public override void Refresh(int zoneId, bool isSelected, int gridIndex)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		UnBindZoneRedDot();
		HasRedDot = false;
		ZoneData = ChronicleModel.Instance.GetZoneData(zoneId);
		if (ZoneData == null)
		{
			GetItem(3).SetUIActive(false);
			return;
		}
		RedDotZoneId = zoneId;
		HasRedDot = ChronicleModel.Instance.GetNewZoneRedDot(zoneId);
		RedDotController.Instance.BindRedDot(ERedDotName.ChronicleNewZoneItem, GetItem(3), null, zoneId);
		WanderingTrailsZone zoneConfig = ZoneData.ZoneConfig;
		SetTextureShowUntilLoaded(zoneConfig.ListImage, GetTexture(0));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), zoneConfig.Name);
		bool toggleState = isSelected || (IsToggleSelectOn?.Invoke(ZoneData) ?? false);
		SetToggleState(toggleState);
	}

	public override object GetKey(int zoneId, int displayIndex)
	{
		return zoneId;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}

	private bool CanToggleChange()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		return (int)GetExtendToggle(2).ToggleState != 1;
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		if (ZoneData != null)
		{
			if ((int)state == 1 && HasRedDot)
			{
				HasRedDot = false;
				ChronicleModel.Instance.MarkZoneRead(ZoneData.ZoneId);
			}
			OnClickToggleCallBack?.Invoke((int)state == 1, ZoneData);
		}
	}

	private void UnBindZoneRedDot()
	{
		int? redDotZoneId = RedDotZoneId;
		if (redDotZoneId.HasValue)
		{
			int valueOrDefault = redDotZoneId.GetValueOrDefault();
			RedDotController.Instance.UnBindGivenUi(ERedDotName.ChronicleNewZoneItem, GetItem(3), valueOrDefault);
			RedDotZoneId = null;
		}
	}

	private void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}
}
