using System;
using System.Collections.Generic;

[Model(0)]
public class InfluenceModel : ModelBase
{
	public HashSet<int> UnlockCountry = new HashSet<int>();

	public HashSet<int> UnlockInfluence = new HashSet<int>();

	public int CurrentSelectAreaId;

	public int CurrentSelectInfluenceId;

	private static InfluenceModel? _Instance;

	public static InfluenceModel Instance => _Instance;

	public void AddUnlockCountry(int[] unlockItems)
	{
		for (int i = 0; i < unlockItems.Length; i++)
		{
			if (!UnlockCountry.Contains(unlockItems[i]))
			{
				UnlockCountry.Add(unlockItems[i]);
			}
		}
	}

	public void AddUnlockInfluence(int[] unlockItems)
	{
		for (int i = 0; i < unlockItems.Length; i++)
		{
			if (!UnlockInfluence.Contains(unlockItems[i]))
			{
				UnlockInfluence.Add(unlockItems[i]);
			}
		}
	}

	public static InfluenceModel GetOrCreateInstance()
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
		_Instance = new InfluenceModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InfluenceModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
