using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameEntryRankPanel : UiPanelBase
{
	private class EComponents
	{
		public const int ArtTxtRankNum = 0;

		public const int SprRankIcon = 1;

		public const int SprStar = 2;

		public const int TxtName = 3;

		public const int TexRankEffect = 4;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	internal void Refresh(int activityId, int rankLevel, bool useSmallIcon = false, bool showStars = false, bool showRankEffect = false, bool refreshNumber = true)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		Nullable rankConfig = DiceGameEntryController.GetRankConfig(activityId, rankLevel);
		if (refreshNumber)
		{
			SetRankNumber(activityId, rankLevel);
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		object obj;
		DiceGameRank valueOrDefault;
		if (!rankConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = rankConfig.GetValueOrDefault();
			obj = valueOrDefault.RankName;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		instance.SetLocalTextNew(text, (string?)obj);
		object obj2;
		if (!useSmallIcon)
		{
			if (!rankConfig.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = rankConfig.GetValueOrDefault();
				obj2 = valueOrDefault.RankIcon;
			}
		}
		else if (!rankConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = rankConfig.GetValueOrDefault();
			obj2 = valueOrDefault.RankIconSmall;
		}
		string text2 = (string)obj2;
		SetSpriteByPath(text2 ?? string.Empty, GetSprite(1), setSize: false);
		UUISprite sprite = GetSprite(2);
		object obj3;
		if (!rankConfig.HasValue)
		{
			obj3 = null;
		}
		else
		{
			valueOrDefault = rankConfig.GetValueOrDefault();
			obj3 = valueOrDefault.RankStar;
		}
		string path = (string)obj3;
		bool flag = showStars && !useSmallIcon && DiceGamePresentationConfig.IsValidAssetPath(path);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		if (flag && sprite != null)
		{
			SetSpriteByPath(path, sprite, setSize: false);
		}
		object effectPath;
		if (!rankConfig.HasValue)
		{
			effectPath = null;
		}
		else
		{
			valueOrDefault = rankConfig.GetValueOrDefault();
			effectPath = valueOrDefault.EffectTexture;
		}
		RefreshRankEffect((string?)effectPath, showRankEffect && !useSmallIcon && IsRankUnlocked(activityId, rankLevel));
	}

	private static bool IsRankUnlocked(int activityId, int rankLevel)
	{
		int valueOrDefault = (DiceGameModel.Instance.GetViewData(activityId)?.RankInfo?.RankLevel).GetValueOrDefault();
		if (rankLevel > 0)
		{
			return rankLevel <= valueOrDefault;
		}
		return false;
	}

	internal static string GetRankNumberText(int activityId, int rankLevel)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable rankConfig = DiceGameEntryController.GetRankConfig(activityId, rankLevel);
		if (rankConfig.HasValue)
		{
			DiceGameRank valueOrDefault = rankConfig.GetValueOrDefault();
			if (!valueOrDefault.Obtainable)
			{
				return "?";
			}
		}
		return rankLevel.ToString();
	}

	internal void SetRankNumber(int activityId, int rankLevel)
	{
		GetArtText(0).SetText(GetRankNumberText(activityId, rankLevel));
	}

	internal AUIBaseActor GetRankNumberActor()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		return (AUIBaseActor)((UActorComponent)GetArtText(0)).GetOwner();
	}

	internal void SetRankNameVisible(bool visible)
	{
		((UUIItem)GetText(3)).SetUIActive(visible);
	}

	private void RefreshRankEffect(string? effectPath, bool visible)
	{
		UUITexture texture = GetTexture(4);
		if (texture != null)
		{
			bool flag = visible && DiceGamePresentationConfig.IsValidAssetPath(effectPath);
			((UUIItem)texture).SetUIActive(flag);
			if (!flag)
			{
				((UUITextureBase)texture).SetTexture((UTexture)null);
			}
			else
			{
				SetTextureByPath(effectPath, texture);
			}
		}
	}
}
