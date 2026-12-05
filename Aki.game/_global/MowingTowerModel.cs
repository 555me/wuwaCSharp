using System;
using System.Collections.Generic;

[Model(0)]
public class MowingTowerModel : ModelBase
{
	public MowingTowerLevelDetailInfo? CurrentSelectLevelDetailData;

	public MowingTowerTeamInfo? CurrentTeamInfo;

	public bool PlayBackAnimation;

	public int CurrentSelectActivityId;

	public int CurrentOptionArea = -1;

	public List<int> OtherHalfAreaRoleList = new List<int>();

	public int[] AddLevel = new int[2] { -1, -1 };

	private static MowingTowerModel? _Instance;

	public static MowingTowerModel Instance => _Instance;

	public bool IsOpenMowingTowerFormation()
	{
		return CurrentOptionArea != -1;
	}

	public static MowingTowerModel GetOrCreateInstance()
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
		_Instance = new MowingTowerModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MowingTowerModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
