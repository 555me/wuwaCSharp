using System;
using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

[Config(0)]
public class UiNavigationConfig : ConfigBase
{
	private static UiNavigationConfig? _Instance;

	public static UiNavigationConfig Instance => _Instance;

	public bool GetHighlightWhenMouseMoveOut()
	{
		bool? boolConfig = ConfigCommonParamById.GetBoolConfig("highlight_when_mouse_moveout");
		if (!boolConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "鼠标移出button表现参数找不到, 请检测c.参数字段\"highlight_when_mouse_moveout\"", default(ReadOnlySpan<(string, object)>));
		}
		return boolConfig == true;
	}

	public bool GetMobileHighlight()
	{
		bool? boolConfig = ConfigCommonParamById.GetBoolConfig("mobile_highlight");
		if (!boolConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "移动端是否显示按钮高亮参数找不到, 请检测c.参数字段\"mobile_highlight\"", default(ReadOnlySpan<(string, object)>));
		}
		return boolConfig == true;
	}

	public bool GetPcPress()
	{
		bool? boolConfig = ConfigCommonParamById.GetBoolConfig("pc_press");
		if (!boolConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "PC端是否显示按钮按下参数找不到, 请检测c.参数字段\"pc_press\"", default(ReadOnlySpan<(string, object)>));
		}
		return boolConfig == true;
	}

	public float GetNavigateTolerance()
	{
		float? floatConfig = ConfigCommonParamById.GetFloatConfig("navigate_tolerance");
		if (!floatConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "导航组同向误差找不到, 请检测c.参数字段\"navigate_tolerance\"", default(ReadOnlySpan<(string, object)>));
		}
		return floatConfig.GetValueOrDefault();
	}

	public Nullable GetHotKeyViewConfig(int id)
	{
		Nullable config = ConfigHotKeyViewById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "热键界面配置找不到", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public Nullable GetHotKeyMapConfig(int id)
	{
		if (id == -1)
		{
			return null;
		}
		Nullable config = ConfigHotKeyMapById.GetConfig(id, true);
		if (!config.HasValue && id != -1)
		{
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "热键映射配置找不到", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public Nullable GetHotKeyTypeConfig(int id)
	{
		return ConfigHotKeyTypeById.GetConfig(id, true);
	}

	public Nullable GetHotKeyIconConfig(string keyName, bool warnOnly = false)
	{
		Nullable config = ConfigHotKeyIconByKeyName.GetConfig(keyName, true);
		if (!config.HasValue)
		{
			if (warnOnly)
			{
				Log.Instance.Warn((ELogModule)152, (ELogAuthor)10, "快捷键图标配置找不到", new ReadOnlySpan<(string, object)>(("keyName", (object)keyName)));
			}
			else
			{
				Log.Instance.Warn((ELogModule)152, (ELogAuthor)10, "快捷键图标配置找不到", new ReadOnlySpan<(string, object)>(("keyName", (object)keyName)));
			}
		}
		return config;
	}

	public string? GetHotKeyText(string id)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHotKeyTextByTextId.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "快捷键文本配置找不到", new ReadOnlySpan<(string, object)>(("TextId", (object)id)));
		}
		if (!config.HasValue)
		{
			return null;
		}
		HotKeyText valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.Name;
	}

	public string? GetHotKeyIcon(string keyName, bool warnOnly = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable hotKeyIconConfig = GetHotKeyIconConfig(keyName, warnOnly);
		if (!hotKeyIconConfig.HasValue)
		{
			return null;
		}
		HotKeyIcon valueOrDefault = hotKeyIconConfig.GetValueOrDefault();
		return valueOrDefault.Icon;
	}

	public static UiNavigationConfig GetOrCreateInstance()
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
		_Instance = new UiNavigationConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static UiNavigationConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
