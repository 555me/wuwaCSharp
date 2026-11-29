using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Sheriff;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Sheriff;

public class SheriffCriminalListItem : GridProxyAbstract<SheriffCriminalInfo>
{
	private static class EComponent
	{
		public const int BtnCommon = 0;

		public const int TextTitle = 1;

		public const int TextProgress = 2;

		public const int SprCriminal = 3;

		public const int TextUnknown = 4;

		public const int TextName = 5;

		public const int TextMoney = 6;

		public const int PnlLock = 7;

		public const int TextLockTips = 8;

		public const int PnlDone = 9;
	}

	private SheriffCriminalInfo? Data;

	public Action<SheriffCriminalInfo>? ClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnCommon));
		BtnBindInfo = list2;
	}

	private void OnClickBtnCommon()
	{
		if (Data != null)
		{
			ClickCallBack?.Invoke(Data);
		}
	}

	public override void Refresh(SheriffCriminalInfo data, bool isSelected, int gridIndex)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		SheriffAnomalyInfo anomalyInfo = SheriffModel.Instance.GetAnomalyInfo(data.AnomalyId);
		if (anomalyInfo == null)
		{
			return;
		}
		Nullable anomalyConfigById = SheriffConfig.Instance.GetAnomalyConfigById(data.AnomalyId);
		Nullable criminalConfigById = SheriffConfig.Instance.GetCriminalConfigById(data.CriminalId);
		Nullable identityConfigById = SheriffConfig.Instance.GetIdentityConfigById(data.Identity);
		if (!identityConfigById.HasValue || !criminalConfigById.HasValue || !anomalyConfigById.HasValue)
		{
			return;
		}
		ESheriffAnomalyState state = anomalyInfo.State;
		bool uIActive = state == ESheriffAnomalyState.Completed;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		string textStringId;
		SheriffAnomaly value;
		if (state < ESheriffAnomalyState.UnOpened)
		{
			textStringId = "Sheriff_Unknow_1";
		}
		else
		{
			value = anomalyConfigById.Value;
			textStringId = value.Name;
		}
		instance.TrySetLocalTextNew(text, textStringId);
		RefreshProgress(anomalyInfo, state);
		RefreshCriminal(state, identityConfigById.Value, criminalConfigById.Value);
		if (state == ESheriffAnomalyState.Lock)
		{
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(8);
			value = anomalyConfigById.Value;
			instance2.TrySetLocalTextNew(text2, LevelGeneralCommons.GetConditionGroupHintText(value.UnlockConditionGroupId));
		}
		else
		{
			UUIItem? item2 = GetItem(7);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		UUIItem? item3 = GetItem(9);
		if (item3 != null)
		{
			item3.SetUIActive(uIActive);
		}
	}

	private void RefreshProgress(SheriffAnomalyInfo anomalyInfo, ESheriffAnomalyState state)
	{
		switch (state)
		{
		case ESheriffAnomalyState.UnOpened:
			LguiUtil.Instance.TrySetLocalTextNew(GetText(2), "FunctionMap_Content_14");
			break;
		case ESheriffAnomalyState.Opened:
		{
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(true);
			}
			UUIText? text3 = GetText(2);
			if (text3 != null)
			{
				text3.SetText($"{anomalyInfo.Progress}%", true);
			}
			break;
		}
		default:
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			break;
		}
		}
	}

	private void RefreshCriminal(ESheriffAnomalyState state, SheriffIdentity identityConfig, SheriffCriminal criminalConfig)
	{
		bool flag = Data.State >= ESheriffCriminalState.Confirmed;
		if (state == ESheriffAnomalyState.Lock)
		{
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			UUIText? text = GetText(4);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				text2.SetText("?", true);
			}
			LguiUtil.Instance.TrySetLocalTextNew(GetText(5), "Sheriff_Unknow_2");
			LguiUtil.Instance.TrySetLocalTextNew(GetText(6), "Sheriff_Unknow_3");
		}
		else if (flag)
		{
			TrySetSpriteByPath(identityConfig.IconListData, GetSprite(3), setSize: false);
			UUIText? text3 = GetText(4);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(false);
			}
			LguiUtil.Instance.TrySetLocalTextNew(GetText(5), identityConfig.Name);
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(criminalConfig.DropId);
			UUIText? text4 = GetText(6);
			if (text4 != null)
			{
				text4.SetText(dropPackagePreviewItemList[0].Count.ToString(), true);
			}
		}
		else
		{
			UUISprite? sprite2 = GetSprite(3);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(false);
			}
			UUIText? text5 = GetText(4);
			if (text5 != null)
			{
				((UUIItem)text5).SetUIActive(true);
			}
			UUIText? text6 = GetText(4);
			if (text6 != null)
			{
				text6.SetText("?", true);
			}
			LguiUtil.Instance.TrySetLocalTextNew(GetText(5), "Sheriff_Unknow_2");
			LguiUtil.Instance.TrySetLocalTextNew(GetText(6), "Sheriff_Unknow_3");
		}
	}

	public override object GetKey(SheriffCriminalInfo data, int displayIndex)
	{
		return data.CriminalId;
	}
}
