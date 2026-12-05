using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using AkiClient.Game.Aki.UI.Framework;
using CSharpScript.Game.LevelGamePlay.StaticScene.Preprocessor;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class FloatingSubtitleLanguageUtil : Singleton
{
	private const char SPACE_MARK = '#';

	private const string SPACE_GLYPH = "\u3000";

	private const float SPACE_SIZE_RATIO = 0.465f;

	private const float LAYOUT_BASE_FONT_SIZE = 110f;

	private static FloatingSubtitleLanguageUtil? _instance;

	public static FloatingSubtitleLanguageUtil Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new FloatingSubtitleLanguageUtil();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public float GetFontSize(FloatingSubtitle3D config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		float langFontSize = GetLangFontSize(config);
		if (!(langFontSize > 0f))
		{
			return config.Size;
		}
		return langFontSize;
	}

	public void EnableTextAdaptSize(UUIText? text)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		if (text == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)text).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(BP_3DTextAdaptSize_C.StaticClass())) : null);
		}
		if (obj is BP_3DTextAdaptSize_C bP_3DTextAdaptSize_C)
		{
			bP_3DTextAdaptSize_C.Vertical = FloatingSubtitleLanguageDiffPreprocessor.Instance.GetLayoutTag() == "VT";
			bP_3DTextAdaptSize_C.AdaptEnabled = true;
		}
	}

	public float GetLayoutScale(float fontSize)
	{
		if (!(fontSize > 0f))
		{
			return 1f;
		}
		return fontSize / 110f;
	}

	public int GetSpaceSize(float fontSize)
	{
		if (!(fontSize > 0f))
		{
			return 0;
		}
		return Math.Max(1, (int)MathF.Round(fontSize * 0.465f));
	}

	public void ApplySpaceMark(UUIText? text)
	{
		if (text != null)
		{
			RefreshSpaceMark(text, text.GetText(), GetSpaceSize(text.GetSize()));
		}
	}

	public bool RefreshSpaceMark(UUIText? text, string rawText, int spaceSize)
	{
		if (text == null || spaceSize <= 0 || FloatingSubtitleLanguageDiffPreprocessor.Instance.GetLayoutTag() != "VT")
		{
			return false;
		}
		string text2 = ReplaceSpaceMark(rawText, spaceSize);
		if (text2 == null)
		{
			return false;
		}
		text.SetRichText(true);
		text.SetText(text2, true);
		return true;
	}

	private string? ReplaceSpaceMark(string text, int spaceSize)
	{
		if (string.IsNullOrEmpty(text) || text.IndexOf('#') < 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(text.Length + 32);
		bool flag = false;
		bool flag2 = false;
		foreach (char c in text)
		{
			switch (c)
			{
			case '<':
				flag = true;
				break;
			case '>':
				flag = false;
				break;
			default:
				if (!flag && c == '#')
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(39, 2, stringBuilder2);
					handler.AppendLiteral("<size=");
					handler.AppendFormatted(spaceSize);
					handler.AppendLiteral("><color=#00000000>");
					handler.AppendFormatted("\u3000");
					handler.AppendLiteral("</color></size>");
					stringBuilder2.Append(ref handler);
					flag2 = true;
					continue;
				}
				break;
			}
			stringBuilder.Append(c);
		}
		if (!flag2)
		{
			return null;
		}
		return stringBuilder.ToString();
	}

	public Dictionary<string, float> GetScaleMap(string sequenceName)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		IReadOnlyList<FloatingSubtitle2D> configList = ConfigFloatingSubtitle2DAll.GetConfigList(true);
		if (configList == null)
		{
			return dictionary;
		}
		foreach (FloatingSubtitle2D item in configList)
		{
			FloatingSubtitle2D current = item;
			if (!(current.SequenceName != sequenceName))
			{
				float langScale = GetLangScale(current);
				dictionary[current.TextKey] = ((langScale > 0f) ? langScale : 1f);
			}
		}
		return dictionary;
	}

	private float GetLangFontSize(FloatingSubtitle3D config)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected I4, but got Unknown
		return LanguageSystem.Instance.PackageLanguageType switch
		{
			(ELanguageType)0L => config.SizeEn, 
			(ELanguageType)1L => config.SizeJa, 
			(ELanguageType)2L => config.SizeKo, 
			(ELanguageType)3L => config.SizeRu, 
			(ELanguageType)4L => config.SizeZhHant, 
			(ELanguageType)5L => config.SizeDe, 
			(ELanguageType)6L => config.SizeEs, 
			(ELanguageType)7L => config.SizePt, 
			(ELanguageType)8L => config.SizeIdn, 
			(ELanguageType)9L => config.SizeFr, 
			(ELanguageType)10L => config.SizeVi, 
			(ELanguageType)11L => config.SizeTh, 
			_ => 0f, 
		};
	}

	private float GetLangScale(FloatingSubtitle2D config)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected I4, but got Unknown
		return LanguageSystem.Instance.PackageLanguageType switch
		{
			(ELanguageType)0L => config.ScaleEn, 
			(ELanguageType)1L => config.ScaleJa, 
			(ELanguageType)2L => config.ScaleKo, 
			(ELanguageType)3L => config.ScaleRu, 
			(ELanguageType)4L => config.ScaleZhHant, 
			(ELanguageType)5L => config.ScaleDe, 
			(ELanguageType)6L => config.ScaleEs, 
			(ELanguageType)7L => config.ScalePt, 
			(ELanguageType)8L => config.ScaleIdn, 
			(ELanguageType)9L => config.ScaleFr, 
			(ELanguageType)10L => config.ScaleVi, 
			(ELanguageType)11L => config.ScaleTh, 
			_ => 0f, 
		};
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		FloatingSubtitleLanguageUtil? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static FloatingSubtitleLanguageUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
