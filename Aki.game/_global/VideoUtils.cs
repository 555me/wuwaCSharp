using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

public class VideoUtils
{
	public static readonly int DoubleClickInterval = 800;

	public static readonly int HideSkipBtnInterval = 10000;

	public static readonly int ClickCount = 2;

	public static readonly int FramePerSecond = 30;

	public static readonly float MillisecondPerFrame = 33.33f;

	public static readonly float FramePerMillisecond = 0.03f;

	public static bool HasNoPauseSeq(IList<IProgramSpecialConfigBase>? specialConfigs)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (specialConfigs == null)
		{
			return false;
		}
		for (int i = 0; i < specialConfigs.Count; i++)
		{
			IProgramSpecialConfigBase val = specialConfigs[i];
			if (val != null && (int)val.Type == 1)
			{
				return true;
			}
		}
		return false;
	}

	public static string? GetReplaceMaterialPath(IList<IProgramSpecialConfigBase>? specialConfigs, IProgramSpecialConfigBase? legacyConfig)
	{
		string text = null;
		if (specialConfigs != null)
		{
			for (int i = 0; i < specialConfigs.Count; i++)
			{
				IProgramSpecialConfigBase val = specialConfigs[i];
				IMp4UiReplaceMaterial val2 = (IMp4UiReplaceMaterial)(object)((val is IMp4UiReplaceMaterial) ? val : null);
				if (val2 != null && !string.IsNullOrEmpty(val2.Mp4UiReplaceMaterial))
				{
					if (text == null)
					{
						text = val2.Mp4UiReplaceMaterial;
						continue;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("firstPath", text);
					buffer[1] = ("ignoredPath", val2.Mp4UiReplaceMaterial);
					instance.Warn((ELogModule)136, (ELogAuthor)119, "ProgramSpecialConfigs存在多个Mp4UiReplaceMaterial配置，仅首个生效", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		IMp4UiReplaceMaterial val3 = (IMp4UiReplaceMaterial)(object)((legacyConfig is IMp4UiReplaceMaterial) ? legacyConfig : null);
		if (val3 != null && !string.IsNullOrEmpty(val3.Mp4UiReplaceMaterial))
		{
			return val3.Mp4UiReplaceMaterial;
		}
		return null;
	}
}
