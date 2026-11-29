using System;
using Aki.Config;

namespace CSharpScript.Game.Module.SkipInterface;

[Config(0)]
public class SkipInterfaceConfig : ConfigBase
{
	private static SkipInterfaceConfig? _Instance;

	public static SkipInterfaceConfig Instance => _Instance;

	public Nullable GetAccessPathConfig(int id)
	{
		int? resolvedAccessPathId = SkipInterfaceModel.Instance.GetResolvedAccessPathId(id);
		if (!resolvedAccessPathId.HasValue)
		{
			return null;
		}
		return ConfigAccessPathById.GetConfig(resolvedAccessPathId.Value, true);
	}

	public Nullable GetAccessPathConfigWithoutResolve(int accessPathId)
	{
		return ConfigAccessPathById.GetConfig(accessPathId, true);
	}

	public Nullable GetConditionalAccessPathConfig(int id)
	{
		return ConfigConditionalAccessPathById.GetConfig(id, true);
	}

	public static SkipInterfaceConfig GetOrCreateInstance()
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
		_Instance = new SkipInterfaceConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SkipInterfaceConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
