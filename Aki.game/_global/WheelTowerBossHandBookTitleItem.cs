using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerBossHandBookTitleItem : GridProxyAbstract<int>
{
	private Nullable WaveConfig;

	public Action<Nullable, UUIExtendToggle>? OnClickToggleBack { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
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
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(int waveId, bool isSelected, int gridIndex)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(waveId);
		if (waveConfigById.HasValue)
		{
			WaveConfig = waveConfigById.Value;
			NewTowerWave value = waveConfigById.Value;
			SetTextureByPath(value.SmallIconHandBook, GetTexture(1));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			value = waveConfigById.Value;
			instance.SetLocalTextNew(text, value.Name);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		OnToggleClick((EToggleState)1);
	}

	private void OnToggleClick(EToggleState state)
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			OnClickToggleBack?.Invoke(WaveConfig, extendToggle);
		}
	}
}
