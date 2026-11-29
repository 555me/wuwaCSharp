using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;

[Config(0)]
public class ActivityDirectTrainConfig : ConfigBase
{
	private static ActivityDirectTrainConfig? _Instance;

	public static ActivityDirectTrainConfig Instance => _Instance;

	public Nullable GetDirectTrainActivityConfById(int activityId)
	{
		return ConfigDirectTrainActivityById.GetConfig(activityId, true);
	}

	public Nullable GetDirectTrainMainConfByActivityId(int activityId)
	{
		return ConfigDirectTrainMainByActivityId.GetConfig(activityId, true);
	}

	public Nullable GetDirectTrainHighlightConfById(int id)
	{
		return ConfigDirectTrainHighlightById.GetConfig(id, true);
	}

	public static ActivityDirectTrainConfig GetOrCreateInstance()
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
		_Instance = new ActivityDirectTrainConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityDirectTrainConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
