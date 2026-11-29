using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerSmallBossItem : GridProxyAbstract<IBossItemData>
{
	private const string NormalBgFramePath = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/MowingTower/LevelMode/Normal/T_LevelModeNormalBossItemSelBg.T_LevelModeNormalBossItemSelBg";

	private const string EndlessBgFramePath = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/MowingTower/LevelMode/Endless/T_LevelModeEndlessBossItemSelBg.T_LevelModeEndlessBossItemSelBg";

	private int BossId;

	private Action<int, int>? ToggleCallback;

	public bool IsSmall { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUITexture));
		num2++;
		span[num2] = (15, typeof(UUISprite));
		num2++;
		span[num2] = (16, typeof(UUISprite));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUINiagara));
		num2++;
		span[num2] = (19, typeof(UUINiagara));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).bLockStateOnSelect = true;
		bool endlessMode = WheelTowerModel.Instance.EndlessMode;
		UUISprite? sprite = GetSprite(15);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(endlessMode);
		}
		UUISprite? sprite2 = GetSprite(16);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(!endlessMode);
		}
		UUISprite? sprite3 = GetSprite(13);
		if (sprite3 != null)
		{
			bool flag = endlessMode;
			UUISprite? sprite4 = GetSprite(13);
			Nullable val = ((sprite4 != null) ? new Nullable(((UUIItem)sprite4).changeColor) : ((Nullable)null));
			((UUIItem)sprite3).SetChangeColor(flag, ref val);
		}
		UUITexture? texture = GetTexture(14);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		string path = (endlessMode ? "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/MowingTower/LevelMode/Endless/T_LevelModeEndlessBossItemSelBg.T_LevelModeEndlessBossItemSelBg" : "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/MowingTower/LevelMode/Normal/T_LevelModeNormalBossItemSelBg.T_LevelModeNormalBossItemSelBg");
		SetTextureByPath(path, GetTexture(17));
		UUINiagara? uiNiagara = GetUiNiagara(18);
		if (uiNiagara != null)
		{
			bool flag2 = endlessMode;
			UUINiagara? uiNiagara2 = GetUiNiagara(18);
			Nullable val = ((uiNiagara2 != null) ? new Nullable(((UUIItem)uiNiagara2).changeColor) : ((Nullable)null));
			((UUIItem)uiNiagara).SetChangeColor(flag2, ref val);
		}
		UUINiagara? uiNiagara3 = GetUiNiagara(19);
		if (uiNiagara3 != null)
		{
			bool flag3 = endlessMode;
			UUINiagara? uiNiagara4 = GetUiNiagara(19);
			Nullable val = ((uiNiagara4 != null) ? new Nullable(((UUIItem)uiNiagara4).changeColor) : ((Nullable)null));
			((UUIItem)uiNiagara3).SetChangeColor(flag3, ref val);
		}
	}

	public override void Refresh(IBossItemData data, bool isSelected, int gridIndex)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		IBossInfo bossInfo = data.BossInfo;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		BossId = bossInfo.WaveConfigId;
		Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(bossInfo.WaveConfigId);
		if (!waveConfigById.HasValue)
		{
			return;
		}
		NewTowerWave value = waveConfigById.Value;
		SetTextureByPath(value.SmallIconInModeView, GetTexture(2));
		string text;
		if (!IsSmall)
		{
			value = waveConfigById.Value;
			text = value.BigIconInModeView;
		}
		else
		{
			value = waveConfigById.Value;
			text = value.SmallIconInModeView;
		}
		string path = text;
		SetTextureByPath(path, GetTexture(5));
		int currentWaveId = WheelTowerModel.Instance.GetCurrentWaveId();
		UUIItem? item3 = GetItem(12);
		if (item3 != null)
		{
			item3.SetUIActive(currentWaveId == BossId);
		}
		UUIItem? item4 = GetItem(20);
		if (item4 != null)
		{
			item4.SetUIActive(currentWaveId == BossId);
		}
		double hpPercentage = bossInfo.HpPercentage;
		UUIText? text2 = GetText(9);
		if (text2 != null)
		{
			text2.SetText(hpPercentage + "%", true);
		}
		UUISprite? sprite = GetSprite(10);
		if (sprite != null)
		{
			sprite.SetFillAmount((float)(hpPercentage / 100.0));
		}
		SetFinished(hpPercentage <= 0.0);
		bool endlessMode = WheelTowerModel.Instance.EndlessMode;
		UUIItem? item5 = GetItem(6);
		if (item5 != null)
		{
			item5.SetUIActive(endlessMode);
		}
		if (endlessMode)
		{
			UUIText? text3 = GetText(7);
			if (text3 != null)
			{
				text3.SetText($"R{bossInfo.Round}", true);
			}
		}
	}

	public void SetFinished(bool isFinished)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(9);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!isFinished);
		}
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(isFinished);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(isFinished);
		}
		UUITexture texture = GetTexture(2);
		if (texture != null)
		{
			bool flag = isFinished;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag, ref val);
		}
		UUITexture texture2 = GetTexture(5);
		if (texture2 != null)
		{
			bool flag2 = isFinished;
			Nullable val = ((UUIItem)texture2).changeColor;
			((UUIItem)texture2).SetChangeColor(flag2, ref val);
		}
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
	}

	public void SetClickCallback(Action<int, int> callback)
	{
		ToggleCallback = callback;
	}

	private void ToggleClick(EToggleState state)
	{
		ToggleCallback?.Invoke(GridIndex, BossId);
	}
}
