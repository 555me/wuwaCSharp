using System;
using Aki.Config;

[Config(0)]
public class KingShipConfig : ConfigBase
{
	private static KingShipConfig? _Instance;

	public static KingShipConfig Instance => _Instance;

	public KingShipAttribute GetKingShipAttribute(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigKingShipAttributeById.GetConfig(id, true).Value;
	}

	public KingShipBuff GetKingShipBuff(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigKingShipBuffById.GetConfig(id, true).Value;
	}

	public Reigns GetReigns(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigReignsById.GetConfig(id, true).Value;
	}

	public Nullable TryGetReigns(int id)
	{
		return ConfigReignsById.GetConfig(id, true);
	}

	public ReignsCard GetReignsCallCard(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigReignsCardById.GetConfig(id, true).Value;
	}

	public static KingShipConfig GetOrCreateInstance()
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
		_Instance = new KingShipConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static KingShipConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
