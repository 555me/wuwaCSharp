using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Plot;

public class PlotMontageConfig : ConfigBase
{
	private static PlotMontageConfig? _Instance;

	public static PlotMontageConfig Instance => _Instance;

	public Nullable GetPlotMontageConfig(int id)
	{
		Nullable config = ConfigMontageDataById.GetConfig(id, false);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)112, (ELogAuthor)43, "找不到剧情蒙太奇配置", new ReadOnlySpan<(string, object)>(("Montage ID", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetPlotAbpMontageConfig(int id)
	{
		Nullable config = ConfigAbpMontageDataById.GetConfig(id, false);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)112, (ELogAuthor)39, "找不到剧情ABP蒙太奇配置", new ReadOnlySpan<(string, object)>(("Montage ID", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetOverlayAbpMontageConfig(int id)
	{
		Nullable config = ConfigOverlayAbpMontageDataById.GetConfig(id, false);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)112, (ELogAuthor)43, "找不到剧情叠加ABP蒙太奇配置", new ReadOnlySpan<(string, object)>(("Montage ID", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetAbpStateConfig(string path)
	{
		Nullable config = ConfigAbpStateByAbp.GetConfig(path, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)112, (ELogAuthor)51, "多状态ABP找不到状态定义", new ReadOnlySpan<(string, object)>(("ABP Path", (object)path)));
			return null;
		}
		return config;
	}

	public static PlotMontageConfig GetOrCreateInstance()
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
		_Instance = new PlotMontageConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PlotMontageConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
