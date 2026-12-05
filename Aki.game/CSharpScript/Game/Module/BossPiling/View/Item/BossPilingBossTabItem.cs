using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View.Item;

public class BossPilingBossTabItem : GridProxyAbstract<BossPilingLevelInfo>
{
	private enum EDefine
	{
		ToggleSelf,
		BossName,
		PanelStar,
		StarItem,
		SpriteScoreIcon,
		TexBoss,
		RedDot,
		SpriteToggleBg,
		PanelContent,
		PanelBossNone,
		TxtTime
	}

	protected int CurrentId;

	protected BossPilingLevelInfo CurrentData;

	public Func<int, bool>? IsSelectOnCb;

	public Action<int>? OnToggleStateChangeFunction;

	protected GenericLayout<BossPilingBossAchievementStar, bool> Layout;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnUndeterminedClickToggle);
		Layout = new GenericLayout<BossPilingBossAchievementStar, bool>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateStar);
	}

	protected override void OnBeforeDestroy()
	{
		GetExtendToggle(0).OnStateChange.Remove((Action<EToggleState>)OnToggleStateChange);
		GetExtendToggle(0).OnUndeterminedClicked.Remove((Action)OnUndeterminedClickToggle);
	}

	public override void Refresh(BossPilingLevelInfo data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		UpdateInfo();
	}

	public bool OnTick()
	{
		if (CurrentData == null)
		{
			return false;
		}
		if (CurrentData.IsUnlock)
		{
			return false;
		}
		if (CheckIsUnlock())
		{
			UpdateInfo(isUnlock: true);
			return false;
		}
		RefreshRemainTime();
		return true;
	}

	protected void UpdateInfo(bool isUnlock = false)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CurrentData.Id != CurrentId;
		CurrentId = CurrentData.Id;
		BossPilingLevels value = BossPilingConfig.Instance.GetLevelInfo(CurrentId).Value;
		bool flag2 = CheckIsUnlock();
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(!flag2);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag2);
		}
		if (!flag2)
		{
			RefreshRemainTime();
			GetExtendToggle(0).SetToggleState((EToggleState)2, false, false, false);
			SetTextureByPath(value.ToggleLock, GetTexture(5));
			UUIItem? item3 = GetItem(6);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			return;
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(value.LevelName);
		}
		BossPilingActivityData activityData = BossPilingModel.Instance.GetActivityData();
		List<int> starAchievement = activityData.GetStarAchievement(CurrentId);
		if (flag | isUnlock)
		{
			List<bool> list = new List<bool>();
			for (int i = 0; i < starAchievement[1]; i++)
			{
				list.Add(i < starAchievement[0]);
			}
			Layout.RefreshByData(list, null, playGridAnim: true);
		}
		bool flag3 = IsSelectOnCb != null && IsSelectOnCb(CurrentId);
		if (flag3)
		{
			activityData.ClearLevelRedDotById(CurrentData.Id);
		}
		UUIItem? item4 = GetItem(6);
		if (item4 != null)
		{
			item4.SetUIActive(activityData.CheckLevelRedDotById(CurrentData.Id));
		}
		SetSelected(flag3);
		SetTextureByPath(value.ToggleUnlock, GetTexture(5));
		string valueOrDefault = BossPilingDefine.BossPilingScoreTexMap.GetValueOrDefault(starAchievement[0]);
		UUISprite? sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(valueOrDefault != null);
		}
		if (valueOrDefault != null)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(valueOrDefault);
			SetSpriteByPath(resourcePath, GetSprite(4), setSize: false);
		}
	}

	protected void RefreshRemainTime()
	{
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("BossPilingActivity_Main03");
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(CurrentData.UnlockTime, configTextByKey);
		UUIText? text = GetText(10);
		if (text != null)
		{
			text.SetText(remainTimeText, true);
		}
	}

	private void SetSelected(bool bSelectOn, bool bFireEvent = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(bSelectOn ? 1 : 0), bFireEvent, false, false);
	}

	private bool CheckIsUnlock()
	{
		if (CurrentData.IsUnlock)
		{
			return true;
		}
		bool flag = (double)CurrentData.UnlockTime <= TimeUtil.Instance.GetServerTime();
		if (flag)
		{
			CurrentData.IsUnlock = true;
		}
		return flag;
	}

	private BossPilingBossAchievementStar CreateStar()
	{
		return new BossPilingBossAchievementStar();
	}

	private void OnToggleStateChange(EToggleState state)
	{
		if (OnToggleStateChangeFunction != null)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			OnToggleStateChangeFunction(CurrentId);
		}
	}

	private void OnUndeterminedClickToggle()
	{
		if (!CheckIsUnlock())
		{
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("BossPilingActivity_Main03");
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(CurrentData.UnlockTime, configTextByKey);
			ScrollingTipsController.Instance.ShowTipsByText(remainTimeText);
		}
	}
}
