using System;
using Aki.Config;

public class WeaponComponentConfig : ConfigBase
{
	private static WeaponComponentConfig? _Instance;

	public static WeaponComponentConfig Instance => _Instance;

	public Nullable GetWeaponVisibleConfig(Entity entity)
	{
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return null;
		}
		int pbDataId = component.GetPbDataId();
		return GetWeaponVisibleConfigById(pbDataId);
	}

	public Nullable GetWeaponVisibleConfigById(int configId)
	{
		return ConfigWeaponVisibleConfigByIdWithZero.GetConfig(configId, configId, configId, true);
	}

	public int[] GetHideWeaponTags(int configId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		WeaponHideConfig value = ConfigWeaponHideConfigByIdWithZero.GetConfig(configId, configId, configId, true).Value;
		string[] array = value.HideWeaponTags();
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			array2[i] = GameplayTagUtils.GetTagIdByName(text);
		}
		return array2;
	}

	public static WeaponComponentConfig GetOrCreateInstance()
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
		_Instance = new WeaponComponentConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeaponComponentConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
