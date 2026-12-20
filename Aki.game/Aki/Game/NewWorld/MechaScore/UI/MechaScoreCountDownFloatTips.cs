using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.NewWorld.MechaScore.UI;

public sealed class MechaScoreCountDownFloatTips(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponent
	{
		public const int TxtTotalTime = 0;

		public const int SprFill = 1;

		public const int PnlTimePointLayout = 2;

		public const int PnlPoint = 3;

		public const int PnlTimeLayout = 4;

		public const int TxtTimeA = 5;

		public const int TxtTimeB = 6;

		public const int TxtTimeC = 7;
	}

	private double LastTotalSeconds = -1.0;

	private long TreeIncId;

	public bool IsOwnedBy(long treeIncId)
	{
		return TreeIncId == treeIncId;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		if (!HasViewSequence("Start"))
		{
			UiViewSequence.StartSequenceName = "Empty";
			UiViewSequence.CloseSequenceName = "Empty";
		}
		if (!(OpenParam is MechaScoreCountDownFloatTipsParam mechaScoreCountDownFloatTipsParam))
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道倒计时UI:打开参数无效", default(ReadOnlySpan<(string, object)>));
			CloseMe();
		}
		else
		{
			TreeIncId = mechaScoreCountDownFloatTipsParam.TreeIncId;
			RefreshCountDown(mechaScoreCountDownFloatTipsParam.InitialRemainSeconds, mechaScoreCountDownFloatTipsParam.InitialTotalSeconds);
			EventSystem.Instance.Add<long, double, double>(EEventName.OnMechaScoreCountDownChanged, OnCountDownChanged);
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<long, double, double>(EEventName.OnMechaScoreCountDownChanged, OnCountDownChanged);
	}

	private void OnCountDownChanged(long treeIncId, double remainSeconds, double totalSeconds)
	{
		if (treeIncId == TreeIncId)
		{
			RefreshCountDown(remainSeconds, totalSeconds);
		}
	}

	private bool HasViewSequence(string sequenceName)
	{
		UUIItem rootItem = GetRootItem();
		if (rootItem != null && ((UnrealObject)rootItem).IsValid())
		{
			return rootItem.LevelSequences.Contains(sequenceName);
		}
		return false;
	}

	private void RefreshCountDown(double remainSeconds, double totalSeconds)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(remainSeconds, 0.0);
		bool flag = num < 10.0;
		UUIText text = GetText(0);
		if (text != null)
		{
			text.SetText(TimeUtil.Instance.GetRemainTimeDataFormat5(num), true);
		}
		if (text != null)
		{
			bool flag2 = flag;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
		double num2 = ((totalSeconds > 0.0) ? Math.Min(Math.Max(num / totalSeconds, 0.0), 1.0) : 0.0);
		UUISprite sprite = GetSprite(1);
		if (sprite != null)
		{
			sprite.SetFillAmount((float)num2);
		}
		if (sprite != null)
		{
			bool flag3 = flag;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag3, ref val);
		}
		if (Math.Abs(totalSeconds - LastTotalSeconds) > 0.0001)
		{
			LastTotalSeconds = totalSeconds;
			RefreshTimePointTexts(totalSeconds);
		}
	}

	private void RefreshTimePointTexts(double totalSeconds)
	{
		int value = (int)Math.Floor(totalSeconds);
		int value2 = (int)Math.Floor(totalSeconds * 0.5);
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText("0s", true);
		}
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			text2.SetText($"{value2}s", true);
		}
		UUIText? text3 = GetText(7);
		if (text3 != null)
		{
			text3.SetText($"{value}s", true);
		}
	}
}
