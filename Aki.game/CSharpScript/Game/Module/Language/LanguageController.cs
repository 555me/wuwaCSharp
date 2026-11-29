using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Language;

[Controller(0)]
public class LanguageController : ControllerBase
{
	private static LanguageController? _Instance;

	public static LanguageController Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		return true;
	}

	private void OnAddEvents()
	{
		EventSystem.Instance.Add<string, string>(EEventName.TextLanguageChange, OnLanguageChange);
	}

	private void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<string, string>(EEventName.TextLanguageChange, OnLanguageChange);
	}

	private void OnLanguageChange(string oldLanguage, string newLanguage)
	{
		int languageType = LanguageSystem.Instance.GetLanguageDefineByCode(newLanguage).LanguageType;
		RequestSetLanguage(languageType);
	}

	public void RequestSetLanguage(int languageCode)
	{
		LanguageSettingUpdateRequest val = LanguageSettingUpdateRequest.Create();
		val.Language = languageCode;
		Net.Instance.Call((ERequestMessageId)16682, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			LanguageSettingUpdateResponse val2 = (LanguageSettingUpdateResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26500);
			}
		}), 0);
	}

	public static LanguageController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new LanguageController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LanguageController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
