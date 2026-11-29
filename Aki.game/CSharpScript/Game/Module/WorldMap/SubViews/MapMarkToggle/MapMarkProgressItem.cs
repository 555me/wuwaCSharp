using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.MapMarkToggle;

public class MapMarkProgressItem : GridProxyAbstract<IMapMarkProgressItemData>
{
	public static class EChildType
	{
		public const int TextName = 0;

		public const int TextSettingNum = 1;

		public const int Slider = 2;
	}

	private IMapMarkProgressItemData? DataParam;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISliderComponent));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IMapMarkProgressItemData data, bool isSelected, int gridIndex)
	{
		DataParam = data;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(data.NameId);
		}
		float progress = data.Progress;
		UUISliderComponent slider = GetSlider(2);
		if (slider != null)
		{
			slider.SetMinValue(data.ProgressMin, false, false);
			slider.SetMaxValue(data.ProgressMax, false, false);
			slider.SetValue(progress, true);
			slider.OnValueChangeCb.Bind((Action<float>)SetProgressCallback);
		}
		float num = progress / DataParam.ProgressMax * 100f;
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(num.ToString("F0"), true);
		}
	}

	private void SetProgressCallback(float progress)
	{
		DataParam?.SetProgressCallback?.Invoke(progress);
		float num = progress / DataParam.ProgressMax * 100f;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(num.ToString("F0"), true);
		}
	}
}
