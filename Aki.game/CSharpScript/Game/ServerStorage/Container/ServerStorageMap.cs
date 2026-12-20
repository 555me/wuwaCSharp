using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.ServerStorage.Container;

public class ServerStorageMap : ServerStorageContainerEntry<Dictionary<int, int>>
{
	public ServerStorageMap(EClientStorageSystemIdType key)
		: base(key)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override Dictionary<int, int> CreateContainer()
	{
		return new Dictionary<int, int>();
	}

	public override void Serialize(ClientStorageInfo info)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (info.MapData == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", Key);
			buffer[1] = ("info", info);
			instance.Error((ELogModule)185, (ELogAuthor)59, "ServerStorageMapData Serialize error, Proto_MapData is null", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Dictionary<int, int> container = GetContainer();
		container.Clear();
		foreach (KeyValuePair<int, int> datum in info.MapData.Data)
		{
			int key = datum.Key;
			container[key] = datum.Value;
		}
	}

	public override ClientStorageInfo? Deserialize()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected I4, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		Dictionary<int, int> container = GetContainer();
		ClientStorageInfo val = ServerStorageUtil.CreateDefaultStorageInfo((int)Key);
		val.MapData = new ClientStorageMapData();
		foreach (KeyValuePair<int, int> item in container)
		{
			val.MapData.Data.Add(item.Key, item.Value);
		}
		return val;
	}

	public void Set(int key, int value)
	{
		Dictionary<int, int> container = GetContainer();
		if (!container.TryGetValue(key, out var value2) || value2 != value)
		{
			container[key] = value;
			MarkDirty();
		}
	}

	public void Delete(int key)
	{
		if (GetContainer().Remove(key))
		{
			MarkDirty();
		}
	}

	public int? Get(int key)
	{
		if (GetContainer().TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	public bool Has(int key)
	{
		return GetContainer().ContainsKey(key);
	}

	public int Size()
	{
		return GetContainer().Count;
	}

	public void Overwrite(Dictionary<int, int> values)
	{
		Dictionary<int, int> container = GetContainer();
		container.Clear();
		foreach (KeyValuePair<int, int> value in values)
		{
			container[value.Key] = value.Value;
		}
		MarkDirty();
	}
}
