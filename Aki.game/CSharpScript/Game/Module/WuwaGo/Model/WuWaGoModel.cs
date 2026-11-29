using System;

namespace CSharpScript.Game.Module.WuwaGo.Model;

[Model(0)]
public class WuWaGoModel : ModelBase
{
	public readonly bool EnableDebug;

	private WuWaGoGameData? GameDataInner;

	private static WuWaGoModel? _Instance;

	public WuWaGoGameData GameData
	{
		get
		{
			if (GameDataInner == null)
			{
				GameDataInner = new WuWaGoGameData();
			}
			return GameDataInner;
		}
	}

	public static WuWaGoModel Instance => _Instance;

	public bool InitGameData(Transform originTransform, WuWaGoConfigData levelData)
	{
		return GameData.Init(originTransform, levelData);
	}

	public void ResetGameData()
	{
		GameDataInner?.Reset();
	}

	public WuWaGoGrid? GetGrid(Vector coordinate)
	{
		return GameData.GetGrid(coordinate);
	}

	public WuWaGoGrid? GetGridById(int gridId)
	{
		return GameData.GetGridById(gridId);
	}

	public WuWaGoBaseUnit? GetUnitById(int unitId)
	{
		if (unitId == 0)
		{
			return null;
		}
		GameData.AllUnits.TryGetValue(unitId, out WuWaGoBaseUnit value);
		return value;
	}

	public static WuWaGoModel GetOrCreateInstance()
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
		_Instance = new WuWaGoModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WuWaGoModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
