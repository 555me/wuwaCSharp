using System;

public static class ESubDataLayerTypeExtensions
{
	public static string ToEnumString(this ESubDataLayerType value)
	{
		return value switch
		{
			ESubDataLayerType.Default => "", 
			ESubDataLayerType.Cave => "DataLayerRuntime_EncloseSpaceSub", 
			ESubDataLayerType.Room => "DataLayerRuntime_EncloseSpaceSubRoom", 
			_ => value.ToString(), 
		};
	}

	public static ESubDataLayerType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESubDataLayerType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESubDataLayerType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESubDataLayerType.Default;
			return false;
		}
		if (name == null || name.Length != 0)
		{
			if (!(name == "DataLayerRuntime_EncloseSpaceSub"))
			{
				if (name == "DataLayerRuntime_EncloseSpaceSubRoom")
				{
					value = ESubDataLayerType.Room;
					return true;
				}
				value = ESubDataLayerType.Default;
				return false;
			}
			value = ESubDataLayerType.Cave;
			return true;
		}
		value = ESubDataLayerType.Default;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "", "DataLayerRuntime_EncloseSpaceSub", "DataLayerRuntime_EncloseSpaceSubRoom" };
	}

	public static ESubDataLayerType[] GetValues()
	{
		return new ESubDataLayerType[3]
		{
			ESubDataLayerType.Default,
			ESubDataLayerType.Cave,
			ESubDataLayerType.Room
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Default", "Cave", "Room" };
	}
}
