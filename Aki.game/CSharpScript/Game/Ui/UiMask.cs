using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class UiMask
{
	private const int MASK_DESTROY_TIME = 2000;

	private readonly Dictionary<string, MaskData> MaskDataMap = new Dictionary<string, MaskData>();

	private void RemoveMaskTimer(MaskData maskData)
	{
		if (maskData.Timer != null)
		{
			TimerSystem.Instance.Remove(maskData.Timer);
			maskData.Timer = null;
		}
	}

	private TimerHandle? CreateTimer(string maskTag, int count)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		return TimerSystem.Instance.Delay((TTimerAction)((float arg) =>
		{
			Log.Instance.Info((ELogModule)208, (ELogAuthor)10, "[UiMask]超过保底时间,定时器执行逻辑,解除遮罩", new ReadOnlySpan<(string, object)>(("MaskTag", (object)maskTag)));
			ClearMaskData(maskTag);
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}

	private void AddMaskTimer(MaskData maskData)
	{
		maskData.Timer = CreateTimer(maskData.Tag, maskData.Count);
		UiLayer.Instance.SetShowMaskLayer(maskData.Tag, show: true);
	}

	private void AddMaskData(string maskTag)
	{
		if (MaskDataMap.TryGetValue(maskTag, out MaskData value))
		{
			RemoveMaskTimer(value);
			value.Count++;
			AddMaskTimer(value);
			return;
		}
		value = new MaskData
		{
			Tag = maskTag,
			Timer = null,
			Count = 1
		};
		MaskDataMap[maskTag] = value;
		AddMaskTimer(value);
	}

	private void RemoveMaskData(string maskTag)
	{
		if (MaskDataMap.TryGetValue(maskTag, out MaskData value))
		{
			value.Count--;
			if (value.Count <= 0)
			{
				RemoveMaskTimer(value);
				ClearMaskData(maskTag);
			}
		}
	}

	private void ClearMaskData(string maskTag)
	{
		MaskDataMap.Remove(maskTag);
		UiLayer.Instance.SetShowMaskLayer(maskTag, show: false);
	}

	public void SetMask(string maskTag, bool value)
	{
		if (value)
		{
			AddMaskData(maskTag);
		}
		else
		{
			RemoveMaskData(maskTag);
		}
	}
}
