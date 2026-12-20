using System;
using System.Collections.Generic;
using System.Text;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.SceneGuide;

public class SceneGuideOpenParam
{
	public string TidText = string.Empty;

	public string EdTidText = string.Empty;

	public readonly List<SceneGuideActionIconConfig> IconConfigList = new List<SceneGuideActionIconConfig>();

	public readonly List<string> MobileIconPathList = new List<string>();

	public int MinDist;

	public int MaxDist;

	public float MinScale = 1f;

	public float MaxScale = 1f;

	public ESceneTextGuideUiScaleType ScaleType;

	public static SceneGuideOpenParam Parse(Dictionary<string, string>? paramMap)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		SceneGuideOpenParam sceneGuideOpenParam = new SceneGuideOpenParam();
		if (paramMap == null)
		{
			Log.Instance.Warn((ELogModule)167, (ELogAuthor)75, "[SceneGuideOpenParam]打开参数为空", default(ReadOnlySpan<(string, object)>));
			return sceneGuideOpenParam;
		}
		sceneGuideOpenParam.TidText = paramMap.GetValueOrDefault("TidText") ?? string.Empty;
		sceneGuideOpenParam.EdTidText = paramMap.GetValueOrDefault("EdTidText") ?? string.Empty;
		sceneGuideOpenParam.MinDist = ParseInt(paramMap.GetValueOrDefault("MinDist"), 0);
		sceneGuideOpenParam.MaxDist = ParseInt(paramMap.GetValueOrDefault("MaxDist"), 0);
		sceneGuideOpenParam.MinScale = ParseFloat(paramMap.GetValueOrDefault("MinScale"), 1f);
		sceneGuideOpenParam.MaxScale = ParseFloat(paramMap.GetValueOrDefault("MaxScale"), 1f);
		sceneGuideOpenParam.ScaleType = (ESceneTextGuideUiScaleType)ParseInt(paramMap.GetValueOrDefault("ScaleType"), 0);
		DecodeIconList(paramMap.GetValueOrDefault("IconList"), sceneGuideOpenParam.IconConfigList);
		DecodeMobileIconList(paramMap.GetValueOrDefault("MobileIconList"), sceneGuideOpenParam.MobileIconPathList);
		return sceneGuideOpenParam;
	}

	public static string EncodeIconList(IReadOnlyList<SceneGuideActionIconConfig> iconConfigList)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SceneGuideActionIconConfig iconConfig in iconConfigList)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(';');
			}
			stringBuilder.Append(iconConfig.Id);
			stringBuilder.Append('|');
			stringBuilder.Append(iconConfig.ActionName);
		}
		return stringBuilder.ToString();
	}

	public static string EncodeMobileIconList(IReadOnlyList<string>? mobileIconPathList)
	{
		if (mobileIconPathList == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string mobileIconPath in mobileIconPathList)
		{
			if (!string.IsNullOrEmpty(mobileIconPath))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(';');
				}
				stringBuilder.Append(mobileIconPath);
			}
		}
		return stringBuilder.ToString();
	}

	private static void DecodeIconList(string? encoded, List<SceneGuideActionIconConfig> outList)
	{
		outList.Clear();
		if (string.IsNullOrEmpty(encoded))
		{
			return;
		}
		string[] array = encoded.Split(';');
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				string[] array2 = text.Split('|');
				SceneGuideActionIconConfig sceneGuideActionIconConfig = new SceneGuideActionIconConfig();
				if (array2.Length != 0 && int.TryParse(array2[0], out var result))
				{
					sceneGuideActionIconConfig.Id = result;
				}
				if (array2.Length > 1)
				{
					sceneGuideActionIconConfig.ActionName = array2[1];
				}
				outList.Add(sceneGuideActionIconConfig);
			}
		}
	}

	private static void DecodeMobileIconList(string? encoded, List<string> outList)
	{
		outList.Clear();
		if (string.IsNullOrEmpty(encoded))
		{
			return;
		}
		string[] array = encoded.Split(';');
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				outList.Add(text);
			}
		}
	}

	private static float ParseFloat(string? value, float defaultValue)
	{
		if (string.IsNullOrEmpty(value))
		{
			return defaultValue;
		}
		if (!float.TryParse(value, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	private static int ParseInt(string? value, int defaultValue)
	{
		if (string.IsNullOrEmpty(value))
		{
			return defaultValue;
		}
		if (!int.TryParse(value, out var result))
		{
			return defaultValue;
		}
		return result;
	}
}
