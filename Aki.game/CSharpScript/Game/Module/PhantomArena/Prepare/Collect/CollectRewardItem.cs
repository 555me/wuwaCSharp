using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Collect;

public class CollectRewardItem : GridProxyAbstract<int>
{
	private static class EComponents
	{
		public const int BtnReward = 0;

		public const int SpriteBg = 1;

		public const int SpriteBgFinish = 2;

		public const int SpriteBoxTaken = 3;

		public const int SpriteBoxFinish = 4;

		public const int SpriteBoxPending = 5;

		public const int SpriteIconTaken = 6;

		public const int SpriteCubePending = 7;

		public const int SpriteCubeTaken = 8;

		public const int TextCount = 9;
	}

	private int RewardId = -1;

	public ECollectRewardType RewardType;

	public Action<int, UUIItem> CallbackClickReward;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite)),
			(8, typeof(UUISprite)),
			(9, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickReward)) };
	}

	public override void Refresh(int rewardId, bool isSelected, int gridIndex)
	{
		RewardId = rewardId;
		ECollectRewardState eCollectRewardState = ECollectRewardState.Pending;
		int num = 0;
		if (RewardType == ECollectRewardType.Badge)
		{
			eCollectRewardState = PhantomArenaModel.Instance.GetBadgeRewardStateById(RewardId);
			num = PhantomArenaModel.Instance.GetBadgeRewardNeedCountById(RewardId);
		}
		else if (RewardType == ECollectRewardType.Card)
		{
			eCollectRewardState = PhantomArenaModel.Instance.GetCardRewardStateById(RewardId);
			num = PhantomArenaModel.Instance.GetCardRewardNeedCountById(RewardId);
		}
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		UUISprite? sprite2 = GetSprite(2);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(eCollectRewardState == ECollectRewardState.Finish);
		}
		UUISprite? sprite3 = GetSprite(3);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(eCollectRewardState == ECollectRewardState.Taken);
		}
		UUISprite? sprite4 = GetSprite(4);
		if (sprite4 != null)
		{
			((UUIItem)sprite4).SetUIActive(eCollectRewardState == ECollectRewardState.Finish);
		}
		UUISprite? sprite5 = GetSprite(5);
		if (sprite5 != null)
		{
			((UUIItem)sprite5).SetUIActive(eCollectRewardState == ECollectRewardState.Pending);
		}
		UUISprite? sprite6 = GetSprite(6);
		if (sprite6 != null)
		{
			((UUIItem)sprite6).SetUIActive(eCollectRewardState == ECollectRewardState.Taken);
		}
		UUISprite? sprite7 = GetSprite(7);
		if (sprite7 != null)
		{
			((UUIItem)sprite7).SetUIActive(true);
		}
		UUISprite? sprite8 = GetSprite(8);
		if (sprite8 != null)
		{
			((UUIItem)sprite8).SetUIActive(eCollectRewardState != ECollectRewardState.Pending);
		}
		GetText(9).SetText(num.ToString(), true);
	}

	private void OnClickReward()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (CallbackClickReward != null)
		{
			TWeakObjectPtr<UUIItem> rootUIComp = ((ULGUIBehaviour)GetButton(0)).RootUIComp;
			CallbackClickReward(RewardId, TWeakObjectPtr<UUIItem>.op_Implicit(rootUIComp));
		}
	}
}
