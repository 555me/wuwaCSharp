using System;

public static class EDataLayerTypeExtensions
{
	public static string ToEnumString(this EDataLayerType value)
	{
		return value switch
		{
			EDataLayerType.Default => "", 
			EDataLayerType.Cave => "DataLayerRuntime_EncloseSpace", 
			EDataLayerType.Room => "DataLayerRuntime_EncloseSpaceRoom", 
			_ => value.ToString(), 
		};
	}

	public static EDataLayerType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDataLayerType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDataLayerType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDataLayerType.Default;
			return false;
		}
		if (name == null || name.Length != 0)
		{
			if (!(name == "DataLayerRuntime_EncloseSpace"))
			{
				if (name == "DataLayerRuntime_EncloseSpaceRoom")
				{
					value = EDataLayerType.Room;
					return true;
				}
				value = EDataLayerType.Default;
				return false;
			}
			value = EDataLayerType.Cave;
			return true;
		}
		value = EDataLayerType.Default;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "", "DataLayerRuntime_EncloseSpace", "DataLayerRuntime_EncloseSpaceRoom" };
	}

	public static EDataLayerType[] GetValues()
	{
		return new EDataLayerType[3]
		{
			EDataLayerType.Default,
			EDataLayerType.Cave,
			EDataLayerType.Room
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Default", "Cave", "Room" };
	}
}
