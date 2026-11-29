using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RewardGrandItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Count = 0;

		public const int Content = 1;

		public const int ItemButton = 2;

		public const int SpriteBar = 3;

		public const int Icon = 4;

		public const int SpriteDone = 5;

		public const int RedDot = 6;

		public const int SpriteCanReceive = 7;
	}

	private TaskData Data;

	private int RewardItemId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUISprite)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickButton)) };
	}

	public void Refresh(TaskData data)
	{
		Data = data;
		List<TItem> rewardList = Data.RewardList;
		if (rewardList.Count != 0)
		{
			RewardItemId = rewardList[0].ItemData.ItemId;
			SetItemIcon(GetTexture(4), RewardItemId);
			int count = rewardList[0].Count;
			GetText(0).SetText("x" + count, true);
			GetSprite(3).SetFillAmount(MathUtils.Instance.Clamp((float)Data.Current / (float)Data.Target, 0f, 1f));
			string textStringId = "Moonfiesta_BigRewardState1";
			if (Data.IsTaken)
			{
				textStringId = "Moonfiesta_BigRewardState3";
			}
			else if (Data.IsFinished)
			{
				textStringId = "Moonfiesta_BigRewardState2";
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(Data.Target));
			GetItem(5).SetUIActive(Data.IsTaken);
			GetItem(6).SetUIActive(Data.IsFinished);
			GetItem(7).SetUIActive(Data.IsFinished);
		}
	}

	private void OnClickButton()
	{
		if (Data != null)
		{
			if (Data.IsFinished)
			{
				Data.ReceiveDelegate?.Invoke(Data.TaskId);
			}
			else
			{
				ItemController.Instance.OpenItemTipsByItemId(RewardItemId);
			}
		}
	}
}
