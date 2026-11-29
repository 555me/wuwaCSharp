using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View;

public class BossPilingSettleScoreTabItem : GridProxyAbstract<BossPilingScoreTabInfo>
{
	private enum EItem
	{
		SpriteScore,
		TxtTarget,
		PanelFinish
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(BossPilingScoreTabInfo data, bool isSelected, int gridIndex)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(data.IsAchieve);
		}
		string resourceId = BossPilingDefine.BossPilingScoreTexMap[data.Quality];
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(0), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "BossPilingActivity_DungeonDetail04", new _003C_003Ez__ReadOnlySingleElementList<object>(data.BossHp));
		FColor changeColor = ((UUIItem)GetText(1)).changeColor;
		UUIText? text = GetText(1);
		bool isAchieve = data.IsAchieve;
		Nullable val = changeColor;
		((UUIItem)text).SetChangeColor(isAchieve, ref val);
	}
}
