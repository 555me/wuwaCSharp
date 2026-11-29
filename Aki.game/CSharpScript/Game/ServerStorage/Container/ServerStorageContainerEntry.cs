using Aki.Protocol;

namespace CSharpScript.Game.ServerStorage.Container;

public abstract class ServerStorageContainerEntry<T> : ServerStorageEntryBase
{
	private T? Data;

	protected abstract T CreateContainer();

	public T GetContainer()
	{
		if (Data == null)
		{
			Data = CreateContainer();
		}
		return Data;
	}

	public ServerStorageContainerEntry(EClientStorageSystemIdType key)
		: base(key)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}
}
