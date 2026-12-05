using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerRecordBossItem : GridProxyAbstract<IBossItemData>
{
	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IBossItemData data, bool isSelected, int gridIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		IBossInfo bossInfo = data.BossInfo;
		Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(bossInfo.WaveConfigId);
		if (waveConfigById.HasValue)
		{
			NewTowerWave value = waveConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(0));
			UUIText? text = GetText(1);
			if (text != null)
			{
				value = waveConfigById.Value;
				text.ShowTextNew(value.Name);
			}
			UUISprite? sprite = GetSprite(2);
			if (sprite != null)
			{
				sprite.SetFillAmount((float)bossInfo.HpPercentage / 100f);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "WheelTower_Record_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				bossInfo.HpPercentage.ToString(),
				bossInfo.LoseHpPercentage?.ToString() ?? "0"
			}));
			UUISprite? sprite2 = GetSprite(4);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(bossInfo.HpPercentage <= 0.0);
			}
			bool endlessMode = WheelTowerModel.Instance.EndlessMode;
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(endlessMode && bossInfo.Round > 0);
			}
			UUIText? text2 = GetText(6);
			if (text2 != null)
			{
				text2.SetText($"R{bossInfo.Round}", true);
			}
		}
	}
}
