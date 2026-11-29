using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

[Config(0)]
public class AnniversaryActivityConfig : ConfigBase
{
	private static AnniversaryActivityConfig? _Instance;

	public static AnniversaryActivityConfig Instance => _Instance;

	public IReadOnlyList<AnniversaryEntrance>? GetAnniversaryEntranceAll()
	{
		return ConfigAnniversaryEntranceAll.GetConfigList(true);
	}

	public IReadOnlyList<PersonProgressCurve>? GetPersonProgressCurveAll()
	{
		return ConfigPersonProgressCurveAll.GetConfigList(true);
	}

	public IReadOnlyList<WorldProgressCurve>? GetWorldProgressCurveAll()
	{
		return ConfigWorldProgressCurveAll.GetConfigList(true);
	}

	public Nullable GetAnniversaryEntranceById(int id)
	{
		return ConfigAnniversaryEntranceById.GetConfig(id, true);
	}

	public Nullable GetAnniversaryEntranceByActivityId(int activityId)
	{
		return ConfigAnniversaryEntranceByActivityId.GetConfig(activityId, true);
	}

	public Nullable GetPersonProgressCurveById(int id)
	{
		return ConfigPersonProgressCurveById.GetConfig(id, true);
	}

	public Nullable GetWorldProgressCurveById(int id)
	{
		return ConfigWorldProgressCurveById.GetConfig(id, true);
	}

	public IReadOnlyList<WorldProgressCurve>? GetWorldProgressCurveHadReward()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WorldProgressCurve> configList = ConfigWorldProgressCurveAll.GetConfigList(true);
		if (configList != null)
		{
			List<WorldProgressCurve> list = new List<WorldProgressCurve>();
			{
				foreach (WorldProgressCurve item in configList)
				{
					WorldProgressCurve current = item;
					if (current.DropId > 0)
					{
						list.Add(current);
					}
				}
				return list;
			}
		}
		return null;
	}

	public static AnniversaryActivityConfig GetOrCreateInstance()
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
		_Instance = new AnniversaryActivityConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AnniversaryActivityConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
