using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleAreaProgressItem : GridProxyAbstract<MoraleAreaProgressData>
{
	private enum EChildType
	{
		SpriteProgress
	}

	public MoraleAreaProgressData ItemData;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(MoraleAreaProgressData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		SetUiProgressByScore(data.StartScore);
	}

	private float GetProgress(int score)
	{
		if (score >= ItemData.TargetScore)
		{
			return 1f;
		}
		return (float)(score - ItemData.LastTargetScore) / (float)(ItemData.TargetScore - ItemData.LastTargetScore);
	}

	private void SetUiProgress(float percent)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(percent);
		}
	}

	public void SetUiProgressByScore(int score)
	{
		SetUiProgress(GetProgress(score));
	}
}
