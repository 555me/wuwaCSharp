using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Typing;

[Config(0)]
public class ErrorCodeConfig : ConfigBase
{
	private int ForceShowDebugTextType = 1;

	private static ErrorCodeConfig? _Instance;

	public static ErrorCodeConfig Instance => _Instance;

	public void SetForceShowDebugErrorType(int isShipping)
	{
		ForceShowDebugTextType = isShipping;
	}

	public Nullable GetConfigByCode(ErrorCode code)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected I4, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigErrorCodeById.GetConfig((int)code, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)49, (ELogAuthor)8, "没有错误码配置", new ReadOnlySpan<(string, object)>(("code", (object)code)));
		}
		return config;
	}

	public string GetTextByErrorId(ErrorCode code)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Nullable configByCode = GetConfigByCode(code);
		if (!configByCode.HasValue)
		{
			return string.Empty;
		}
		KuroApplication.IsBuildShipping();
		ErrorCode value = configByCode.Value;
		if (string.IsNullOrEmpty(value.Text))
		{
			return TextConfig.Instance.GetTextById("UnknownErrorCodeText");
		}
		value = configByCode.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Text, (string)null) ?? string.Empty;
	}

	public string GetTextKeyByErrorId(ErrorCode code)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable configByCode = GetConfigByCode(code);
		if (!configByCode.HasValue)
		{
			return string.Empty;
		}
		ErrorCode value = configByCode.Value;
		if (string.IsNullOrEmpty(value.Text))
		{
			return TextConfig.Instance.GetTextContentIdById("UnknownErrorCodeText");
		}
		value = configByCode.Value;
		return value.Text;
	}

	public bool IsTipsOnly(ErrorCode code)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable configByCode = GetConfigByCode(code);
		if (!configByCode.HasValue)
		{
			return false;
		}
		ErrorCode valueOrDefault = configByCode.GetValueOrDefault();
		return valueOrDefault.IsTip;
	}

	public static ErrorCodeConfig GetOrCreateInstance()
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
		_Instance = new ErrorCodeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ErrorCodeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
