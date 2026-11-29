using Aki.Protocol;

namespace CSharpScript.Game.ServerStorage.Container;

public abstract class ServerStorageValueEntry<T> : ServerStorageEntryBase
{
	protected T? Data;

	public void Set(T value)
	{
		if (Data == null || !Data.Equals(value))
		{
			Data = value;
			MarkDirty();
		}
	}

	public T? Get()
	{
		return Data;
	}

	public ServerStorageValueEntry(EClientStorageSystemIdType key)
		: base(key)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}
}
