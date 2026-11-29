using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View.Item;

public class BossPilingScoreTabItem : GridProxyAbstract<BossPilingScoreTabInfo>
{
	private enum EDefine
	{
		SpriteNorIcon,
		SpriteFinish,
		SpriteScore,
		TxtTarget
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(BossPilingScoreTabInfo data, bool isSelected, int gridIndex)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!data.IsAchieve);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(data.IsAchieve);
		}
		string resourceId = BossPilingDefine.BossPilingScoreTexMap[data.Quality];
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(2), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "BossPilingActivity_DungeonDetail04", new _003C_003Ez__ReadOnlySingleElementList<object>(data.BossHp));
		FColor changeColor = ((UUIItem)GetText(3)).changeColor;
		UUIText? text = GetText(3);
		bool isAchieve = data.IsAchieve;
		Nullable val = changeColor;
		((UUIItem)text).SetChangeColor(isAchieve, ref val);
	}
}
