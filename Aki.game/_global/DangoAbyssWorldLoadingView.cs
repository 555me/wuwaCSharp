using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DangoAbyssWorldLoadingView : LoadingViewBase
{
	private class EChildType
	{
		public const int Progress = 0;

		public const int NiagaraParent = 1;

		public const int NiagaraItem = 2;

		public const int LoadingText = 3;
	}

	private float FullSize;

	public DangoAbyssWorldLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIItem? item = GetItem(1);
		FullSize = ((item != null) ? item.Width : 0f);
	}

	protected override void UpdateProgressRate(float rate)
	{
		SetTextureProgressRate(0, rate);
		float anchorOffsetX = FullSize * rate;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetAnchorOffsetX(anchorOffsetX);
		}
	}

	protected override void UpdateProgressValue(float value)
	{
		SetTextProgressValue(3, value, "%");
	}

	protected override void OnLevelSequencePlayerBandStateChange(bool state)
	{
		PlaySequence("Loop");
	}
}
