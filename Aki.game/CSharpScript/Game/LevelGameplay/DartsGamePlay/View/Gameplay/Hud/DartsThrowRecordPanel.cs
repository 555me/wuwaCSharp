using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay.Hud;

public class DartsThrowRecordPanel : GridProxyAbstract<DartsThrowRecord?>
{
	private enum EComponent
	{
		Bg,
		ThrowNum,
		Tip,
		Score,
		Bust,
		BgFx
	}

	private const string EMPTY_TEXT = "";

	private const string EMPTY_SCORE_TEXT = "---";

	private const string SWEEP_SEQUENCE = "Sweep";

	private LevelSequencePlayer? SequencePlayer;

	private Nullable DefaultTipChangeColor;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		UUIText? text = GetText(2);
		DefaultTipChangeColor = ((text != null) ? new Nullable(((UUIItem)text).changeColor) : ((Nullable)null));
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public override void Refresh(DartsThrowRecord? record, bool isSelected, int gridIndex)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(record != null);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"R{gridIndex + 1}", true);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(record != null);
		}
		bool flag = record != null;
		UUIText text2 = GetText(2);
		if (text2 != null)
		{
			FColor valueOrDefault = DefaultTipChangeColor.GetValueOrDefault();
			if (!DefaultTipChangeColor.HasValue)
			{
				valueOrDefault = ((UUIItem)text2).changeColor;
				DefaultTipChangeColor = valueOrDefault;
			}
			text2.SetText(flag ? FormatRegion(record) : "", true);
			if (!flag || (IsSpecialRegion(record.Region) && !IsZeroScore(record)))
			{
				((UUIItem)text2).SetChangeColor(false, ref DefaultTipChangeColor);
			}
			else if (IsZeroScore(record))
			{
				((UUIItem)text2).SetChangeColor(true, ref DefaultTipChangeColor);
			}
			else
			{
				Nullable val = null;
				((UUIItem)text2).SetChangeColor(true, ref val);
			}
		}
		UUIText text3 = GetText(3);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(true);
			text3.SetText(flag ? $"{((!IsZeroScore(record)) ? record.RawScore : 0)}" : "---", true);
			bool flag2 = !flag;
			Nullable val = ((UUIItem)text3).changeColor;
			((UUIItem)text3).SetChangeColor(flag2, ref val);
		}
		UUIText? text4 = GetText(4);
		if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(false);
		}
	}

	public void PlaySweep()
	{
		SequencePlayer?.PlayOrReplaySequenceByName("Sweep");
	}

	private static bool IsZeroScore(DartsThrowRecord record)
	{
		if (record.Region != EDartsRegion.Miss && record.Result != EDartsThrowResult.Bust && !record.ScoreBlockedByRegion)
		{
			return record.AppliedScore <= 0;
		}
		return true;
	}

	private static bool IsSpecialRegion(EDartsRegion region)
	{
		if (region != EDartsRegion.Double && region != EDartsRegion.Triple && region != EDartsRegion.OuterBull)
		{
			return region == EDartsRegion.InnerBull;
		}
		return true;
	}

	public static string FormatRegion(DartsThrowRecord record)
	{
		if (record.Result == EDartsThrowResult.Bust)
		{
			return GetRegionText("Dart_Bust");
		}
		switch (record.Region)
		{
		case EDartsRegion.Miss:
			return GetRegionText("Dart_Miss");
		case EDartsRegion.Single:
			return GetRegionText("Dart_Single", record.SectorBaseScore);
		case EDartsRegion.Double:
			return GetRegionText("Dart_Double", record.SectorBaseScore);
		case EDartsRegion.Triple:
			return GetRegionText("Dart_Triple", record.SectorBaseScore);
		case EDartsRegion.OuterBull:
		case EDartsRegion.InnerBull:
			return GetRegionText("Dart_Bull");
		default:
			return "";
		}
	}

	private static string GetRegionText(string textKey, int? sectorBaseScore = null)
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(textKey, (string)null);
		if (string.IsNullOrEmpty(localTextNew))
		{
			return "";
		}
		if (!sectorBaseScore.HasValue)
		{
			return localTextNew;
		}
		return $"{localTextNew} {sectorBaseScore.Value}";
	}
}
