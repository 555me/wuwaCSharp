using System;
using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.ServerStorage.Container;

public class ServerStorageMapMap : ServerStorageContainerEntry<Dictionary<int, Dictionary<int, int>>>
{
	public ServerStorageMapMap(EClientStorageSystemIdType key)
		: base(key)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override Dictionary<int, Dictionary<int, int>> CreateContainer()
	{
		return new Dictionary<int, Dictionary<int, int>>();
	}

	public override void Serialize(ClientStorageInfo info)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (info.MapMapData == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", Key);
			buffer[1] = ("info", info);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorageMapMap Serialize error, Proto_MapMapData is null", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Dictionary<int, Dictionary<int, int>> container = GetContainer();
		container.Clear();
		foreach (KeyValuePair<int, ClientStorageMapData> datum in info.MapMapData.Data)
		{
			ClientStorageMapData value = datum.Value;
			if (((value != null) ? value.Data : null) == null)
			{
				continue;
			}
			int key = datum.Key;
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> datum2 in datum.Value.Data)
			{
				int key2 = datum2.Key;
				dictionary[key2] = datum2.Value;
			}
			container[key] = dictionary;
		}
	}

	public override ClientStorageInfo? Deserialize()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected I4, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		Dictionary<int, Dictionary<int, int>> container = GetContainer();
		if (container.Count == 0)
		{
			return null;
		}
		ClientStorageInfo val = ServerStorageUtil.CreateDefaultStorageInfo((int)Key);
		val.MapMapData = new ClientStorageMapMapData();
		ClientStorageMapData val2 = default;
		foreach (KeyValuePair<int, Dictionary<int, int>> item in container)
		{
			MapField<int, ClientStorageMapData> data = val.MapMapData.Data;
			if (!data.TryGetValue(item.Key, ref val2))
			{
				val2 = new ClientStorageMapData();
				data[item.Key] = val2;
			}
			foreach (KeyValuePair<int, int> item2 in item.Value)
			{
				val2.Data[item2.Key] = item2.Value;
			}
		}
		return val;
	}

	public void Set(int key, int innerKey, int value)
	{
		Dictionary<int, Dictionary<int, int>> container = GetContainer();
		if (!container.TryGetValue(key, out var value2))
		{
			value2 = (container[key] = new Dictionary<int, int>());
		}
		if (!value2.TryGetValue(innerKey, out var value3) || value3 != value)
		{
			value2[innerKey] = value;
			MarkDirty();
		}
	}

	public void Remove(int outerKey, int innerKey)
	{
		Dictionary<int, Dictionary<int, int>> container = GetContainer();
		if (container.TryGetValue(outerKey, out var value) && value.Remove(innerKey))
		{
			if (value.Count == 0)
			{
				container.Remove(outerKey);
			}
			MarkDirty();
		}
	}

	public int? Get(int outerKey, int innerKey)
	{
		if (GetContainer().TryGetValue(outerKey, out Dictionary<int, int> value) && value.TryGetValue(innerKey, out var value2))
		{
			return value2;
		}
		return null;
	}

	public int Size()
	{
		return GetContainer().Count;
	}
}
