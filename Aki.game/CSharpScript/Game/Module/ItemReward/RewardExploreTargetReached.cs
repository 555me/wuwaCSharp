using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreTargetReached : UiPanelBase
{
	private class EChildType
	{
		public const int TargetSprite = 0;

		public const int DescriptionText = 1;
	}

	public RewardExploreTargetReached(AActor rootActor)
	{
		CreateThenShowByActor(rootActor);
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	public void Refresh(IRewardExploreTargetReached rewardExploreBarData)
	{
		SetTargetSpriteActive(rewardExploreBarData.IsReached);
		SetDescriptionText(rewardExploreBarData.DescriptionTextId, rewardExploreBarData.Target);
	}

	private void SetTargetSpriteActive(bool active)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(active);
		}
	}

	private void SetDescriptionText(string descriptionTextId, List<string> target)
	{
		UUIText text = GetText(1);
		if (StringUtils.IsEmpty(descriptionTextId))
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(text, descriptionTextId, target);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
	}
}
