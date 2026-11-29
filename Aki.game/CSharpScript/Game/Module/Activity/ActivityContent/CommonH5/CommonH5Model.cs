using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CommonH5;

[Model(0)]
public class CommonH5Model : ModelBase
{
	private static CommonH5Model? _Instance;

	public static CommonH5Model Instance => _Instance;

	public CommonH5Data? GetActivityData()
	{
		List<ActivityBaseData> activitiesByType = ActivityModel.Instance.GetActivitiesByType(84);
		if (activitiesByType.Count > 0)
		{
			return activitiesByType[0] as CommonH5Data;
		}
		return null;
	}

	public void OnActivityDataNotify(H5ViewActivityDataNotify data)
	{
		CommonH5Data activityData = GetActivityData();
		if (activityData != null)
		{
			activityData.ChangeServerRedDotState(data.ActivityData.RedDot);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
		}
	}

	public bool GetRedDotState()
	{
		return GetActivityData()?.RedPointShowState ?? false;
	}

	public void SaveClickRedDotState()
	{
		GetActivityData()?.SaveClickRedDotState();
	}

	public static CommonH5Model GetOrCreateInstance()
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
		_Instance = new CommonH5Model();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CommonH5Model()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
