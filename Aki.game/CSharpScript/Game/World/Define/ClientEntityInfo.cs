namespace CSharpScript.Game.World.Define;

public class ClientEntityInfo
{
	public EClientEntityFlag ClientEntityFlag;

	public long CreatureDataId;

	public int PbDataId;

	public int EntityId;

	public int StreamingVersion { get; private set; }

	public bool IsStreaming => HasFlag(EClientEntityFlag.Streaming);

	public bool IsClientEntity => HasFlag(EClientEntityFlag.ClientEntity);

	public bool IsServerEntity => HasFlag(EClientEntityFlag.ServerEntity);

	public void SetStreaming(bool streaming)
	{
		if (IsStreaming != streaming)
		{
			int streamingVersion = StreamingVersion + 1;
			StreamingVersion = streamingVersion;
			if (streaming)
			{
				UpdateFlag(EClientEntityFlag.Streaming);
			}
			else
			{
				RemoveFlag(EClientEntityFlag.Streaming);
			}
		}
	}

	public void SetCreatureDataId(long creatureDataId)
	{
		CreatureDataId = creatureDataId;
		if (CreatureDataId != 0L)
		{
			UpdateFlag(EClientEntityFlag.SetCreatureDataId);
		}
		else
		{
			RemoveFlag(EClientEntityFlag.SetCreatureDataId);
		}
	}

	public void SetEntityId(int entityId)
	{
		EntityId = entityId;
	}

	public void UpdateFlag(EClientEntityFlag flag, bool replace = false)
	{
		if (replace)
		{
			ClientEntityFlag = flag;
		}
		else
		{
			ClientEntityFlag |= flag;
		}
	}

	public void RemoveFlag(EClientEntityFlag flag)
	{
		ClientEntityFlag &= ~flag;
	}

	public bool HasFlag(EClientEntityFlag flag)
	{
		return (ClientEntityFlag & flag) != 0;
	}
}
