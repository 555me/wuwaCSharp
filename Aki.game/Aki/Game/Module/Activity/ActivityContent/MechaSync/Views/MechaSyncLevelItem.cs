using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

public class MechaSyncLevelItem : GridProxyAbstract<MechaSyncLevelInfo>
{
	private enum EComponents
	{
		BtnSelf,
		TexIcon,
		TxtLevelName,
		PnlUnlock,
		PnlLock,
		TxtTime,
		PnlDone,
		ArtNum,
		ItemRedDot,
		TxtBestScore,
		PnlDesc
	}

	private MechaSyncLevelInfo LevelInfo;

	private ActivityMechaSyncData? ActivityData => ActivityMechaSyncController.Instance.MyActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 11;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIArtText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickSelf));
		BtnBindInfo = list2;
	}

	public override void Refresh(MechaSyncLevelInfo data, bool isSelected, int gridIndex)
	{
		LevelInfo = data;
		RefreshLevelNumber(gridIndex);
		RefreshLevelIcon();
		RefreshLevelName();
		RefreshState();
		RefreshRedDot();
	}

	private void RefreshLevelNumber(int gridIndex)
	{
		UUIArtText? artText = GetArtText(7);
		if (artText != null)
		{
			artText.SetText($"0{gridIndex + 1}");
		}
	}

	private void RefreshLevelIcon()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaSyncLevels = MechaSyncConfig.Instance.GetMechaSyncLevels(LevelInfo.LevelId);
		object path;
		if (!mechaSyncLevels.HasValue)
		{
			path = null;
		}
		else
		{
			MechaSyncLevels valueOrDefault = mechaSyncLevels.GetValueOrDefault();
			path = valueOrDefault.IconPath;
		}
		TrySetTextureByPath((string?)path, GetTexture(1));
	}

	private void RefreshLevelName()
	{
		string levelNameKey = MechaSyncUtil.GetLevelNameKey(LevelInfo.LevelId);
		if (!string.IsNullOrEmpty(levelNameKey))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), levelNameKey);
		}
	}

	private void RefreshState()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		bool flag = MechaSyncUtil.IsLevelPassed(LevelInfo);
		bool flag2 = !flag && (int)LevelInfo.State == 0;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(!flag2 && !flag);
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag2);
		}
		UUIText? text2 = GetText(9);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(10);
		if (item4 != null)
		{
			item4.SetUIActive(!flag);
		}
		if (flag)
		{
			UUIText? text3 = GetText(9);
			if (text3 != null)
			{
				text3.SetText(LevelInfo.BestScore.ToString(), true);
			}
		}
		if (flag2)
		{
			RefreshLockTime();
		}
	}

	private void RefreshRedDot()
	{
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(ActivityData?.HasNewLevelRedDot(LevelInfo.LevelId) ?? false);
		}
	}

	private void RefreshLockTime()
	{
		EMechaSyncLevelLockState levelLockState = MechaSyncUtil.GetLevelLockState(LevelInfo, ActivityData);
		UUIText text = GetText(5);
		if ((levelLockState & EMechaSyncLevelLockState.Time) != 0)
		{
			double remainTime = ((double)LevelInfo.UnlockTime - TimeUtil.Instance.GetServerTimeStamp()) * TimeUtil.Instance.Millisecond;
			string text2 = TimeUtil.Instance.GetRemainTimeDataFormat(remainTime).CountDownText ?? string.Empty;
			if (text != null)
			{
				text.SetText(text2, true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "MechaSync_PreLevelRequired");
		}
	}

	private void OnClickSelf()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		EMechaSyncLevelLockState levelLockState = MechaSyncUtil.GetLevelLockState(LevelInfo, ActivityData);
		if (!MechaSyncUtil.IsLevelPassed(LevelInfo) && (int)LevelInfo.State == 0)
		{
			string text = string.Empty;
			if ((levelLockState & EMechaSyncLevelLockState.Time) != 0)
			{
				text = "MechaSync_ClickUnlockTipsTime";
			}
			else if ((levelLockState & EMechaSyncLevelLockState.FormerLevel) != 0)
			{
				text = "MechaSync_ClickUnlockTipsFormerLevel";
			}
			if (!string.IsNullOrEmpty(text))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(text);
			}
		}
		else
		{
			ActivityData?.SetNewLevelEnterState(LevelInfo.LevelId, isRead: true);
			UiManager.Instance.OpenView(EUiViewName.ActivityMechaSyncLevelDetailView, LevelInfo.LevelId);
		}
	}
}
