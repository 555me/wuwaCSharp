using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleScoreProgressPercentItem : GridProxyAbstract<MoraleProgressRewardData>
{
	private class EChildType
	{
		public const int ItemSelf = 0;

		public const int SpritePercent = 1;

		public const int SpriteHandle = 2;
	}

	private MoraleProgressRewardData ItemData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite))
		};
	}

	public override void Refresh(MoraleProgressRewardData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		UUISprite? sprite = GetSprite(1);
		float stageProgressPercent = MoraleModel.Instance.GetStageProgressPercent(data);
		UUISprite? sprite2 = GetSprite(2);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		if (sprite != null)
		{
			sprite.SetFillAmount(stageProgressPercent);
		}
	}

	public void UpdatePercentHandle()
	{
		UUISprite? sprite = GetSprite(1);
		UUISprite sprite2 = GetSprite(2);
		float num = ((sprite != null) ? ((UUIItem)sprite).GetWidth() : 0f);
		float stageProgressPercent = MoraleModel.Instance.GetStageProgressPercent(ItemData);
		bool flag = ItemData.IsInCurrentStage && stageProgressPercent > 0f;
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(flag);
		}
		if (flag && sprite2 != null)
		{
			((UUIItem)sprite2).SetAnchorOffsetX(num * stageProgressPercent);
		}
	}
}
