using System;
using Aki.Config;

[Config(0)]
public class InfoDisplayModuleConfig : ConfigBase
{
	private static InfoDisplayModuleConfig? _Instance;

	public static InfoDisplayModuleConfig Instance => _Instance;

	private Nullable GetInfoDisplayConfig(int id)
	{
		return ConfigInfoDisplayById.GetConfig(id, true) ?? ((Nullable)null);
	}

	public int GetInfoDisplayType(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable infoDisplayConfig = GetInfoDisplayConfig(id);
		if (infoDisplayConfig.HasValue)
		{
			InfoDisplay value = infoDisplayConfig.Value;
			return value.Type;
		}
		return 0;
	}

	public string GetInfoDisplayTitle(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Nullable infoDisplayConfig = GetInfoDisplayConfig(id);
		if (infoDisplayConfig.HasValue)
		{
			InfoDisplay value = infoDisplayConfig.Value;
			if (string.IsNullOrEmpty(value.Title))
			{
				return "";
			}
			value = infoDisplayConfig.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null) ?? "";
		}
		return "";
	}

	public string GetInfoDisplayDesc(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Nullable infoDisplayConfig = GetInfoDisplayConfig(id);
		if (infoDisplayConfig.HasValue)
		{
			InfoDisplay value = infoDisplayConfig.Value;
			if (string.IsNullOrEmpty(value.Text))
			{
				return "";
			}
			value = infoDisplayConfig.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Text, (string)null) ?? "";
		}
		return "";
	}

	public string GetInfoDisplayAudio(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable infoDisplayConfig = GetInfoDisplayConfig(id);
		if (infoDisplayConfig.HasValue)
		{
			InfoDisplay value = infoDisplayConfig.Value;
			return value.Audio;
		}
		return "";
	}

	public string GetInfoDisplayBgStamp(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable infoDisplayConfig = GetInfoDisplayConfig(id);
		if (infoDisplayConfig.HasValue)
		{
			InfoDisplay value = infoDisplayConfig.Value;
			return value.Background;
		}
		return "";
	}

	public string[] GetInfoDisplayPictures(int id)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Nullable infoDisplayConfig = GetInfoDisplayConfig(id);
		string[] result = new string[0];
		if (infoDisplayConfig.HasValue)
		{
			InfoDisplay value = infoDisplayConfig.Value;
			if (value.Picture != "")
			{
				value = infoDisplayConfig.Value;
				return value.Picture.Split(',');
			}
		}
		return result;
	}

	public string GetInfoDisplayEntryAudio(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable infoDisplayConfig = GetInfoDisplayConfig(id);
		if (infoDisplayConfig.HasValue)
		{
			InfoDisplay value = infoDisplayConfig.Value;
			return value.EntryAudio;
		}
		return "";
	}

	public string GetInfoDisplayExitAudio(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable infoDisplayConfig = GetInfoDisplayConfig(id);
		if (infoDisplayConfig.HasValue)
		{
			InfoDisplay value = infoDisplayConfig.Value;
			return value.ExitAudio;
		}
		return "";
	}

	public static InfoDisplayModuleConfig GetOrCreateInstance()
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
		_Instance = new InfoDisplayModuleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InfoDisplayModuleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
