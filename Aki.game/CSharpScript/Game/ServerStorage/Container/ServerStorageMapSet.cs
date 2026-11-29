using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.ServerStorage.Container;

public class ServerStorageMapSet : ServerStorageContainerEntry<Dictionary<int, HashSet<int>>>
{
	public ServerStorageMapSet(EClientStorageSystemIdType key)
		: base(key)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override Dictionary<int, HashSet<int>> CreateContainer()
	{
		return new Dictionary<int, HashSet<int>>();
	}

	public override void Serialize(ClientStorageInfo info)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (info.MapListData == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", Key);
			buffer[1] = ("info", info);
			instance.Error((ELogModule)185, (ELogAuthor)59, "ServerStorageMapSet Serialize error, Proto_MapListData is null", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Dictionary<int, HashSet<int>> container = GetContainer();
		container.Clear();
		foreach (KeyValuePair<int, ClientStorageListData> datum in info.MapListData.Data)
		{
			ClientStorageListData value = datum.Value;
			if (((value != null) ? value.Data : null) != null)
			{
				int key = datum.Key;
				container[key] = new HashSet<int>((IEnumerable<int>)datum.Value.Data);
			}
		}
	}

	public override ClientStorageInfo? Deserialize()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected I4, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		Dictionary<int, HashSet<int>> container = GetContainer();
		ClientStorageInfo val = ServerStorageUtil.CreateDefaultStorageInfo((int)Key);
		val.MapListData = new ClientStorageMapListData();
		foreach (KeyValuePair<int, HashSet<int>> item in container)
		{
			int key = item.Key;
			ClientStorageListData val2 = new ClientStorageListData();
			val.MapListData.Data[key] = val2;
			foreach (int item2 in item.Value)
			{
				val2.Data.Add(item2);
			}
		}
		return val;
	}

	public void Add(int key, int value1)
	{
		Dictionary<int, HashSet<int>> container = GetContainer();
		if (!container.TryGetValue(key, out var value2))
		{
			container[key] = new HashSet<int> { value1 };
			MarkDirty();
		}
		else if (!value2.Contains(value1))
		{
			value2.Add(value1);
			MarkDirty();
		}
	}

	public void Remove(int key, int value1)
	{
		Dictionary<int, HashSet<int>> container = GetContainer();
		if (container.TryGetValue(key, out var value2))
		{
			value2.Remove(value1);
			if (value2.Count == 0)
			{
				container.Remove(key);
			}
			MarkDirty();
		}
	}

	public bool Has(int key, int value1)
	{
		if (!GetContainer().TryGetValue(key, out HashSet<int> value2))
		{
			return false;
		}
		return value2.Contains(value1);
	}

	public int Size()
	{
		return GetContainer().Count;
	}
}
