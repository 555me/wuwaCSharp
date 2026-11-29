using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.RegionalTerminal.Data;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.RegionalTerminal.View;

public class RegionalTerminalBarGameplayItem : GridProxyAbstract<RegionalTerminalGameplayData>
{
	public static class EComponents
	{
		public const int Button = 0;

		public const int TexIcon = 1;

		public const int ItemLock = 2;

		public const int ItemPin = 3;

		public const int ItemRedDot = 4;
	}

	private RegionalTerminalGameplayData? Data;

	private ERedDotName? RedDotName;

	private int RedDotId;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	public override void Refresh(RegionalTerminalGameplayData data, bool isSelected, int gridIndex)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable areaTerminalByGameplayId = RegionalTerminalConfig.Instance.GetAreaTerminalByGameplayId(Data.Id);
		if (areaTerminalByGameplayId.HasValue)
		{
			UUITexture texture = GetTexture(1);
			if (texture != null)
			{
				bool lockState = data.GetLockState();
				Nullable val = ((UUIItem)texture).changeColor;
				((UUIItem)texture).SetChangeColor(lockState, ref val);
				AreaTerminal value = areaTerminalByGameplayId.Value;
				SetTextureShowUntilLoaded(value.Icon, texture);
			}
			BindRedDot();
			RefreshFunctional();
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	private void RefreshFunctional()
	{
		UUIItem item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(RegionalTerminalModel.Instance.IsGameplayPin(Data.Id));
		}
		UUIItem item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(Data.GetLockState());
		}
	}

	private void BindRedDot()
	{
		UnBindRedDot();
		RedDotName = Data.GetRedDotName();
		RedDotId = Data.GetRedDotId();
		UUIItem item = GetItem(4);
		if (item != null)
		{
			if (RedDotName.HasValue)
			{
				RedDotController.Instance.BindRedDot(RedDotName.Value, item, null, RedDotId);
			}
			else
			{
				item.SetUIActive(Data.GetRedDotState());
			}
		}
	}

	private void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			UUIItem item = GetItem(4);
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, item, RedDotId);
			RedDotId = 0;
			RedDotName = null;
		}
	}

	private void OnClickButton()
	{
		Data.BarFunction();
		if (!Data.GetLockState())
		{
			AreaTerminalOpenActivityLogEvent areaTerminalOpenActivityLogEvent = new AreaTerminalOpenActivityLogEvent();
			areaTerminalOpenActivityLogEvent.i_id = Data.Id;
			areaTerminalOpenActivityLogEvent.i_type = 1;
			LogReportController.Instance.LogReport(areaTerminalOpenActivityLogEvent);
		}
	}
}
