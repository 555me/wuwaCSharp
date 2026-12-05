using System;
using System.Collections.Generic;

[Model(0)]
public class HoldingHandsModel : ModelBase
{
	public readonly Dictionary<string, HoldingHandsRelation> Relations = new Dictionary<string, HoldingHandsRelation>();

	private static HoldingHandsModel? _Instance;

	public static HoldingHandsModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		Relations.Clear();
		return true;
	}

	public void SetRelation(string key, HoldingHandsRelation relation)
	{
		Relations[key] = relation;
	}

	public void DeleteRelation(string key)
	{
		Relations.Remove(key);
	}

	public HoldingHandsRelation? GetRelation(string key)
	{
		if (Relations.TryGetValue(key, out HoldingHandsRelation value))
		{
			return value;
		}
		return null;
	}

	public static HoldingHandsModel GetOrCreateInstance()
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
		_Instance = new HoldingHandsModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HoldingHandsModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
