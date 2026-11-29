using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleBossItem : UiPanelBase
{
	private enum EBossComponents
	{
		BtnBossItem,
		TexBoss,
		TxtName,
		TxtLocation,
		TxtNum2,
		TxtNum1,
		PnlLock,
		PnlBoss,
		PnlEmpty
	}

	private ChronicleBossData? BossData;

	public Action<ChronicleBossData>? OnBossItemClick;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnBoss));
		BtnBindInfo = list2;
	}

	public void Refresh(ChronicleBossData data)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		BossData = data;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(!data.IsEmpty);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsEmpty);
		}
		if (data.IsEmpty)
		{
			return;
		}
		Nullable enemyConfig = data.GetEnemyConfig();
		if (enemyConfig.HasValue)
		{
			Nullable mapMarkConfig = data.GetMapMarkConfig();
			bool isLocated = data.IsLocated;
			string text = data.BossNumber.ToString("D2");
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
			UUIText? text3 = GetText(4);
			if (text3 != null)
			{
				text3.SetText(text, true);
			}
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text4 = GetText(2);
			object obj;
			if (!mapMarkConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				MapMark valueOrDefault = mapMarkConfig.GetValueOrDefault();
				obj = valueOrDefault.MarkTitle;
			}
			if (obj == null)
			{
				obj = "";
			}
			instance.SetLocalTextNew(text4, (string?)obj);
			UUIText? text5 = GetText(3);
			if (text5 != null)
			{
				text5.SetText(data.LocationName, true);
			}
			UUITexture texture = GetTexture(1);
			if (texture != null)
			{
				WanderingTrailsEnemy value = enemyConfig.Value;
				SetTextureShowUntilLoaded(value.Image, texture);
				((UUIBatchGeometryRenderable)texture).SetIsGray(!isLocated);
			}
			UUIItem? item3 = GetItem(6);
			if (item3 != null)
			{
				item3.SetUIActive(!isLocated);
			}
		}
	}

	private void OnClickBtnBoss()
	{
		if (BossData != null)
		{
			if (BossData.IsEmpty)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("WanderingTrails_Module4_1002");
			}
			else
			{
				OnBossItemClick?.Invoke(BossData);
			}
		}
	}
}
