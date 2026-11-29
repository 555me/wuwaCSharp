using System;

namespace Aki.TDConfigMgr.Component;

public static class EEntityBatchRefreshModeExtensions
{
	public static string ToEnumString(this EEntityBatchRefreshMode value)
	{
		return value switch
		{
			EEntityBatchRefreshMode.SequenceBatch => "SequenceBatch", 
			EEntityBatchRefreshMode.RandomBatch => "RandomBatch", 
			EEntityBatchRefreshMode.RandomBatchPool => "RandomBatchPool", 
			_ => value.ToString(), 
		};
	}

	public static EEntityBatchRefreshMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEntityBatchRefreshMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEntityBatchRefreshMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEntityBatchRefreshMode.SequenceBatch;
			return false;
		}
		switch (name)
		{
		case "SequenceBatch":
			value = EEntityBatchRefreshMode.SequenceBatch;
			return true;
		case "RandomBatch":
			value = EEntityBatchRefreshMode.RandomBatch;
			return true;
		case "RandomBatchPool":
			value = EEntityBatchRefreshMode.RandomBatchPool;
			return true;
		default:
			value = EEntityBatchRefreshMode.SequenceBatch;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "SequenceBatch", "RandomBatch", "RandomBatchPool" };
	}

	public static EEntityBatchRefreshMode[] GetValues()
	{
		return new EEntityBatchRefreshMode[3]
		{
			EEntityBatchRefreshMode.SequenceBatch,
			EEntityBatchRefreshMode.RandomBatch,
			EEntityBatchRefreshMode.RandomBatchPool
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "SequenceBatch", "RandomBatch", "RandomBatchPool" };
	}
}
