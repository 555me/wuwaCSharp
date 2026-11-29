using System;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

public class I18nUtils
{
	public static string? GetI18nPathAtCurrentLanguage(string key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigI18nResourcesById.GetConfig(key, true);
		if (!config.HasValue)
		{
			return null;
		}
		I18nResources value = config.Value;
		Nullable config2 = ConfigI18nTexturesById.GetConfig(value.TextureRef, true);
		if (!config2.HasValue)
		{
			return null;
		}
		string text = null;
		I18nTextures value2;
		switch (LanguageSystem.Instance.PackageLanguage)
		{
		case "zh-Hans":
			value2 = config2.Value;
			text = value2.ZhHans;
			break;
		case "zh-Hant":
			value2 = config2.Value;
			text = value2.ZhHant;
			break;
		case "en":
			value2 = config2.Value;
			text = value2.En;
			break;
		case "ja":
			value2 = config2.Value;
			text = value2.Ja;
			break;
		case "ko":
			value2 = config2.Value;
			text = value2.Ko;
			break;
		case "ru":
			value2 = config2.Value;
			text = value2.Ru;
			break;
		case "de":
			value2 = config2.Value;
			text = value2.De;
			break;
		case "es":
			value2 = config2.Value;
			text = value2.Es;
			break;
		case "pt":
			value2 = config2.Value;
			text = value2.Pt;
			break;
		case "id":
			value2 = config2.Value;
			text = value2.Idn;
			break;
		case "fr":
			value2 = config2.Value;
			text = value2.Fr;
			break;
		case "vi":
			value2 = config2.Value;
			text = value2.Vi;
			break;
		case "th":
			value2 = config2.Value;
			text = value2.Th;
			break;
		}
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		value2 = config2.Value;
		if (!StringUtils.IsEmpty(value2.HandleType))
		{
			value2 = config2.Value;
			if (value2.HandleType == "main_player")
			{
				return ParseGenderContent(text, PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male);
			}
			value2 = config2.Value;
			if (value2.HandleType == "main_player_new")
			{
				return ParseGenderContentNew(text, PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male);
			}
		}
		return text;
	}

	public static string? GetI18nPlotAudioMediaName(string key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigI18nResourcesById.GetConfig(key, true);
		if (!config.HasValue)
		{
			return null;
		}
		I18nResources value = config.Value;
		Nullable config2 = ConfigPlotAudioById.GetConfig(value.PlotAudioRef, true);
		if (!config2.HasValue)
		{
			return null;
		}
		return PlotAudioModel.Instance.GetExternalSourcesMediaName(config2.Value);
	}

	private static string ParseGenderContent(string content, bool isMale)
	{
		if (StringUtils.IsEmpty(content))
		{
			return "";
		}
		return new Regex("\\{Male:(.*?),Female:(.*?)\\}").Replace(content, (Match match) =>
		{
			string value = match.Groups[1].Value;
			string value2 = match.Groups[2].Value;
			return (!isMale) ? value2 : value;
		});
	}

	private static string ParseGenderContentNew(string content, bool isMale)
	{
		if (StringUtils.IsEmpty(content))
		{
			return "";
		}
		Match match = new Regex("\\{Male:(?<quote1>['\"])(?<maleText>.*?)\\1,Female:(?<quote2>['\"])(?<femaleText>.*?)\\3\\}").Match(content);
		return (isMale ? match.Groups["maleText"].Value : match.Groups["femaleText"].Value) ?? "";
	}

	public static void SetRenderComponentTextByTextId(UTextRenderComponent textRenderComponent, string textId)
	{
		if (textRenderComponent != null && ((UnrealObject)textRenderComponent).IsValid())
		{
			textRenderComponent.SetText(ConfigMultiTextLang.GetLocalTextNew(textId, (string)null) ?? "");
		}
	}

	public static void SetI18nBillboardComponentSpriteById(UBillboardComponent spriteComponent, string id)
	{
		string i18nPathAtCurrentLanguage = GetI18nPathAtCurrentLanguage(id);
		if (i18nPathAtCurrentLanguage != null)
		{
			UTexture2D sprite = ResourceSystem.Instance.Load<UTexture2D>(i18nPathAtCurrentLanguage, "Ui.PlotUi");
			spriteComponent.SetSprite(sprite);
		}
	}
}
