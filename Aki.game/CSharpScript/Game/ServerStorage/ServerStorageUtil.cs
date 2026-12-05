using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.ServerStorage.Container;
using UnrealEngine;

namespace CSharpScript.Game.ServerStorage;

public class ServerStorageUtil
{
	public static ClientStorageInfo CreateDefaultStorageInfo(int key)
	{
		ClientStorageInfo val = ClientStorageInfo.Create();
		val.SystemId = key;
		val.MapMapData = null;
		val.MapListData = null;
		val.MapData = null;
		val.ListData = null;
		val.SetData = null;
		val.BoolData = null;
		val.IntData = null;
		val.LongData = null;
		val.StringData = null;
		return val;
	}

	public static bool OverrideLocalNumberToServerNumber(ELocalStoragePlayerKey localKey, EClientStorageSystemIdType serverKey, bool deleteLocal = true)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		ServerStorageEntryBase serverStorageEntryBase = ServerStorageModel.Instance.Get(serverKey);
		if (!(serverStorageEntryBase is ServerStorageNumber))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("serverKey", serverKey);
			buffer[1] = ("value", serverStorageEntryBase);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorage number type mismatch", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ServerStorageNumber serverStorageNumber = (ServerStorageNumber)serverStorageEntryBase;
		if (serverStorageNumber.Get().HasValue)
		{
			return false;
		}
		int? player = LocalStorage.GetPlayer<int?>(localKey);
		if (!player.HasValue)
		{
			return false;
		}
		serverStorageNumber.Set(player);
		if (deleteLocal)
		{
			ServerStorageModel.Instance.RegisterPendingLocalDelete(serverKey, localKey);
		}
		return true;
	}

	public static bool OverrideLocalNumberToServerLong(ELocalStoragePlayerKey localKey, EClientStorageSystemIdType serverKey, bool deleteLocal = true)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		ServerStorageEntryBase serverStorageEntryBase = ServerStorageModel.Instance.Get(serverKey);
		if (!(serverStorageEntryBase is ServerStorageLong))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("serverKey", serverKey);
			buffer[1] = ("value", serverStorageEntryBase);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorage long type mismatch", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ServerStorageLong serverStorageLong = (ServerStorageLong)serverStorageEntryBase;
		if (serverStorageLong.Get().HasValue)
		{
			return false;
		}
		long? player = LocalStorage.GetPlayer<long?>(localKey);
		if (!player.HasValue)
		{
			return false;
		}
		serverStorageLong.Set(player);
		if (deleteLocal)
		{
			ServerStorageModel.Instance.RegisterPendingLocalDelete(serverKey, localKey);
		}
		return true;
	}

	public static bool OverrideLocalDoubleToServerLong(ELocalStoragePlayerKey localKey, EClientStorageSystemIdType serverKey, bool deleteLocal = true)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		ServerStorageEntryBase serverStorageEntryBase = ServerStorageModel.Instance.Get(serverKey);
		if (!(serverStorageEntryBase is ServerStorageLong))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("serverKey", serverKey);
			buffer[1] = ("value", serverStorageEntryBase);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorage long type mismatch", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ServerStorageLong serverStorageLong = (ServerStorageLong)serverStorageEntryBase;
		if (serverStorageLong.Get().HasValue)
		{
			return false;
		}
		double? player = LocalStorage.GetPlayer<double?>(localKey);
		if (!player.HasValue)
		{
			return false;
		}
		serverStorageLong.Set((long)player.Value);
		if (deleteLocal)
		{
			ServerStorageModel.Instance.RegisterPendingLocalDelete(serverKey, localKey);
		}
		return true;
	}

	public static bool OverrideLocalStringToServerString(ELocalStoragePlayerKey localKey, EClientStorageSystemIdType serverKey, bool deleteLocal = true)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		ServerStorageEntryBase serverStorageEntryBase = ServerStorageModel.Instance.Get(serverKey);
		if (!(serverStorageEntryBase is ServerStorageString))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("serverKey", serverKey);
			buffer[1] = ("value", serverStorageEntryBase);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorage string type mismatch", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ServerStorageString serverStorageString = (ServerStorageString)serverStorageEntryBase;
		if (serverStorageString.Get() != null)
		{
			return false;
		}
		string player = LocalStorage.GetPlayer<string>(localKey);
		if (player == null)
		{
			return false;
		}
		serverStorageString.Set(player);
		if (deleteLocal)
		{
			ServerStorageModel.Instance.RegisterPendingLocalDelete(serverKey, localKey);
		}
		return true;
	}

	public static bool OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey localKey, EClientStorageSystemIdType serverKey, bool deleteLocal = true)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		ServerStorageEntryBase serverStorageEntryBase = ServerStorageModel.Instance.Get(serverKey);
		if (!(serverStorageEntryBase is ServerStorageBoolean))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("serverKey", serverKey);
			buffer[1] = ("value", serverStorageEntryBase);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorage boolean type mismatch", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ServerStorageBoolean serverStorageBoolean = (ServerStorageBoolean)serverStorageEntryBase;
		if (serverStorageBoolean.Get().HasValue)
		{
			return false;
		}
		bool? player = LocalStorage.GetPlayer<bool?>(localKey);
		if (!player.HasValue)
		{
			return false;
		}
		serverStorageBoolean.Set(player);
		if (deleteLocal)
		{
			ServerStorageModel.Instance.RegisterPendingLocalDelete(serverKey, localKey);
		}
		return true;
	}

	public static bool OverrideLocalListToServerSet(ELocalStoragePlayerKey localKey, EClientStorageSystemIdType serverKey, bool deleteLocal = true)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (deleteLocal && ServerStorageModel.Instance.HasPendingLocalDelete(serverKey, localKey))
		{
			return false;
		}
		List<int> player = LocalStorage.GetPlayer<List<int>>(localKey);
		if (player == null)
		{
			return false;
		}
		ServerStorageEntryBase serverStorageEntryBase = ServerStorageModel.Instance.Get(serverKey);
		if (!(serverStorageEntryBase is ServerStorageSet))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("serverKey", serverKey);
			buffer[1] = ("value", serverStorageEntryBase);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorage set type mismatch", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ServerStorageSet serverStorageSet = (ServerStorageSet)serverStorageEntryBase;
		foreach (int item in player)
		{
			if (!serverStorageSet.Has(item))
			{
				serverStorageSet.Add(item);
			}
		}
		if (deleteLocal)
		{
			ServerStorageModel.Instance.RegisterPendingLocalDelete(serverKey, localKey);
		}
		return true;
	}

	public static bool OverrideLocalSetToServerSet(ELocalStoragePlayerKey localKey, EClientStorageSystemIdType serverKey, bool deleteLocal = true)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (deleteLocal && ServerStorageModel.Instance.HasPendingLocalDelete(serverKey, localKey))
		{
			return false;
		}
		HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(localKey);
		if (player == null)
		{
			return false;
		}
		ServerStorageEntryBase serverStorageEntryBase = ServerStorageModel.Instance.Get(serverKey);
		if (!(serverStorageEntryBase is ServerStorageSet))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("serverKey", serverKey);
			buffer[1] = ("value", serverStorageEntryBase);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorage set type mismatch", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ServerStorageSet serverStorageSet = (ServerStorageSet)serverStorageEntryBase;
		foreach (int item in player)
		{
			if (!serverStorageSet.Has(item))
			{
				serverStorageSet.Add(item);
			}
		}
		if (deleteLocal)
		{
			ServerStorageModel.Instance.RegisterPendingLocalDelete(serverKey, localKey);
		}
		return true;
	}

	public static bool OverrideLocalStringMapToServerHashMap(ELocalStoragePlayerKey localKey, EClientStorageSystemIdType serverKey, bool deleteLocal = true)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, string> player = LocalStorage.GetPlayer<Dictionary<int, string>>(localKey);
		if (player == null)
		{
			return false;
		}
		ServerStorageEntryBase serverStorageEntryBase = ServerStorageModel.Instance.Get(serverKey);
		if (!(serverStorageEntryBase is ServerStorageMap))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("serverKey", serverKey);
			buffer[1] = ("value", serverStorageEntryBase);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorage map type mismatch", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ServerStorageMap serverStorageMap = (ServerStorageMap)serverStorageEntryBase;
		foreach (var (key, text2) in player)
		{
			if (!serverStorageMap.Has(key))
			{
				serverStorageMap.Set(key, UGASBPLibrary.FnvHash(text2));
			}
		}
		if (deleteLocal)
		{
			ServerStorageModel.Instance.RegisterPendingLocalDelete(serverKey, localKey);
		}
		return true;
	}

	public static bool OverrideLocalMapToServerMap(ELocalStoragePlayerKey localKey, EClientStorageSystemIdType serverKey, bool deleteLocal = true)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> player = LocalStorage.GetPlayer<Dictionary<int, int>>(localKey);
		if (player == null)
		{
			return false;
		}
		ServerStorageEntryBase serverStorageEntryBase = ServerStorageModel.Instance.Get(serverKey);
		if (!(serverStorageEntryBase is ServerStorageMap))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("serverKey", serverKey);
			buffer[1] = ("value", serverStorageEntryBase);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorage map type mismatch", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ServerStorageMap serverStorageMap = (ServerStorageMap)serverStorageEntryBase;
		foreach (var (key, value) in player)
		{
			if (!serverStorageMap.Has(key))
			{
				serverStorageMap.Set(key, value);
			}
		}
		if (deleteLocal)
		{
			ServerStorageModel.Instance.RegisterPendingLocalDelete(serverKey, localKey);
		}
		return true;
	}

	public static bool OverrideLocalBoolMapToServerSet(ELocalStoragePlayerKey localKey, EClientStorageSystemIdType serverKey, bool deleteLocal = true)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(localKey);
		if (player == null)
		{
			return false;
		}
		ServerStorageEntryBase serverStorageEntryBase = ServerStorageModel.Instance.Get(serverKey);
		if (!(serverStorageEntryBase is ServerStorageSet))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("serverKey", serverKey);
			buffer[1] = ("value", serverStorageEntryBase);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorage set type mismatch", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ServerStorageSet serverStorageSet = (ServerStorageSet)serverStorageEntryBase;
		foreach (var (value, flag2) in player)
		{
			if (flag2 && !serverStorageSet.Has(value))
			{
				serverStorageSet.Add(value);
			}
		}
		if (deleteLocal)
		{
			ServerStorageModel.Instance.RegisterPendingLocalDelete(serverKey, localKey);
		}
		return true;
	}

	public static bool OverrideLocalMapListToServerMapSet(ELocalStoragePlayerKey localKey, EClientStorageSystemIdType serverKey, bool deleteLocal = true)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, List<int>> player = LocalStorage.GetPlayer<Dictionary<int, List<int>>>(localKey);
		if (player == null)
		{
			return false;
		}
		ServerStorageEntryBase serverStorageEntryBase = ServerStorageModel.Instance.Get(serverKey);
		if (!(serverStorageEntryBase is ServerStorageMapSet))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("serverKey", serverKey);
			buffer[1] = ("value", serverStorageEntryBase);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorage map-set type mismatch", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ServerStorageMapSet serverStorageMapSet = (ServerStorageMapSet)serverStorageEntryBase;
		foreach (var (key, list2) in player)
		{
			foreach (int item in list2)
			{
				if (!serverStorageMapSet.Has(key, item))
				{
					serverStorageMapSet.Add(key, item);
				}
			}
		}
		if (deleteLocal)
		{
			ServerStorageModel.Instance.RegisterPendingLocalDelete(serverKey, localKey);
		}
		return true;
	}
}
