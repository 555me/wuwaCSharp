using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.ServerStorage.Container;

public class ServerStorageSet : ServerStorageContainerEntry<HashSet<int>>
{
	public ServerStorageSet(EClientStorageSystemIdType key)
		: base(key)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override HashSet<int> CreateContainer()
	{
		return new HashSet<int>();
	}

	public override void Serialize(ClientStorageInfo info)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (info.SetData == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", Key);
			buffer[1] = ("info", info);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorageSet Serialize error, Proto_SetData is null", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		HashSet<int> container = GetContainer();
		container.Clear();
		foreach (int datum in info.SetData.Data)
		{
			container.Add(datum);
		}
	}

	public override ClientStorageInfo? Deserialize()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected I4, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		HashSet<int> container = GetContainer();
		ClientStorageInfo val = ServerStorageUtil.CreateDefaultStorageInfo((int)Key);
		val.SetData = new ClientStorageSetData();
		foreach (int item in container)
		{
			val.SetData.Data.Add(item);
		}
		return val;
	}

	public void Add(int value)
	{
		if (!Has(value))
		{
			GetContainer().Add(value);
			MarkDirty();
		}
	}

	public void Remove(int value)
	{
		if (Has(value))
		{
			GetContainer().Remove(value);
			MarkDirty();
		}
	}

	public bool Has(int value)
	{
		return GetContainer().Contains(value);
	}

	public int Size()
	{
		return GetContainer().Count;
	}

	public void Overwrite(HashSet<int> values)
	{
		HashSet<int> container = GetContainer();
		container.Clear();
		foreach (int value in values)
		{
			container.Add(value);
		}
		MarkDirty();
	}
}
