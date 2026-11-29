using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerCoverRecordItem : UiPanelBase
{
	private GenericLayout<WheelTowerCoverRecordRoleGridItem, int>? RoleLayout;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(0);
		Func<WheelTowerCoverRecordRoleGridItem> gridProxyCreateFunction = CreateRoleItem;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		RoleLayout = new GenericLayout<WheelTowerCoverRecordRoleGridItem, int>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private WheelTowerCoverRecordRoleGridItem CreateRoleItem()
	{
		return new WheelTowerCoverRecordRoleGridItem();
	}

	public void Refresh(IWheelTowerCoverRecordData data)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		RoleLayout?.RefreshByData(data.TeamRoleIdList);
		Nullable buffConfigById = WheelTowerConfig.Instance.GetBuffConfigById(data.BuffId);
		if (buffConfigById.HasValue)
		{
			NewTowerBuff value = buffConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(2));
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "WheelTower_RoundSelectTab", new _003C_003Ez__ReadOnlySingleElementList<object>(data.BossRound));
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText($"{data.BossWave}/{data.NeedChallengeBossWaveNum}", true);
		}
		string text2 = data.TeamScore.ToString();
		if (data.AddTeamScore > 0)
		{
			text2 = $"{text2}(+{data.AddTeamScore})";
		}
		UUIText? text3 = GetText(5);
		if (text3 != null)
		{
			text3.SetText(text2, true);
		}
		RefreshBuffBg(WheelTowerModel.Instance.IsSpecialBuff(data.BuffId));
	}

	private void RefreshBuffBg(bool isAssistance)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(6);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!isAssistance);
		}
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isAssistance);
		}
		UUITexture texture2 = GetTexture(2);
		if (texture2 != null)
		{
			bool flag = isAssistance;
			Nullable val = ((UUIItem)texture2).changeColor;
			((UUIItem)texture2).SetChangeColor(flag, ref val);
		}
	}
}
