using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Sheriff;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.SubPanel;

public class SheriffAnomalyMarkUi : UiPanelBase
{
	private static class EComponent
	{
		public const int Item = 0;

		public const int SprCriminal = 1;

		public const int PnlDone = 2;

		public const int PnlLock = 3;

		public const int TextName = 4;

		public const int TextProgress = 5;

		public const int SprBg = 6;

		public const int TextUnknown = 7;
	}

	private UiSequencePlayer? LevelSequencePlayer;

	private int MarkId;

	private ESheriffAnomalyState CurrentState;

	private int CurrentProgress;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new UiSequencePlayer(RootItem);
		UUIText? text = GetText(7);
		if (text != null)
		{
			text.SetText("?", true);
		}
	}

	protected override void OnAfterShow()
	{
	}

	public void SetData(int markId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable anomalyConfigByMarkId = SheriffConfig.Instance.GetAnomalyConfigByMarkId(markId);
		SheriffModel instance = SheriffModel.Instance;
		SheriffAnomaly value = anomalyConfigByMarkId.Value;
		SheriffAnomalyInfo? anomalyInfo = instance.GetAnomalyInfo(value.Id);
		int currentProgress = anomalyInfo?.Progress ?? 0;
		ESheriffAnomalyState currentState = anomalyInfo?.State ?? ESheriffAnomalyState.Lock;
		MarkId = markId;
		CurrentProgress = currentProgress;
		CurrentState = currentState;
		RefreshUi();
	}

	private void RefreshUi()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		Nullable anomalyConfigByMarkId = SheriffConfig.Instance.GetAnomalyConfigByMarkId(MarkId);
		if (anomalyConfigByMarkId.HasValue)
		{
			bool flag = CurrentState == ESheriffAnomalyState.Completed;
			SheriffModel instance = SheriffModel.Instance;
			SheriffAnomaly value = anomalyConfigByMarkId.Value;
			bool flag2 = instance.GetCriminalInfo(value.CriminalId).State >= ESheriffCriminalState.Confirmed;
			RefreshCriminal(flag2, anomalyConfigByMarkId.Value);
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(!flag2);
			}
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(flag);
			}
			RefreshName(flag, anomalyConfigByMarkId.Value);
			RefreshProgress(flag, anomalyConfigByMarkId.Value);
			RefreshBg(flag);
		}
	}

	private void RefreshCriminal(bool isKnown, SheriffAnomaly config)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (isKnown)
		{
			TrySetSpriteByPath(GetMarkIcon(config), GetSprite(1), setSize: false);
			return;
		}
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	private void RefreshName(bool isCompleted, SheriffAnomaly config)
	{
		bool flag = WorldMapModel.Instance.MapScale * 100f > (float)config.TextVisibleScale;
		if (isCompleted || !flag)
		{
			UUIText? text = GetText(4);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
		}
		else if (CurrentState == ESheriffAnomalyState.UnActivated)
		{
			LguiUtil.Instance.TrySetLocalTextNew(GetText(4), "Sheriff_Unknow_1");
		}
		else
		{
			LguiUtil.Instance.TrySetLocalTextNew(GetText(4), config.Name);
		}
	}

	private void RefreshProgress(bool isCompleted, SheriffAnomaly config)
	{
		bool flag = WorldMapModel.Instance.MapScale * 100f > (float)config.TextVisibleScale;
		if (((CurrentState == ESheriffAnomalyState.UnActivated) | isCompleted) || !flag)
		{
			UUIText? text = GetText(5);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		if (CurrentState == ESheriffAnomalyState.UnOpened)
		{
			LguiUtil.Instance.TrySetLocalTextNew(GetText(5), "FunctionMap_Content_14");
			return;
		}
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		UUIText? text3 = GetText(5);
		if (text3 != null)
		{
			text3.SetText($"{CurrentProgress}%", true);
		}
	}

	private void RefreshBg(bool isCompleted)
	{
		string resourceId = (isCompleted ? "SP_SkyEyeMapDone" : "SP_SkyEyeMapUndone");
		TrySetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(resourceId), GetSprite(6), setSize: false);
	}

	private string? GetMarkIcon(SheriffAnomaly anomaly)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		SheriffCriminalInfo criminalInfo = SheriffModel.Instance.GetCriminalInfo(anomaly.CriminalId);
		if (criminalInfo == null)
		{
			return null;
		}
		Nullable identityConfigById = SheriffConfig.Instance.GetIdentityConfigById(criminalInfo.Identity);
		if (!identityConfigById.HasValue)
		{
			return null;
		}
		SheriffIdentity valueOrDefault = identityConfigById.GetValueOrDefault();
		return valueOrDefault.MarkIcon;
	}

	protected override void OnBeforeDestroyImplement()
	{
		LevelSequencePlayer?.Clear();
	}
}
