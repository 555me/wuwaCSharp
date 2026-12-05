using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity;

public class ActivityBubbleComponent
{
	private ActivityBaseData? Data;

	private bool IsShowBubble;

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
		ShowBubble();
		SetSpriteDelegate(resourcePath, BubbleSprite, arg3: false);
		string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat7(GetRemainTime(data.BubbleEndShowTime)).CountDownText;
		if (!string.IsNullOrEmpty(countDownText))
		{
			BubbleText.SetText(countDownText, true);
		}
		return true;
	}

	public void ShowBubble()
	{
		IsShowBubble = true;
		BubbleRootItem.SetUIActive(true);
	}

	public void HideBubble()
	{
		IsShowBubble = false;
		BubbleRootItem.SetUIActive(false);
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

	private double GetRemainTime(long endTime)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		return Math.Max((double)endTime - serverTime, 1.0);
	}
}
