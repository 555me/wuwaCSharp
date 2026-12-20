using System;

namespace Aki.TDConfigMgr.Component;

public static class ETurntableConnectorDiskExtensions
{
	public static string ToEnumString(this ETurntableConnectorDisk value)
	{
		return value switch
		{
			ETurntableConnectorDisk.Disk0 => "Disk0", 
			ETurntableConnectorDisk.Disk1 => "Disk1", 
			ETurntableConnectorDisk.Disk2 => "Disk2", 
			ETurntableConnectorDisk.Disk3 => "Disk3", 
			ETurntableConnectorDisk.DiskOuter => "DiskOuter", 
			_ => value.ToString(), 
		};
	}

	public static ETurntableConnectorDisk FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETurntableConnectorDisk 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETurntableConnectorDisk value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETurntableConnectorDisk.Disk0;
			return false;
		}
		switch (name)
		{
		case "Disk0":
			value = ETurntableConnectorDisk.Disk0;
			return true;
		case "Disk1":
			value = ETurntableConnectorDisk.Disk1;
			return true;
		case "Disk2":
			value = ETurntableConnectorDisk.Disk2;
			return true;
		case "Disk3":
			value = ETurntableConnectorDisk.Disk3;
			return true;
		case "DiskOuter":
			value = ETurntableConnectorDisk.DiskOuter;
			return true;
		default:
			value = ETurntableConnectorDisk.Disk0;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Disk0", "Disk1", "Disk2", "Disk3", "DiskOuter" };
	}

	public static ETurntableConnectorDisk[] GetValues()
	{
		return new ETurntableConnectorDisk[5]
		{
			ETurntableConnectorDisk.Disk0,
			ETurntableConnectorDisk.Disk1,
			ETurntableConnectorDisk.Disk2,
			ETurntableConnectorDisk.Disk3,
			ETurntableConnectorDisk.DiskOuter
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Disk0", "Disk1", "Disk2", "Disk3", "DiskOuter" };
	}
}
