using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity;

public class ActivityBubbleComponent
{
	private ActivityBaseData? Data;

	private bool IsShowBubble;

	private bool IsBubbleStateInitialized;

	private string? CurrentResourcePath;

	private string? LastRemainTimeText;

	private int LastRemainingDays = -1;

	private static readonly IReadOnlyDictionary<EActivityBubbleType, string> BubbleTypeToResourcePathMap = new Dictionary<EActivityBubbleType, string>
	{
		{
			EActivityBubbleType.Normal,
			"WhiteTimeIcon"
		},
		{
			EActivityBubbleType.Remind,
			"YellowTimeIcon"
		},
		{
			EActivityBubbleType.Important,
			"RedTimeIcon"
		}
	};

	private UUIItem BubbleRootItem;

	private UUISprite BubbleSprite;

	private UUIText BubbleText;

	private Action<string, UUISprite, bool> SetSpriteDelegate;

	public ActivityBubbleComponent(UUIItem bubbleRootItem, UUISprite bubbleSprite, UUIText bubbleText, Action<string, UUISprite, bool> setSpriteDelegate)
	{
		BubbleRootItem = bubbleRootItem;
		BubbleSprite = bubbleSprite;
		BubbleText = bubbleText;
		SetSpriteDelegate = setSpriteDelegate;
	}

	public bool RefreshBubble(ActivityBaseData data)
	{
		Data = data;
		ActivityModel instance = ActivityModel.Instance;
		if (data.RedPointShowState)
		{
			HideBubble();
			return false;
		}
		data.UpdateImportantBubble();
		if (!data.IsShowImportantBubble || data.BubbleType == EActivityBubbleType.None)
		{
			HideBubble();
			return false;
		}
		if (data.BubbleType != EActivityBubbleType.Important && instance.CheckBubbleHasClicked(data.Id, data.BubbleType))
		{
			HideBubble();
			return false;
		}
		if (!BubbleTypeToResourcePathMap.TryGetValue(data.BubbleType, out string value))
		{
			HideBubble();
			return false;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(value);
		if (string.IsNullOrEmpty(resourcePath))
		{
			HideBubble();
			return false;
		}
		double rawRemainTime = GetRawRemainTime(data.BubbleEndShowTime);
		double remainTime = Math.Max(rawRemainTime, 1.0);
		ShowBubble();
		if (CurrentResourcePath != resourcePath)
		{
			CurrentResourcePath = resourcePath;
			SetSpriteDelegate(resourcePath, BubbleSprite, arg3: false);
		}
		LastRemainingDays = GetRemainingDays(remainTime);
		RefreshRemainTimeText(remainTime);
		return rawRemainTime > 0.0;
	}

	public bool RefreshTimer()
	{
		if (!IsShowBubble || Data == null)
		{
			return false;
		}
		double rawRemainTime = GetRawRemainTime(Data.BubbleEndShowTime);
		if (rawRemainTime <= 0.0)
		{
			return RefreshBubble(Data);
		}
		if (GetRemainingDays(rawRemainTime) != LastRemainingDays)
		{
			return RefreshBubble(Data);
		}
		RefreshRemainTimeText(rawRemainTime);
		return true;
	}

	public void ShowBubble()
	{
		if (!IsBubbleStateInitialized || !IsShowBubble)
		{
			IsBubbleStateInitialized = true;
			IsShowBubble = true;
			BubbleRootItem.SetUIActive(true);
		}
	}

	public void HideBubble()
	{
		if (!IsBubbleStateInitialized || IsShowBubble)
		{
			IsBubbleStateInitialized = true;
			IsShowBubble = false;
			BubbleRootItem.SetUIActive(false);
		}
	}

	public bool CheckToUpdateBubbleClickState()
	{
		if (IsShowBubble)
		{
			ActivityBaseData? data = Data;
			if (data == null || data.BubbleType != EActivityBubbleType.None)
			{
				bool flag = ActivityModel.Instance.CheckBubbleHasClicked(Data.Id, Data.BubbleType);
				ActivityModel.Instance.SetBubbleHasClicked(Data.Id, Data.BubbleType);
				bool flag2 = ActivityModel.Instance.CheckBubbleHasClicked(Data.Id, Data.BubbleType);
				return flag != flag2;
			}
		}
		return false;
	}

	public bool GetIsShowBubble()
	{
		return IsShowBubble;
	}

	private void RefreshRemainTimeText(double remainTime)
	{
		string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat7(remainTime).CountDownText;
		if (!string.IsNullOrEmpty(countDownText) && !(countDownText == LastRemainTimeText))
		{
			LastRemainTimeText = countDownText;
			BubbleText.SetText(countDownText, true);
		}
	}

	private int GetRemainingDays(double remainTime)
	{
		return (int)(remainTime / 86400.0);
	}

	private double GetRawRemainTime(long endTime)
	{
		return (double)endTime - TimeUtil.Instance.GetServerTime();
	}
}
