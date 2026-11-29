using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonGuideModel : ModelBase
{
	private int CurrentInstanceDungeonGuideType;

	private int CurrentInstanceDungeonGuideValue;

	private static InstanceDungeonGuideModel? _Instance;

	public static InstanceDungeonGuideModel Instance => _Instance;

	public int GetCurrentInstanceDungeonGuideType()
	{
		return CurrentInstanceDungeonGuideType;
	}

	public int GetCurrentInstanceDungeonGuideValue()
	{
		return CurrentInstanceDungeonGuideValue;
	}

	public void RefreshCurrentDungeonGuide()
	{
		(CurrentInstanceDungeonGuideType, CurrentInstanceDungeonGuideValue) = InstanceDungeonConfig.Instance.GetGuide(CreatureModel.Instance.GetInstanceId());
		EventSystem.Instance.Emit(EEventName.DungeonGuideChange);
	}

	public bool GetHaveGuide()
	{
		return CurrentInstanceDungeonGuideType != 0;
	}

	public static InstanceDungeonGuideModel GetOrCreateInstance()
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
		_Instance = new InstanceDungeonGuideModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InstanceDungeonGuideModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
