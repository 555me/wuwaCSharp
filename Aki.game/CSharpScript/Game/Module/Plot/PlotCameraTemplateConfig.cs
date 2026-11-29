using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Plot;

public class PlotCameraTemplateConfig : ConfigBase
{
	private static PlotCameraTemplateConfig? _Instance;

	public static PlotCameraTemplateConfig Instance => _Instance;

	public Nullable GetCameraTemplateConfig(int id)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigFlowTemplateDataById.GetConfig(id, false);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)43, "找不到相机模板配置", new ReadOnlySpan<(string, object)>(("CameraTemplate ID", (object)id)));
			return null;
		}
		return config.Value;
	}

	public static PlotCameraTemplateConfig GetOrCreateInstance()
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
		_Instance = new PlotCameraTemplateConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PlotCameraTemplateConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
