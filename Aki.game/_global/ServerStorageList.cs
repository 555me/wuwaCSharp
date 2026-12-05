using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

public class ServerStorageList : ServerStorageContainerEntry<List<int>>
{
	public ServerStorageList(EClientStorageSystemIdType key)
		: base(key)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override List<int> CreateContainer()
	{
		return new List<int>();
	}

	public override void Serialize(ClientStorageInfo info)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (info.ListData == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", Key);
			buffer[1] = ("info", info);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorageList Serialize error, Proto_ListData is null", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			List<int> container = GetContainer();
			container.Clear();
			container.AddRange((IEnumerable<int>)info.ListData.Data);
		}
	}

	public override ClientStorageInfo? Deserialize()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		List<int> container = GetContainer();
		ClientStorageInfo val = ServerStorageUtil.CreateDefaultStorageInfo((int)Key);
		ClientStorageListData val2 = new ClientStorageListData();
		val2.Data.Add((IEnumerable<int>)container);
		val.ListData = val2;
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
		List<int> container = GetContainer();
		int num = container.IndexOf(value);
		if (num != -1)
		{
			container.RemoveAt(num);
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
}
