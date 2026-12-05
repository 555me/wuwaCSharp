using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.LevelEffect;

[Model(0)]
public class LevelEffectModel : ModelBase
{
	private readonly Dictionary<string, int> MpcParamOwners = new Dictionary<string, int>();

	private static LevelEffectModel? _Instance;

	public static LevelEffectModel Instance => _Instance;

	public void AcquireMpcParam(string key, int effectId)
	{
		MpcParamOwners[key] = effectId;
	}

	public bool ReleaseMpcParamIfOwner(string key, int effectId)
	{
		if (!MpcParamOwners.TryGetValue(key, out var value) || value != effectId)
		{
			return false;
		}
		MpcParamOwners.Remove(key);
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		MpcParamOwners.Clear();
		return true;
	}

	protected override bool OnClear()
	{
		MpcParamOwners.Clear();
		return true;
	}

	public static LevelEffectModel GetOrCreateInstance()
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
		_Instance = new LevelEffectModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelEffectModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
