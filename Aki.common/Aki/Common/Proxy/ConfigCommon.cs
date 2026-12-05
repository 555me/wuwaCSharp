using System;
using Google.FlatBuffers;

namespace Aki.Common.Proxy;

public class ConfigCommon
{
	public static Func<int, string, string, int>? InitDataStatementFunc;

	public static Func<int, LogList<(string, object?)>, bool>? CheckStatementFunc;

	public static Func<int, int, int, LogList<(string, object?)>, bool>? BindIntFunc;

	public static Func<int, bool, LogList<(string, object?)>, int>? StepFunc;

	public static Func<int, int, LogList<(string, object?)>, (bool, byte[]?)>? GetValueFunc;

	public static Func<int, int, LogList<(string, object?)>, (bool, int?)>? GetValueIntFunc;

	public static Func<int, LogList<(string, object?)>, bool>? ResetFunc;

	public static Func<int, int, string, LogList<(string, object?)>, bool>? BindStringFunc;

	public static Func<string, string, string, string, int>? GetLangStatementIdFunc;

	public static Action<string, string>? ClearLangAllStatementIdAction;

	public static Func<int, int, bool, LogList<(string, object?)>, bool>? BindBoolFunc;

	public static Func<int, int, double, LogList<(string, object?)>, bool>? BindFloat64Func;

	public static Func<int, int, long, LogList<(string, object?)>, bool>? BindBigIntFunc;

	public static Func<string, object?>? GetConfigFunc;

	public static Action<string, object, int>? SaveConfigAction;

	public static Func<string, ByteBuffer?>? GetConfigBufferFunc;

	public static Action<string, ByteBuffer, int>? SaveConfigBufferAction;

	public static IStat? AllConfigStatementStat;

	public static int InitDataStatement(int handleId, string dbName, string command)
	{
		return InitDataStatementFunc?.Invoke(handleId, dbName, command) ?? 0;
	}

	public static bool CheckStatement(int handleId, params LogList<(string, object?)> pairs)
	{
		return CheckStatementFunc?.Invoke(handleId, pairs) ?? false;
	}

	public static bool BindInt(int handleId, int bindingIndex, int value, params LogList<(string, object?)> pairs)
	{
		return BindIntFunc?.Invoke(handleId, bindingIndex, value, pairs) ?? false;
	}

	public static int Step(int handleId, bool errZero = false, params LogList<(string, object?)> pairs)
	{
		return StepFunc?.Invoke(handleId, errZero, pairs) ?? 0;
	}

	public static (bool, byte[]?) GetValue(int handleId, int columnIndex, params LogList<(string, object?)> pairs)
	{
		return GetValueFunc?.Invoke(handleId, columnIndex, pairs) ?? default((bool, byte[]));
	}

	public static (bool, int?) GetValueInt(int handleId, int columnIndex, params LogList<(string, object?)> pairs)
	{
		return GetValueIntFunc?.Invoke(handleId, columnIndex, pairs) ?? default((bool, int?));
	}

	public static bool Reset(int handleId, params LogList<(string, object?)> pairs)
	{
		return ResetFunc?.Invoke(handleId, pairs) ?? false;
	}

	public static bool BindString(int handleId, int bindingIndex, string value, params LogList<(string, object?)> pairs)
	{
		return BindStringFunc?.Invoke(handleId, bindingIndex, value, pairs) ?? false;
	}

	public static int GetLangStatementId(string tableName, string dbName, string command, string culture = "")
	{
		return GetLangStatementIdFunc?.Invoke(tableName, dbName, command, culture) ?? 0;
	}

	public static void ClearLangAllStatementId(string tableName, string dbName)
	{
		ClearLangAllStatementIdAction?.Invoke(tableName, dbName);
	}

	public static bool BindBool(int handleId, int bindingIndex, bool value, params LogList<(string, object?)> pairs)
	{
		return BindBoolFunc?.Invoke(handleId, bindingIndex, value, pairs) ?? false;
	}

	public static bool BindFloat64(int handleId, int bindingIndex, double value, params LogList<(string, object?)> pairs)
	{
		return BindFloat64Func?.Invoke(handleId, bindingIndex, value, pairs) ?? false;
	}

	public static bool BindBigInt(int handleId, int bindingIndex, long value, params LogList<(string, object?)> pairs)
	{
		return BindBigIntFunc?.Invoke(handleId, bindingIndex, value, pairs) ?? false;
	}

	public static object? GetConfig(string key)
	{
		return GetConfigFunc?.Invoke(key);
	}

	public static void SaveConfig(string key, object config, int valueSize = 1)
	{
		SaveConfigAction?.Invoke(key, config, valueSize);
	}

	public static ByteBuffer? GetConfigBuffer(string key)
	{
		return GetConfigBufferFunc?.Invoke(key);
	}

	public static void SaveConfigBuffer(string key, ByteBuffer configBuffer, int valueSize = 1)
	{
		SaveConfigBufferAction?.Invoke(key, configBuffer, valueSize);
	}
}
