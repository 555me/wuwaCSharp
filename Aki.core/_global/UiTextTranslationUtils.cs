using System;
using Aki.Config;
using UnrealEngine;

public class UiTextTranslationUtils : IStaticVariableResetter
{
	public static ULGUIFontData_BaseObject? AkiFontData;

	public static bool TextShowTranslateId;

	static UiTextTranslationUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private static void FixBestFit(UUIText uiText)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)uiText.overflowType == 1)
		{
			uiText.bBestFit = uiText.verticalOverflowBestFitSwitch;
		}
	}

	public static void TranslateText(UUIText uiText)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (uiText.TranslateId == 0)
		{
			uiText.text = "";
			return;
		}
		Nullable config = ConfigPrefabTextItemByItemId.GetConfig((long)uiText.TranslateId, true);
		if (config.HasValue)
		{
			FixBestFit(uiText);
			PrefabTextItem value = config.Value;
			uiText.ShowTextNew(value.Text);
		}
	}

	private static void HandleTextComponentRichText(string textKey, UUIText uiText)
	{
		uiText.SetGameRichText(true);
		uiText.SetRichText(true);
	}

	private static string? GetLocalTextNew(string textKey, UUIText uiText, bool isMainText)
	{
		if (TextShowTranslateId)
		{
			return uiText.TranslateId.ToString();
		}
		HandleTextComponentRichText(textKey, uiText);
		string text = null;
		text = ConfigMultiTextLang.GetLocalTextNew(textKey, (string)null);
		if (isMainText)
		{
			if (text == null)
			{
				text = uiText.GetText();
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("控件Id", uiText.TranslateId);
				buffer[1] = ("控件自身文本", text);
				instance.Warn((ELogModule)202, (ELogAuthor)10, "[GetLocalTextNew]预制体固定文本多语言切换失败，该文本控件Id还没有收集到，将显示预制体上的文本", buffer);
			}
			if (text != uiText.GetText())
			{
				FixBestFit(uiText);
			}
		}
		else if (text == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)10, "[GetLocalTextNew]格式化字符串传入的表名与文本id无效", ("文本id", (object)textKey));
		}
		return text;
	}

	public static void GmReplaceText(UUIText uiText)
	{
		if (AkiFontData != null)
		{
			uiText.SetFont(AkiFontData);
		}
	}

	public static void Initialize()
	{
		FLGUITextTranslateDelegate val = DelegateUtils.ToManualReleaseDelegate<FLGUITextTranslateDelegate>((Delegate)new Action<UUIText>(TranslateText));
		UUIText.SetTextTranslateDelegate(ref val);
		FLocalTextNewDelegate val2 = DelegateUtils.ToManualReleaseDelegate<FLocalTextNewDelegate>((Delegate)new Func<string, UUIText, bool, string>(GetLocalTextNew));
		UUIText.SetLocalTextNewDelegate(ref val2);
	}

	public static void Destroy()
	{
		FLGUITextTranslateDelegate val = null;
		UUIText.SetTextTranslateDelegate(ref val);
		FLocalTextDelegate val2 = null;
		UUIText.SetLocalTextDelegate(ref val2);
		FLocalTextNewDelegate val3 = null;
		UUIText.SetLocalTextNewDelegate(ref val3);
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<UUIText>(TranslateText));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Func<string, UUIText, bool, string>(GetLocalTextNew));
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		AkiFontData = null;
		TextShowTranslateId = false;
	}
}
