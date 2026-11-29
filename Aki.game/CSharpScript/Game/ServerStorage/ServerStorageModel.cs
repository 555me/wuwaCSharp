using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.ServerStorage.Container;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.ServerStorage;

[Model(0)]
public class ServerStorageModel : ModelBase
{
	private readonly Dictionary<EClientStorageSystemIdType, ServerStorageEntryBase> Cache = new Dictionary<EClientStorageSystemIdType, ServerStorageEntryBase>();

	private readonly HashSet<EClientStorageSystemIdType> DirtyCache = new HashSet<EClientStorageSystemIdType>();

	private TimerHandle? DelayTimerHandle;

	private readonly Dictionary<EClientStorageSystemIdType, List<ELocalStoragePlayerKey>> PendingLocalDeletes = new Dictionary<EClientStorageSystemIdType, List<ELocalStoragePlayerKey>>();

	private static ServerStorageModel? _Instance;

	public static ServerStorageModel Instance => _Instance;

	public void RegisterPendingLocalDelete(EClientStorageSystemIdType serverKey, ELocalStoragePlayerKey localKey)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (!PendingLocalDeletes.TryGetValue(serverKey, out List<ELocalStoragePlayerKey> value))
		{
			value = new List<ELocalStoragePlayerKey>();
			PendingLocalDeletes[serverKey] = value;
		}
		if (!value.Contains(localKey))
		{
			value.Add(localKey);
		}
		MarkDirty(serverKey);
	}

	public bool HasPendingLocalDelete(EClientStorageSystemIdType serverKey, ELocalStoragePlayerKey localKey)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (PendingLocalDeletes.TryGetValue(serverKey, out List<ELocalStoragePlayerKey> value))
		{
			return value.Contains(localKey);
		}
		return false;
	}

	public void RemovePendingLocalDelete(EClientStorageSystemIdType serverKey)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PendingLocalDeletes.Remove(serverKey);
	}

	private ServerStorageEntryBase? CreateContainer(EClientStorageSystemIdType key)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (Cache.TryGetValue(key, out ServerStorageEntryBase value))
		{
			Log.Instance.Error((ELogModule)185, (ELogAuthor)59, "Container is already created", new ReadOnlySpan<(string, object)>(("key", (object)key)));
			return value;
		}
		if (!ServerStorageDefine.ServerStorageEntryRegistry.TryGetValue(key, out Func<EClientStorageSystemIdType, ServerStorageEntryBase> value2))
		{
			Log.Instance.Error((ELogModule)185, (ELogAuthor)59, "Container ctor not found", new ReadOnlySpan<(string, object)>(("key", (object)key)));
			return null;
		}
		ServerStorageEntryBase serverStorageEntryBase = value2(key);
		Cache[key] = serverStorageEntryBase;
		return serverStorageEntryBase;
	}

	public void InitStorageInfo(RepeatedField<ClientStorageInfo> storageInfoList)
	{
		Cache.Clear();
		foreach (ClientStorageInfo storageInfo in storageInfoList)
		{
			ServerStorageEntryBase serverStorageEntryBase = Get((EClientStorageSystemIdType)storageInfo.SystemId);
			if (serverStorageEntryBase == null)
			{
				Log.Instance.Error((ELogModule)185, (ELogAuthor)59, "Container is undefined", new ReadOnlySpan<(string, object)>(("key", (object)storageInfo.SystemId)));
				continue;
			}
			serverStorageEntryBase.Serialize(storageInfo);
			Cache[(EClientStorageSystemIdType)storageInfo.SystemId] = serverStorageEntryBase;
		}
	}

	public ServerStorageEntryBase? Get(EClientStorageSystemIdType key)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (Cache.TryGetValue(key, out ServerStorageEntryBase value))
		{
			return value;
		}
		return CreateContainer(key);
	}

	public void MarkDirty(EClientStorageSystemIdType key)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		DirtyCache.Add(key);
		if (DelayTimerHandle == null)
		{
			DelayTimerHandle = TimerSystem.RealTimeInstance.Delay((TTimerAction)DelaySaveDirtyCache, 3000f, (Stat)null, (string)null, true, 1f);
		}
	}

	protected override bool OnClear()
	{
		if (DelayTimerHandle == null)
		{
			return true;
		}
		TimerSystem.RealTimeInstance.Remove(DelayTimerHandle);
		SaveDirtyCache();
		DelayTimerHandle = null;
		return true;
	}

	private void SaveDirtyCache()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (DirtyCache.Count == 0)
		{
			return;
		}
		StorageInfoUpdateRequest val = StorageInfoUpdateRequest.Create();
		List<ELocalStoragePlayerKey> localKeysToDelete = new List<ELocalStoragePlayerKey>();
		List<EClientStorageSystemIdType> serverKeysToDelete = new List<EClientStorageSystemIdType>();
		foreach (EClientStorageSystemIdType item in DirtyCache)
		{
			ClientStorageInfo val2 = Instance.Get(item).Deserialize();
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)185, (ELogAuthor)59, "Deserialize Info is undefined", new ReadOnlySpan<(string, object)>(("key", (object)item)));
				continue;
			}
			val.Infos.Add(val2);
			if (PendingLocalDeletes.TryGetValue(item, out List<ELocalStoragePlayerKey> value))
			{
				localKeysToDelete.AddRange(value);
				serverKeysToDelete.Add(item);
			}
		}
		Log.Instance.Info((ELogModule)185, (ELogAuthor)59, "DelaySaveDirtyCache", new ReadOnlySpan<(string, object)>(("storageInfo", (object)val.Infos)));
		ServerStorageController.Instance.SendStorageInfoUpdateRequest(val, (bool success) =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			if (!success)
			{
				foreach (EClientStorageSystemIdType item2 in serverKeysToDelete)
				{
					RemovePendingLocalDelete(item2);
				}
				return;
			}
			foreach (ELocalStoragePlayerKey item3 in localKeysToDelete)
			{
				LocalStorage.DeletePlayer(item3);
			}
			foreach (EClientStorageSystemIdType item4 in serverKeysToDelete)
			{
				PendingLocalDeletes.Remove(item4);
			}
		});
		DirtyCache.Clear();
	}

	private void DelaySaveDirtyCache(float delta)
	{
		SaveDirtyCache();
		DelayTimerHandle = null;
	}

	public static ServerStorageModel GetOrCreateInstance()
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
		_Instance = new ServerStorageModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ServerStorageModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
