using Aki.Protocol;

namespace CSharpScript.Game.ServerStorage.Container;

public abstract class ServerStorageEntryBase
{
	protected EClientStorageSystemIdType Key;

	public ServerStorageEntryBase(EClientStorageSystemIdType key)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Key = key;
	}

	public abstract void Serialize(ClientStorageInfo info);

	public abstract ClientStorageInfo? Deserialize();

	public void MarkDirty()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ServerStorageModel.Instance.MarkDirty(Key);
	}
}
